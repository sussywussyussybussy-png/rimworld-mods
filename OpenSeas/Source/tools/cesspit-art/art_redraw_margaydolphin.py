# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_Understudy  the understudy margay: a slender tawny cat, long in the leg and longer in the tail, ringed dark
#                        at the tail's end, its coat set with open black rosettes with tawny centres, a white throat
#                        and belly, rounded ears white-spotted behind, and the huge dark eyes; walking, side on, and
#                        from above
#   Fish_Pit_SpinSquid   the spin dolphin: a small slender striped dolphin, a dark slate cape over the back, pale grey
#                        flanks with the pale blaze sweeping up under the fin, the dark blue stripe from eye to vent
#                        and the short one from eye to flipper, the white belly, the short beak; side on, mid-spin,
#                        and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_margaydolphin.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






def poly(top, bot): return top + bot[::-1]




TW, TWD, TWL, CRM = (204, 150, 84, 255), (150, 100, 52, 255), (232, 196, 140, 255), (246, 236, 216, 255)
RO, ROC = (36, 26, 20, 255), (178, 118, 56, 255)


def rosettes(im, body, rnd, n, box, rmin=3.0, rmax=5.0):
    m = new(); md = ImageDraw.Draw(m)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        r = rnd.uniform(rmin, rmax)
        # an open ring broken in two or three places, with a darker tawny centre
        md.ellipse(sc([(x - r * 0.6, y - r * 0.5), (x + r * 0.6, y + r * 0.5)]), fill=ROC)
        a0 = rnd.uniform(0, 360)
        for k in range(3):
            md.arc(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), a0 + k * 120, a0 + k * 120 + rnd.uniform(70, 100), fill=RO, width=int(1.3 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def bigeye(d, x, y, r):
    # a margay's eye: nearly all dark pupil in a thin green-amber ring, with a big catchlight
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(170, 176, 90, 255))
    d.ellipse(sc([(x - r * 0.82, y - r * 0.82), (x + r * 0.82, y + r * 0.82)]), fill=(16, 14, 12, 255))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.7), (x - r * 0.05, y - r * 0.2)]), fill=(255, 255, 255, 235))


def margay():
    rnd = random.Random(4451)
    im = new(); d = ImageDraw.Draw(im)
    def leg(dd, pts, w, col):
        top, bot = tubei(spline(pts, 6), w)
        dd.polygon(sc(poly(top, bot)), fill=col)
    # far legs
    leg(d, [(138, 108), (144, 128), (140, 150), (146, 158)], [11, 7, 5, 5], TWD)
    leg(d, [(64, 104), (56, 126), (62, 146), (58, 158)], [13, 8, 5, 5], TWD)
    # the tail: long, thick, curving up at the end
    tail = spline([(46, 96), (30, 102), (16, 118), (12, 140), (20, 162), (34, 170)], 8)
    tt, tb = tubei(tail, [10, 9, 8, 8, 7, 6])
    d.polygon(sc(poly(tt, tb)), fill=TW)
    for k in range(5):                                                      # the dark rings toward the tip
        i = int(len(tail) * (0.45 + k * 0.11)); i = min(i, len(tail) - 2)
        d.line(sc([tt[i], tb[i]]), fill=RO, width=int(2.2 * S))
    d.polygon(sc(blob(34, 170, 4, 3.4)), fill=RO)
    body = spline([(44, 96), (60, 84), (100, 82), (136, 86), (150, 96), (148, 114), (128, 120), (90, 118), (60, 120), (46, 110), (44, 96)], 10)
    d.polygon(sc(body), fill=TW)
    shade(im, mask_of(blob(98, 116, 46, 6)), CRM[:3] + (230,), 3)          # the pale belly
    shade(im, mask_of(blob(98, 84, 46, 4)), TWD[:3] + (120,), 3)           # the darker spine
    rosettes(im, body, rnd, 26, (50, 84, 146, 114))
    d = ImageDraw.Draw(im)
    # near legs
    leg(d, [(132, 108), (136, 130), (132, 152), (140, 160)], [13, 8, 6, 6], TW)
    leg(d, [(72, 106), (66, 128), (74, 148), (70, 160)], [15, 9, 6, 6], TW)
    for x in (140, 70): d.polygon(sc(blob(x + 2, 161, 6, 3)), fill=TWL)
    # the head: round, small muzzle, big ears
    nk = spline([(138, 94), (150, 82), (160, 74)], 6)
    nt, nb = tubei(nk, [22, 20, 18])
    d.polygon(sc(poly(nt, nb)), fill=TW)
    head = blob(170, 70, 17, 15)
    d.polygon(sc(head), fill=TW)
    d.polygon(sc(blob(184, 78, 9, 7)), fill=CRM)                            # the muzzle
    d.polygon(sc(blob(172, 82, 10, 5)), fill=CRM)                           # the throat
    for ex, ey in ((158, 56), (170, 52)):
        d.polygon(sc(blob(ex, ey, 6, 7)), fill=TW)
        d.polygon(sc(blob(ex, ey + 1, 3.4, 4)), fill=(214, 160, 150, 255))
    # the face lines: two dark stripes up the forehead, the cheek line
    d.line(sc([(166, 60), (162, 50)]), fill=RO, width=int(1.2 * S))
    d.line(sc([(172, 60), (170, 50)]), fill=RO, width=int(1.2 * S))
    d.line(sc(spline([(170, 76), (162, 78), (156, 74)], 4)), fill=RO, width=int(1.2 * S))
    d.polygon(sc([(190, 74), (194, 76), (190, 78)]), fill=(150, 84, 80, 255))    # the nose
    out = outlined(im)
    od = ImageDraw.Draw(out)
    bigeye(od, 177, 66, 4.8)                                                # the huge dark eye
    for k in range(3): od.line(sc([(186, 80 + k), (204, 76 + k * 3)]), fill=(250, 250, 240, 220), width=max(1, int(0.4 * S)))
    return out


def margay_top():
    rnd = random.Random(4452)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 168), (cx + 8, 188), (cx - 4, 206), (cx - 22, 214), (cx - 36, 206)], 8)
    tt, tb = tubei(tail, [11, 10, 9, 8, 7])
    d.polygon(sc(poly(tt, tb)), fill=TW)
    for k in range(5):
        i = min(int(len(tail) * (0.4 + k * 0.12)), len(tail) - 2)
        d.line(sc([tt[i], tb[i]]), fill=RO, width=int(2.2 * S))
    for y, s, dx in ((86, -1, -6), (86, 1, 6), (150, -1, -10), (150, 1, 10)):         # the legs, in a walk
        d.polygon(sc(blob(cx + s * 24 + dx * 0.2, y + dx, 7, 11)), fill=TW)
        d.polygon(sc(blob(cx + s * 26 + dx * 0.2, y + dx + 10, 6, 5)), fill=TWL)
    body = blob(cx, 124, 24, 50)
    d.polygon(sc(body), fill=TW)
    shade(im, mask_of(blob(cx, 124, 5, 46)), TWD[:3] + (140,), 3)
    rosettes(im, body, rnd, 30, (cx - 22, 80, cx + 22, 170))
    d = ImageDraw.Draw(im)
    head = blob(cx, 58, 18, 18)
    d.polygon(sc(head), fill=TW)
    for s in (-1, 1):
        d.polygon(sc(blob(cx + s * 14, 42, 7, 8)), fill=TW)
        d.polygon(sc(blob(cx + s * 14, 40, 3, 4)), fill=(244, 240, 230, 255))        # the white spot behind the ear
    d.polygon(sc(blob(cx, 40, 8, 6)), fill=CRM)
    for s in (-1, 1): d.line(sc([(cx + s * 3, 66), (cx + s * 4, 78)]), fill=RO, width=int(1.3 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): bigeye(od, cx + s * 8, 50, 4.2)
    od.polygon(sc([(cx - 3, 38), (cx + 3, 38), (cx, 41)]), fill=(150, 84, 80, 255))
    return out


SL, GR, GRL, BLS, WH = (70, 82, 98, 255), (150, 162, 176, 255), (196, 206, 216, 255), (36, 52, 96, 255), (238, 242, 246, 255)


def dolphin():
    rnd = random.Random(4453)
    im = new(); d = ImageDraw.Draw(im)
    # a little arched mid-spin, head right
    spine = spline([(22, 112), (50, 110), (90, 102), (130, 98), (168, 102), (196, 110)], 10)
    widths = []
    n = len(spine)
    for i in range(n):
        t = i / (n - 1)
        widths.append(6 + 50 * math.sin(min(1.0, t * 1.15) * math.pi) ** 0.8 if t < 0.92 else 16 - (t - 0.92) * 120)
    top, bot = tube(spine, widths)
    body = poly(top, bot)
    d.polygon(sc(body), fill=GR)
    # the flukes
    d.polygon(sc(spline([(28, 112), (10, 92), (4, 96), (14, 112), (4, 128), (10, 132), (28, 112)], 4)), fill=SL)
    # the beak
    d.polygon(sc([(192, 104), (214, 110), (212, 113), (192, 116)]), fill=SL)
    shade(im, mask_of(spline([(30, 104), (90, 86), (160, 84), (196, 100), (150, 96), (110, 100), (60, 106), (30, 104)], 6)), SL[:3] + (255,), 3)   # the cape
    shade(im, mask_of(spline([(60, 112), (90, 96), (112, 100), (96, 110), (60, 112)], 6)), GRL[:3] + (230,), 3)    # the pale blaze under the fin
    shade(im, mask_of(spline([(60, 120), (120, 122), (176, 116), (196, 112), (190, 122), (130, 128), (70, 126), (60, 120)], 6)), WH[:3] + (255,), 2)  # the belly
    d = ImageDraw.Draw(im)
    # the stripes: eye to vent, eye to flipper
    d.line(sc(spline([(176, 106), (150, 114), (110, 118), (70, 120), (48, 116)], 6)), fill=BLS, width=int(2.4 * S), joint='curve')
    d.line(sc(spline([(176, 106), (164, 114), (152, 120)], 4)), fill=BLS, width=int(1.6 * S), joint='curve')
    d.line(sc(spline([(176, 104), (186, 100), (196, 104)], 4)), fill=BLS, width=int(1.2 * S))
    # the dorsal fin, curved back
    d.polygon(sc(spline([(96, 92), (100, 70), (88, 60), (92, 74), (84, 94)], 5)), fill=SL)
    # the flipper
    d.polygon(sc(spline([(154, 116), (148, 136), (138, 144), (142, 128), (146, 116)], 4)), fill=SL)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 178, 104, 2.4, iris=(20, 20, 28, 255))
    od.arc(sc([(178, 92), (190, 102)]), 200, 330, fill=(40, 48, 60, 255), width=int(0.8 * S))      # the melon's crease
    # spray off the spin
    for _ in range(14):
        a = rnd.uniform(-2.6, -0.4); r = rnd.uniform(30, 48)
        x, y = 110 + r * 1.6 * math.cos(a), 104 + r * math.sin(a)
        od.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(220, 240, 255, 200))
    return out


def dolphin_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 210 - i * 9.5) for i in range(20)]
    ws = []
    for i in range(20):
        t = i / 19
        ws.append(6 + 42 * math.sin(min(1.0, t * 1.15) * math.pi) ** 0.8 if t < 0.92 else 14 - (t - 0.92) * 100)
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc([(cx, 206), (cx - 26, 218), (cx - 22, 206), (cx, 196), (cx + 22, 206), (cx + 26, 218)]), fill=SL)   # flukes
    d.polygon(sc(body), fill=GR)
    shade(im, mask_of(blob(cx, 110, 9, 80)), SL[:3] + (255,), 4)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 14, 70), (cx + s * 36, 96), (cx + s * 34, 100), (cx + s * 14, 84)]), fill=SL)
        d.line(sc(spline([(cx + s * 8, 36), (cx + s * 16, 80), (cx + s * 16, 140), (cx + s * 6, 188)], 6)), fill=BLS, width=int(1.6 * S))
    d.polygon(sc([(cx - 3, 104), (cx, 120), (cx + 3, 104)]), fill=SL)
    d.polygon(sc([(cx - 3, 26), (cx, 12), (cx + 3, 26)]), fill=SL)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 34, 1.8, iris=(20, 20, 28, 255))
    return out


save_all('Fish_Pit_Understudy', margay(), margay_top())
save_all('Fish_Pit_SpinSquid', dolphin(), dolphin_top())
print('ok')
