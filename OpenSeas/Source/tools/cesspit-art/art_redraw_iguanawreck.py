# Redraw (14 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_MarineIguana  the marine iguana of the lava gardens: a stocky black lizard, dusky red and teal in patches
#                          over the black, rough with tubercles, a crest of long spines from the nape down the back, a
#                          short blunt face crusted white with the salt it sneezes, thick legs with long hooked claws
#                          and a flattened swimming tail; side on, and from above
#   Fish_Pit_Wreckfish     the wreckfish of the ship graveyard: a heavy grouper painted like old iron, grey-blue flaking
#                          paint over rust, a great underslung jaw, a rough ridge over each eye, a spined dorsal fin and a
#                          line of barnacles down its back; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_iguanawreck.py "<mod>/Textures/OpenSeas"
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




def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)



IG, IGD, IGL = (40, 38, 42, 255), (22, 20, 24, 255), (76, 72, 78, 255)
RED, TEAL, SALT = (150, 58, 44, 255), (52, 112, 100, 255), (240, 236, 226, 255)


def tubercles(out, pts, rnd, n, cols, rmin, rmax):
    od = ImageDraw.Draw(out)
    m = mask_of(pts)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    k = 0
    while k < n:
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        if m.getpixel((int(x * S), int(y * S))) < 128: continue
        k += 1
        r = rnd.uniform(rmin, rmax)
        od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(cols))


def claw_foot(d, x, y, ang, L, col):
    for k in (-1, 0, 1, 2):
        a = ang + k * 0.32
        x1, y1 = x + math.cos(a) * L, y + math.sin(a) * L
        d.line(sc([(x, y), (x1, y1)]), fill=col, width=int(2.4 * S))
        d.line(sc([(x1, y1), (x1 + math.cos(a + 0.6) * 3.4, y1 + math.sin(a + 0.6) * 3.4)]), fill=(200, 190, 170, 255), width=int(1.1 * S))


def leg(d, hip, knee, foot, w, col, ang):
    top, bot = tubei(spline([hip, knee, foot], 6), [w, w * 0.8, w * 0.55])
    d.polygon(sc(poly(top, bot)), fill=col)
    claw_foot(d, foot[0], foot[1], ang, 7, col)


def iguana_side():
    rnd = random.Random(5101)
    im = new(); d = ImageDraw.Draw(im)
    leg(d, (98, 132), (84, 150), (96, 164), 13, IGD, 0.1)                             # the far legs
    leg(d, (166, 132), (176, 150), (168, 162), 11, IGD, 0.3)
    spine = spline([(6, 168), (30, 160), (60, 146), (90, 132), (130, 126), (165, 124), (186, 118), (206, 118)], 12)
    top, bot = tubei(spine, [2, 8, 16, 30, 34, 30, 24, 24, 20])
    body = poly(top, bot)
    d.polygon(sc(body), fill=IG)
    head = spline([(178, 104), (196, 102), (212, 108), (218, 118), (214, 128), (198, 132), (182, 130)], 10)
    d.polygon(sc(head), fill=IG)
    mottle(im, body, rnd, 46, [RED, TEAL, (90, 40, 34, 255)], 5, 11, 2.4)
    mottle(im, head, rnd, 8, [RED], 3, 6, 1.6)
    d = ImageDraw.Draw(im)
    leg(d, (104, 140), (90, 158), (106, 172), 14, IG, 0.0)                            # the near legs
    leg(d, (164, 138), (150, 156), (162, 170), 12, IG, 0.2)
    shade(im, mask_of(blob(120, 120, 80, 8)), (120, 116, 124, 255), 6)
    shade(im, mask_of(blob(120, 146, 90, 8)), (10, 10, 12, 255), 6)
    out = outlined(im, 1.2)
    tubercles(out, body + head, rnd, 120, [IGL, (60, 56, 62, 255), (110, 70, 60, 255)], 0.8, 1.6)
    od = ImageDraw.Draw(out)
    for k in range(22):                                                               # the crest, tallest at the nape
        t = k / 21.0
        x = 186 - t * 120
        y = 112 + (t ** 1.4) * 18 - (1 - t) * 2
        h = 14 * (1 - t) ** 0.8 + 3
        od.polygon(sc([(x - 2.2, y + 2), (x + 1.8 - h * 0.15, y - h), (x + 2.2, y + 2)]), fill=IGD, outline=OL)
    salt = spline([(184, 104), (200, 100), (214, 106), (218, 116), (212, 114), (200, 108), (188, 110)], 10)
    od.polygon(sc(salt), fill=SALT)
    for k in range(14):
        x, y = rnd.uniform(186, 218), rnd.uniform(100, 112)
        od.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(255, 255, 255, 255))
    eye(od, 196, 114, 3.4, iris=(140, 40, 30, 255))
    od.line(sc(spline([(218, 122), (206, 126), (190, 126)], 6)), fill=OL, width=int(1.4 * S))
    od.ellipse(sc([(213, 111), (216, 114)]), fill=OL)                                # the nostril it sneezes from
    for k in range(3):                                                                # a sneeze of salt
        x, y = 222 + k * 2.5, 108 - k * 3
        od.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=SALT)
    return out


def iguana_top():
    rnd = random.Random(5102)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        leg(d, (cx + s * 14, 60), (cx + s * 34, 70), (cx + s * 44, 58), 12, IG, -1.57 + s * 0.3)
        leg(d, (cx + s * 14, 118), (cx + s * 36, 130), (cx + s * 42, 146), 13, IG, 1.3 - s * 0.4)
    spine = spline([(cx, 22), (cx, 50), (cx + 2, 90), (cx - 2, 130), (cx + 8, 160), (cx + 22, 186), (cx + 18, 206), (cx + 4, 218)], 12)
    top, bot = tubei(spine, [26, 30, 36, 34, 22, 11, 5, 2])
    body = poly(top, bot)
    d.polygon(sc(body), fill=IG)
    mottle(im, body, rnd, 26, [RED, TEAL, (90, 40, 34, 255)], 5, 10, 2.6)
    out = outlined(im, 1.2)
    tubercles(out, body, rnd, 110, [IGL, (60, 56, 62, 255), (110, 70, 60, 255)], 0.8, 1.6)
    od = ImageDraw.Draw(out)
    for k in range(20):                                                               # the crest down the middle
        y = 40 + k * 6.4
        x = cx + (2 if 90 < y < 130 else 0) + (6 * (y - 150) / 60 if y > 150 else 0)
        od.polygon(sc([(x - 2, y), (x, y - 5), (x + 2, y)]), fill=IGD, outline=OL)
    od.polygon(sc(blob(cx, 28, 9, 7)), fill=SALT)
    for s in (-1, 1): eye(od, cx + s * 10, 34, 3, iris=(140, 40, 30, 255))
    return out


WF, WFD, PAINT, RUST, BARN = (104, 110, 116, 255), (64, 68, 74, 255), (140, 160, 172, 255), (150, 84, 44, 255), (224, 216, 196, 255)


def barnacle(od, x, y, r):
    od.polygon(sc([(x - r, y + r * 0.4), (x - r * 0.5, y - r * 0.8), (x + r * 0.5, y - r * 0.8), (x + r, y + r * 0.4)]), fill=BARN, outline=OL)
    od.line(sc([(x - r * 0.3, y - r * 0.6), (x + r * 0.3, y - r * 0.6)]), fill=(90, 80, 70, 255), width=max(1, int(0.9 * S)))


def wreck_side():
    rnd = random.Random(5103)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(34, 112), (8, 82), (4, 112), (8, 142), (34, 120)], 10)), fill=WFD)                     # the rounded tail
    d.polygon(sc(spline([(60, 84), (80, 64), (112, 60), (134, 66), (124, 80)], 8)), fill=(84, 88, 96, 255))        # soft dorsal
    d.polygon(sc(spline([(70, 150), (86, 170), (110, 168), (104, 150)], 8)), fill=WFD)
    body = spline([(30, 116), (54, 92), (100, 80), (150, 78), (186, 86), (204, 100), (208, 114), (198, 134), (170, 146), (110, 150), (58, 142), (30, 120)], 12)
    d.polygon(sc(body), fill=WF)
    mottle(im, body, rnd, 26, [(128, 80, 50, 150), (84, 88, 94, 170)], 8, 16, 3.0)
    mottle(im, body, rnd, 14, [(130, 146, 156, 200)], 4, 8, 0.6)                                            # flaking paint, sharp-edged
    d = ImageDraw.Draw(im)
    jaw = spline([(196, 116), (216, 112), (226, 118), (220, 134), (200, 142), (184, 136)], 8)
    d.polygon(sc(jaw), fill=(126, 130, 136, 255))   # the underslung jaw, out past the snout
    d.polygon(sc(spline([(150, 120), (126, 140), (134, 150), (160, 132)], 8)), fill=(84, 88, 96, 255))                  # pectoral
    shade(im, mask_of(blob(120, 140, 80, 14)), (200, 196, 186, 255), 6)
    shade(im, mask_of(blob(120, 78, 70, 8)), (40, 42, 46, 255), 6)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(196, 116), (214, 113), (226, 118)], 6)), fill=OL, width=int(1.6 * S))
    for k in range(9):                                                                # the spines of the dorsal
        x = 64 + k * 8
        h = 22 - abs(k - 3) * 1.6
        od.line(sc([(x, 84 - (k * 0.6)), (x + 3, 84 - h)]), fill=OL, width=int(1.6 * S))
        od.line(sc([(x, 84 - (k * 0.6)), (x + 3, 84 - h)]), fill=(180, 170, 150, 255), width=max(1, int(0.8 * S)))
    od.line(sc(spline([(40, 116), (90, 104), (150, 100), (186, 104)], 8)), fill=(70, 74, 80, 255), width=max(1, int(1 * S)))   # the lateral line
    od.line(sc(spline([(174, 86), (182, 82), (192, 88)], 6)), fill=OL, width=int(2.4 * S))                                    # the ridge over the eye
    eye(od, 184, 94, 5.5, iris=(150, 110, 30, 255))
    od.line(sc(spline([(170, 92), (164, 116), (172, 138)], 6)), fill=(60, 62, 66, 255), width=int(1.4 * S))                 # the gill cover
    for k in range(7):                                                                # barnacles down its back
        x = 140 - k * 14 + rnd.uniform(-2, 2)
        y = 80 + (k * 1.2) + rnd.uniform(-1, 1)
        barnacle(od, x, y + 3, rnd.uniform(3.4, 4.8))
    return out


def wreck_top():
    rnd = random.Random(5104)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 180), (cx - 26, 214), (cx, 208), (cx + 26, 214), (cx, 180)], 8)), fill=WFD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 30, 86), (cx + s * 62, 100), (cx + s * 56, 118), (cx + s * 28, 108)], 8)), fill=(84, 88, 96, 255))
    body = spline([(cx, 14), (cx + 34, 30), (cx + 44, 80), (cx + 34, 140), (cx + 14, 186), (cx, 192), (cx - 14, 186), (cx - 34, 140), (cx - 44, 80), (cx - 34, 30), (cx, 14)], 12)
    d.polygon(sc(body), fill=WF)
    mottle(im, body, rnd, 26, [(128, 80, 50, 150), (84, 88, 94, 170)], 8, 16, 3.0)
    mottle(im, body, rnd, 14, [(130, 146, 156, 200)], 4, 8, 0.6)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.line(sc(spline([(cx + s * 14, 34), (cx + s * 22, 40), (cx + s * 22, 50)], 6)), fill=OL, width=int(2.4 * S))
        eye(od, cx + s * 22, 44, 5, iris=(150, 110, 30, 255))
    for k in range(9):
        barnacle(od, cx + rnd.uniform(-3, 3), 64 + k * 12, rnd.uniform(3.4, 4.6))
    return out


save_all('Fish_Pit_MarineIguana', iguana_side(), iguana_top())
save_all('Fish_Pit_Wreckfish', wreck_side(), wreck_top())
print('ok')
