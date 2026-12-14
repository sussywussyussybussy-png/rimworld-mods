# The Smasher (Design/PitLeviathans.md), the blazing reef's leviathan, and its trophy and two dishes.
#   Fish_Pit_Smasher              a peacock mantis shrimp as long as a boat: a green carapace, the abdomen in plates
#                                 banded green and teal, orange legs and swimmerets, a tail fan of blue with red edges,
#                                 eyes on stalks with the dark midband across them, orange antennal scales, and the
#                                 raptorial clubs folded under the head, red with white leopard spots
#   Cesspit/PitSmasherClub        its trophy: one club, a fist of shell in every colour, on a block of brain coral
#   Cooking/SignatureSmasher      rainbow sashimi: translucent slices on its shell plates in the order of their colours
#   Cooking/SignatureSmasherClaw  the club cracked open in its shell, the meat grilled with browned butter, a lemon
#   python art_smasher.py "<mod>/Textures/OpenSeas"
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



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


CAR, CARD, CARL = (64, 156, 92, 255), (34, 104, 70, 255), (150, 214, 120, 255)
SEG = [(70, 166, 98, 255), (46, 138, 110, 255)]
LEG, LEGD = (236, 104, 54, 255), (170, 60, 34, 255)
FAN, FAND, FANR = (40, 120, 214, 255), (24, 70, 150, 255), (230, 60, 50, 255)
CLUB, CLUBD = (236, 84, 96, 255), (160, 40, 60, 255)
SCALE = (250, 150, 60, 255)


def spots(d, x, y, rx, ry, n, rnd, a=0.0):
    for _ in range(n):
        px, py = rnd.uniform(-rx, rx), rnd.uniform(-ry, ry)
        if (px / rx) ** 2 + (py / ry) ** 2 > 0.75: continue
        r = rnd.uniform(0.9, 1.8)
        d.ellipse(sc([(x + px - r - 0.5, y + py - r - 0.5), (x + px + r + 0.5, y + py + r + 0.5)]), fill=(60, 20, 30, 255))
        d.ellipse(sc([(x + px - r, y + py - r), (x + px + r, y + py + r)]), fill=(250, 244, 236, 255))


def stalk_eye(d, base, top, r):
    d.line(sc([base, top]), fill=OL, width=int(4.4 * S))
    d.line(sc([base, top]), fill=(120, 190, 110, 255), width=int(3 * S))
    x, y = top
    d.ellipse(sc([(x - r - 0.8, y - r * 0.8 - 0.8), (x + r + 0.8, y + r * 0.8 + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(170, 210, 120, 255))
    d.ellipse(sc([(x - r * 0.9, y - r * 0.75), (x + r * 0.2, y + r * 0.1)]), fill=(206, 230, 150, 255))
    for k in (-1, 0, 1):                                                                                     # the midband
        d.line(sc([(x - r * 0.95, y + k * 0.9), (x + r * 0.95, y + k * 0.9)]), fill=(30, 40, 50, 255), width=int(0.6 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.55), (x - r * 0.1, y - r * 0.25)]), fill=(255, 255, 255, 220))


def smasher_side():
    im = new()
    rnd = random.Random(5270)
    d = ImageDraw.Draw(im)
    # far legs and swimmerets, darker, behind
    for k in range(5):
        x = 70 + k * 16
        feeler(d, [(x, 128), (x - 4, 140), (x - 8, 146)], LEGD, 2.6)
    for k in range(3):
        x = 150 + k * 8
        feeler(d, [(x, 124), (x + 2, 138), (x - 2, 148)], LEGD, 2.0)
    # the tail fan
    fan = new(); fd = ImageDraw.Draw(fan)
    for a, L in ((-50, 38), (-22, 44), (22, 44), (50, 38)):
        ang = math.radians(180 + a)
        tip = (40 + math.cos(ang) * L, 118 + math.sin(ang) * L * 0.9)
        side = (math.cos(ang + 1.57) * 9, math.sin(ang + 1.57) * 9)
        pts = spline([(40, 118), (40 + (tip[0] - 40) * 0.5 + side[0], 118 + (tip[1] - 118) * 0.5 + side[1]), tip, (40 + (tip[0] - 40) * 0.5 - side[0], 118 + (tip[1] - 118) * 0.5 - side[1]), (40, 118)], 6)
        fd.polygon(sc(pts), fill=FAN)
        fd.line(sc(pts[len(pts) // 3: 2 * len(pts) // 3]), fill=FANR, width=int(2.2 * S))
        fd.line(sc([(40, 118), tip]), fill=FAND, width=int(0.9 * S))
    fd.polygon(sc([(44, 112), (14, 114), (10, 118), (14, 122), (44, 124)]), fill=(70, 150, 110, 255))         # the telson
    for k in range(4):
        fd.ellipse(sc([(16 + k * 7, 116), (19 + k * 7, 119)]), fill=FANR)
    im.alpha_composite(outlined(fan, 0.8))
    d = ImageDraw.Draw(im)
    # the abdomen in plates
    spine = [(40, 118), (56, 116), (74, 113), (92, 111), (110, 110), (128, 110), (146, 110)]
    top, bot = seg_body(d, spine, [16, 22, 26, 28, 30, 31, 32], SEG, outline_w=1.2)
    abd = top + bot[::-1]
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(x, y + 6) for x, y in bot]), fill=CARD[:3] + (170,), width=int(5 * S))
    for i in range(1, len(top) - 1):                                                                         # the plates' bright rims
        shd.line(sc([top[i], (top[i][0] - 2, top[i][1] + 8)]), fill=(170, 230, 200, 200), width=int(1.2 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), abd))
    pk = new(); pd = ImageDraw.Draw(pk)
    for i in range(len(top) - 1):                                                                            # a teal band at each plate's hind edge, and a row of red dots
        x0, y0 = top[i]; x1, y1 = bot[i]
        pd.line(sc([(x0 + 2, y0), (x1 + 2, y1)]), fill=(60, 200, 200, 230), width=int(2.4 * S))
        mx, my = (top[i][0] + top[i + 1][0]) / 2 + 2, (top[i][1] + bot[i][1]) / 2 + 2
        for k in (-1, 1):
            pd.ellipse(sc([(mx - 1.4, my + k * 5 - 1.4), (mx + 1.4, my + k * 5 + 1.4)]), fill=(240, 70, 60, 255))
    im.alpha_composite(clip_to(pk, abd))
    # the near swimmerets and legs
    for k in range(5):
        x = 64 + k * 16
        feeler(d, [(x, 126), (x - 3, 136), (x - 8, 142)], LEG, 3.0)
    # the carapace
    car = spline([(142, 94), (160, 90), (182, 94), (194, 102), (190, 116), (170, 126), (146, 128), (138, 112), (142, 94)], 8)
    d.polygon(sc(car), fill=CAR)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.ellipse(sc([(146, 88), (186, 104)]), fill=CARL[:3] + (190,))
    shd.line(sc([(144, 126), (186, 116)]), fill=CARD[:3] + (210,), width=int(5 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(2 * S)), car))
    d = ImageDraw.Draw(im)
    d.line(sc(car), fill=OL, width=int(1.2 * S))
    d.line(sc([(156, 92), (162, 124)]), fill=CARD, width=int(0.8 * S))
    # the near walking legs under the thorax
    for k in range(3):
        x = 146 + k * 9
        feeler(d, [(x, 126), (x + 3, 140), (x - 1, 150)], LEG, 2.4)
    # the antennae and the orange antennal scales
    feeler(d, [(196, 100), (210, 86), (222, 70)], (236, 120, 80, 255), 1.0)
    feeler(d, [(196, 102), (214, 96), (224, 84)], (236, 120, 80, 255), 1.0)
    sca = spline([(192, 100), (204, 90), (214, 88), (210, 96), (196, 104)], 6)
    d.polygon(sc(sca), fill=SCALE, outline=OL)
    d.line(sc([(206, 91), (212, 89)]), fill=FANR, width=int(1.4 * S))
    # the raptorial arm folded under the head, the club at its end
    arm = [(184, 116), (198, 126), (190, 140)]
    d.line(sc(arm), fill=OL, width=int(9 * S), joint='curve')
    d.line(sc(arm), fill=CLUBD, width=int(7 * S), joint='curve')
    lay = new(); ld = ImageDraw.Draw(lay)
    mer = spline([(170, 124), (186, 118), (200, 124), (196, 136), (180, 138), (170, 132), (170, 124)], 6)       # the merus, leopard-spotted
    ld.polygon(sc(mer), fill=CLUB)
    spots(ld, 184, 128, 12, 7, 14, rnd)
    club = blob(190, 144, 9, 7)
    ld.polygon(sc(club), fill=(250, 150, 120, 255))
    ld.ellipse(sc([(184, 139), (192, 144)]), fill=(255, 220, 200, 255))
    im.alpha_composite(outlined(lay, 1.0))
    d = ImageDraw.Draw(im)
    feeler(d, [(196, 148), (182, 152), (168, 148)], (250, 170, 140, 255), 2.4)                                 # the dactyl folded back
    # the eyes on stalks
    stalk_eye(d, (192, 96), (198, 76), 6.5)
    stalk_eye(d, (188, 96), (186, 78), 6)
    out = outlined(im, 1.2)
    return out


def smasher_top():
    im = new()
    rnd = random.Random(5271)
    cx = 112
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                                                        # legs out at the sides
        for k in range(3): feeler(d, [(cx + s * 12, 74 + k * 7), (cx + s * 22, 80 + k * 8), (cx + s * 26, 90 + k * 8)], LEG, 2.4)
        for k in range(5): feeler(d, [(cx + s * 14, 104 + k * 15), (cx + s * 20, 108 + k * 15)], LEG, 2.6)
    fan = new(); fd = ImageDraw.Draw(fan)
    for a in (-50, -20, 20, 50):
        ang = math.radians(90 + a)
        tip = (cx + math.cos(ang) * 32, 184 + math.sin(ang) * 30)
        nrm = (math.cos(ang + 1.57) * 7, math.sin(ang + 1.57) * 7)
        mid = ((cx + tip[0]) / 2, (184 + tip[1]) / 2)
        pts = spline([(cx, 184), (mid[0] + nrm[0], mid[1] + nrm[1]), tip, (mid[0] - nrm[0], mid[1] - nrm[1]), (cx, 184)], 6)
        fd.polygon(sc(pts), fill=FAN)
        fd.line(sc(pts[len(pts) // 3: 2 * len(pts) // 3]), fill=FANR, width=int(2.2 * S))
    fd.polygon(sc([(cx - 7, 182), (cx - 6, 210), (cx, 216), (cx + 6, 210), (cx + 7, 182)]), fill=(70, 150, 110, 255))
    im.alpha_composite(outlined(fan, 0.8))
    d = ImageDraw.Draw(im)
    spine = [(cx, 186), (cx, 168), (cx, 150), (cx, 132), (cx, 114), (cx, 98)]
    top, bot = seg_body(d, spine, [16, 26, 32, 34, 34, 32], SEG, outline_w=1.2)
    car = spline([(cx, 40), (cx + 16, 48), (cx + 18, 76), (cx + 16, 100), (cx - 16, 100), (cx - 18, 76), (cx - 16, 48), (cx, 40)], 8)
    d.polygon(sc(car), fill=CAR, outline=OL)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(cx, 46), (cx, 186)]), fill=CARD[:3] + (190,), width=int(6 * S))
    shd.line(sc([(cx - 8, 50), (cx - 8, 96)]), fill=CARL[:3] + (160,), width=int(4 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(1.8 * S)), car + top + bot[::-1]))
    d = ImageDraw.Draw(im)
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):                                                                                        # the clubs folded at the sides of the head
        mer = blob(cx + s * 20, 52, 7, 13)
        ld.polygon(sc(mer), fill=CLUB)
        spots(ld, cx + s * 20, 52, 6, 11, 10, rnd)
        ld.polygon(sc(blob(cx + s * 22, 38, 6, 5)), fill=(250, 150, 120, 255))
        ld.polygon(sc(spline([(cx + s * 6, 34), (cx + s * 20, 20), (cx + s * 26, 22), (cx + s * 12, 36)], 5)), fill=SCALE)
    im.alpha_composite(outlined(lay, 1.0))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        feeler(d, [(cx + s * 3, 36), (cx + s * 10, 14), (cx + s * 18, 2)], (236, 120, 80, 255), 1.0)
        stalk_eye(d, (cx + s * 3, 42), (cx + s * 8, 26), 5.5)
    return outlined(im, 1.2)


def club_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(14, 104), (116, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    base = blob(64, 100, 46, 16)                                                                             # a block of brain coral
    d.polygon(sc(base), fill=(214, 186, 140, 255), outline=OL)
    for k in range(7):
        y = 90 + k * 3
        pts = [(24 + j * 4, y + math.sin(j * 0.9 + k) * 1.6) for j in range(21)]
        d.line(sc(pts), fill=(170, 136, 96, 255), width=int(1 * S))
    # the club: a fist of shell, every colour
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(20, 20), (108, 96)]), fill=(120, 230, 210, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    fist = spline([(40, 92), (34, 74), (32, 52), (44, 30), (68, 20), (94, 26), (106, 46), (98, 66), (78, 74), (60, 82), (56, 92)], 8)
    ld.polygon(sc(fist), fill=CLUB)
    bands = [(236, 84, 96), (40, 120, 214), (250, 150, 60), (60, 170, 100), (250, 230, 200)]
    for k, c in enumerate(bands):                                                                            # rings of colour round the knuckle
        r = 52 - k * 10
        ld.ellipse(sc([(80 - r, 40 - r * 0.85), (80 + r, 40 + r * 0.85)]), fill=c + (255,))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(fist), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    ld = ImageDraw.Draw(lay)
    rnd = random.Random(5272)
    spots(ld, 66, 60, 30, 22, 26, rnd)
    ld.ellipse(sc([(70, 32), (92, 44)]), fill=(255, 236, 220, 200))                                          # the knuckle's shine
    lay = outlined(lay, 1.2)
    im.alpha_composite(lay)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def rainbow_sashimi():
    rnd = random.Random(5273)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 26), (120, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 22), (120, 112)]), fill=(236, 232, 224, 255), outline=OL, width=int(1.3 * S))         # a white plate
    d.ellipse(sc([(12, 28), (114, 106)]), fill=(246, 244, 238, 255))
    d.ellipse(sc([(48, 54), (80, 78)]), fill=(250, 248, 242, 255), outline=(200, 196, 186, 255))            # the mound of rice
    for k in range(60):
        x, y = rnd.uniform(50, 78), rnd.uniform(56, 76)
        if ((x - 64) / 15) ** 2 + ((y - 66) / 11) ** 2 < 1: d.point((x * S, y * S), fill=(222, 218, 206, 255))
    cols = [(60, 170, 100), (150, 200, 80), (250, 180, 60), (240, 110, 60), (236, 84, 96), (170, 80, 170), (40, 120, 214), (60, 190, 200)]
    for k, c in enumerate(cols):                                                                             # shell plates round it, a slice on each
        a = math.radians(-90 + k * 45)
        px, py = 64 + math.cos(a) * 36, 66 + math.sin(a) * 26
        plate = blob(px, py, 11, 8)
        d.polygon(sc(plate), fill=c + (255,), outline=OL)
        d.line(sc([(px - 8, py - 3), (px + 6, py - 5)]), fill=tuple(min(255, v + 60) for v in c) + (255,), width=int(1 * S))
        sl = rot([(px - 8, py - 3), (px + 8, py - 4), (px + 7, py + 3), (px - 7, py + 4)], px, py, a + 1.57)
        d.polygon(sc(sl), fill=(252, 236, 228, 235), outline=(200, 150, 140, 255))
        d.line(sc(rot([(px - 6, py), (px + 6, py - 1)], px, py, a + 1.57)), fill=(255, 190, 180, 255), width=int(0.8 * S))
    d.ellipse(sc([(58, 60), (70, 70)]), fill=(120, 176, 70, 255), outline=OL, width=int(0.8 * S))             # wasabi on the rice
    dsave(im, 'SignatureSmasher')


def club_grill():
    rnd = random.Random(5274)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (122, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(6, 26), (120, 110)]), radius=8 * S, fill=(56, 50, 46, 255), outline=OL, width=int(1.3 * S))   # a slate
    # the club's shell, cracked open like a bowl
    shell = spline([(18, 70), (24, 44), (50, 32), (84, 34), (106, 50), (108, 76), (90, 96), (40, 98), (18, 70)], 8)
    d.polygon(sc(shell), fill=CLUB, outline=OL)
    spots(d, 62, 64, 40, 28, 30, rnd)
    inner = spline([(30, 68), (36, 50), (58, 42), (84, 46), (96, 60), (92, 80), (64, 88), (38, 84), (30, 68)], 8)
    d.polygon(sc(inner), fill=(246, 236, 222, 255), outline=OL)
    meat = dnew(); md = ImageDraw.Draw(meat)
    md.polygon(sc(inner), fill=(250, 240, 228, 255))
    for k in range(10):
        x, y = rnd.uniform(36, 90), rnd.uniform(50, 84)
        md.ellipse(sc([(x - 6, y - 3), (x + 6, y + 3)]), fill=(255, 210, 190, 160))
    md.ellipse(sc([(40, 54), (88, 78)]), fill=(214, 150, 60, 130))                                            # the browned butter
    meat = meat.filter(ImageFilter.GaussianBlur(1.6 * S))
    m = Image.new('L', meat.size, 0); ImageDraw.Draw(m).polygon(sc(inner), fill=255)
    meat.putalpha(ImageChops.multiply(meat.split()[3], m)); im.alpha_composite(meat)
    d = ImageDraw.Draw(im)
    for j in range(5):                                                                                       # grill marks
        x = 44 + j * 10
        d.line(sc([(x, 52), (x + 8, 80)]), fill=(150, 90, 40, 220), width=int(1.4 * S))
    d.line(sc([(26, 46), (52, 34)]), fill=(255, 200, 200, 255), width=int(1.2 * S))                          # the cracks
    for a, b in (((24, 44), (18, 36)), ((98, 46), (106, 40)), ((92, 94), (98, 102))):
        d.line(sc([a, b]), fill=OL, width=int(1 * S))
    d.ellipse(sc([(94, 82), (116, 100)]), fill=(250, 224, 80, 255), outline=OL)                              # a lemon wedge
    d.ellipse(sc([(98, 85), (112, 97)]), fill=(255, 244, 170, 255))
    for k in range(14):
        x, y = rnd.uniform(40, 90), rnd.uniform(50, 84)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(40, 90, 40, 255))
    dsave(im, 'SignatureSmasherClaw')


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


save_all('Fish_Pit_Smasher', smasher_side(), smasher_top())
club_trophy().save(os.path.join(T, 'Cesspit', 'PitSmasherClub.png'))
rainbow_sashimi()
club_grill()
print('ok')
