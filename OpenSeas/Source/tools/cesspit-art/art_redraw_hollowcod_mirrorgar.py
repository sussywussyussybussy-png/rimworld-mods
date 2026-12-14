# Redraw: the hollow cod and the mirror gar, the glass forest's two plainest fish (both a grey fish with an eye before).
#   Fish_Pit_HollowCod   a cod so pale it is half clear: a glassy body, pale at the rim and darker where the water shows
#                        through it, the whole skeleton showing inside (spine, ribs, the fin rays), a silver swim
#                        bladder, the cod's three dorsals and two anals as clear fins with white rays, a chin barbel
#   Fish_Pit_MirrorGar   a gar as bright as a polished blade: long and narrow, steel-blue back, a mirror band down the
#                        side that shows a bent reflection of the glass forest (pale spires, bands of light), a long
#                        beak with fine teeth and the gar's green bones showing at the jaw
#   python art_redraw_hollowcod_mirrorgar.py <OpenSeas Textures>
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


# ---- the hollow cod
GL, GLD, GLR, BONE = (196, 222, 228, 255), (96, 136, 150, 255), (238, 250, 252, 255), (250, 252, 248, 255)


def cod_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(206, 112), (180, 108), (140, 110), (100, 114), (62, 116), (40, 114)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 6 + 54 * min(1.0, t / 0.16) ** 0.55 * math.sin(math.pi * min(1.0, 0.3 + t * 0.85)) ** 0.7 * (1 - t) ** 0.35
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    fins = []
    fins.append(spline([(42, 114), (16, 84), (10, 92), (20, 114), (10, 136), (16, 144), (42, 116)], 8))      # the square tail
    def edge(x, up):
        pts = [q for q in top + bot if (q[1] < 112) == up]
        best = min(pts, key=lambda q: abs(q[0] - x))
        return best[1] + (4 if up else -4)
    for (a, b, h) in ((150, 176, 22), (104, 140, 20), (62, 96, 16)):                                        # three dorsals
        fins.append(spline([(b, edge(b, True)), (b - 6, edge(b, True) - h), (a + 4, edge(a, True) - h * 0.6), (a, edge(a, True))], 6))
    for (a, b, h) in ((106, 140, 16), (62, 98, 14)):                                                         # two anals
        fins.append(spline([(b, edge(b, False)), (b - 8, edge(b, False) + h), (a + 2, edge(a, False) + h * 0.7), (a, edge(a, False))], 6))
    for f in fins: d.polygon(sc(f), fill=(200, 230, 236, 170))
    rays = new(); rd = ImageDraw.Draw(rays)
    for f in fins:
        xs = [p[0] for p in f]; ys = [p[1] for p in f]
        cx, cy = sum(xs) / len(xs), sum(ys) / len(ys)
        bx, by = (f[0][0] + f[-1][0]) / 2, (f[0][1] + f[-1][1]) / 2
        for p in f[2:-2:2]:
            rd.line(sc([(bx, by), (p[0] * 0.9 + bx * 0.1, p[1] * 0.9 + by * 0.1)]), fill=(255, 255, 255, 200), width=int(0.6 * S))
    im.alpha_composite(rays)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=GL)
    g = new(); gd = ImageDraw.Draw(g)                                                                          # the water seen through it
    gd.polygon(sc([(x, y) for x, y in spline([(70, 112), (110, 100), (170, 100), (190, 112), (170, 126), (110, 128), (70, 116)], 8)]), fill=GLD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(7 * S)), body))
    r = new(); rd = ImageDraw.Draw(r)                                                                          # the rim, bright
    rd.line(sc(top), fill=GLR, width=int(3 * S)); rd.line(sc(bot), fill=GLR, width=int(3 * S))
    im.alpha_composite(clip_to(r.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    sk = new(); kd = ImageDraw.Draw(sk)                                                                        # the skeleton
    sp = spine[4:n - 2]
    kd.line(sc(sp), fill=BONE, width=int(1.6 * S))
    for i in range(1, len(sp) - 1, 2):
        x, y = sp[i]; w = ws[i + 4]
        kd.line(sc([(x, y), (x - 6, y - w * 0.42)]), fill=BONE[:3] + (200,), width=int(0.8 * S))
        kd.line(sc([(x, y), (x - 5, y + w * 0.4)]), fill=BONE[:3] + (200,), width=int(0.8 * S))
    kd.ellipse(sc([(120, 104), (160, 118)]), fill=(226, 232, 240, 210))                                       # the swim bladder, silver
    kd.arc(sc([(124, 104), (156, 114)]), 200, 340, fill=(255, 255, 255, 255), width=int(1.0 * S))
    kd.ellipse(sc([(160, 112), (176, 124)]), fill=(214, 150, 140, 150))                                       # the gut, faint
    kd.arc(sc([(164, 88), (190, 138)]), 290, 70, fill=BONE, width=int(1.4 * S))                                # the gill arch
    im.alpha_composite(clip_to(sk, body))
    l = new(); ld = ImageDraw.Draw(l)                                                                          # light through it, in bars
    for x0 in (84, 118, 150):
        ld.polygon(sc([(x0, 70), (x0 + 6, 70), (x0 - 6, 160), (x0 - 12, 160)]), fill=(255, 255, 255, 60))
    im.alpha_composite(clip_to(l.filter(ImageFilter.GaussianBlur(1.5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(170, 124), (150, 116), (140, 128), (152, 136), (170, 130)], 6)), fill=(214, 236, 240, 220), outline=OL)   # the pectoral
    b = spline([(196, 128), (194, 140), (200, 148)], 6)                                                        # the chin barbel
    od.line(sc(b), fill=OL, width=int(2.2 * S)); od.line(sc(b), fill=GLR, width=int(1.0 * S))
    od.line(sc([(208, 116), (196, 120)]), fill=OL, width=int(1.2 * S))
    eye(od, 190, 104, 6.0, iris=(20, 40, 50, 255))
    return out


def cod_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 176), (cx - 30, 212), (cx - 22, 216), (cx, 194), (cx + 22, 216), (cx + 30, 212), (cx, 176)], 6)), fill=(200, 230, 236, 170))
    for s in (-1, 1): d.polygon(sc([(cx + s * 20, 70), (cx + s * 44, 88), (cx + s * 20, 96)]), fill=(200, 230, 236, 190))
    body = spline([(cx, 22), (cx + 20, 44), (cx + 26, 90), (cx + 16, 150), (cx, 182), (cx - 16, 150), (cx - 26, 90), (cx - 20, 44), (cx, 22)], 10)
    d.polygon(sc(body), fill=GL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 12, 60), (cx + 12, 150)]), fill=GLD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    sk = new(); kd = ImageDraw.Draw(sk)
    kd.line(sc([(cx, 40), (cx, 176)]), fill=BONE, width=int(1.6 * S))
    for y in range(60, 160, 8):
        for s in (-1, 1): kd.line(sc([(cx, y), (cx + s * 12, y + 5)]), fill=BONE[:3] + (190,), width=int(0.8 * S))
    kd.ellipse(sc([(cx - 7, 70), (cx + 7, 100)]), fill=(226, 232, 240, 210))
    im.alpha_composite(clip_to(sk, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 15, 42, 4.0, iris=(20, 40, 50, 255))
    return out


# ---- the mirror gar
GB, GBD, MIR, MIRD, BONEG = (70, 110, 150, 255), (36, 60, 90, 255), (236, 242, 246, 255), (150, 168, 184, 255), (90, 190, 140, 255)


def gar_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(176, 112), (140, 112), (100, 113), (60, 113), (28, 112)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 6 + 18 * math.sin(math.pi * min(1.0, 0.1 + t * 0.95)) ** 0.5 * (1 - t) ** 0.25
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(30, 112), (8, 96), (4, 100), (16, 112), (4, 126), (10, 130), (30, 114)], 8)), fill=GBD)   # the forked tail
    d.polygon(sc(spline([(70, 104), (58, 92), (46, 94), (44, 106)], 6)), fill=GB)                                  # the dorsal, set far back
    d.polygon(sc(spline([(72, 120), (60, 132), (48, 130), (46, 118)], 6)), fill=GB)                                # the anal, under it
    beak = [(170, 106), (220, 110), (222, 112), (170, 118)]
    d.polygon(sc(beak), fill=GBD)
    d.polygon(sc(body), fill=MIR)
    g = new(); gd = ImageDraw.Draw(g)                                                                          # the steel back
    gd.line(sc([(x, y - 9) for x, y in spine]), fill=GB, width=int(9 * S))
    gd.line(sc([(x, y - 11) for x, y in spine]), fill=GBD, width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    m = new(); md = ImageDraw.Draw(m)                                                                          # the reflection in the mirror band
    md.line(sc([(x, y + 2) for x, y in spine]), fill=MIRD, width=int(4 * S))
    rnd = random.Random(5211)
    for k in range(9):                                                                                         # the glass spires, bent by the curve
        x = 40 + k * 15 + rnd.uniform(-4, 4); h = rnd.uniform(4, 8)
        md.polygon(sc([(x - 1.6, 114 + 5), (x + 1.6, 114 + 5), (x + 0.5, 114 + 5 - h), (x - 0.5, 114 + 5 - h)]), fill=(186, 214, 226, 255))
    for x0 in (56, 92, 128, 160):                                                                              # glints
        md.polygon(sc([(x0, 104), (x0 + 3, 104), (x0 - 3, 120), (x0 - 6, 120)]), fill=(255, 255, 255, 255))
    im.alpha_composite(clip_to(m.filter(ImageFilter.GaussianBlur(0.4 * S)), body))
    w = new(); wd = ImageDraw.Draw(w)
    wd.line(sc([(x, y + 6) for x, y in spine]), fill=(255, 255, 255, 200), width=int(1.2 * S))
    im.alpha_composite(clip_to(w, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in range(176, 216, 4):                                                                               # the teeth
        od.line(sc([(x, 112), (x + 1, 114.5)]), fill=(250, 250, 240, 255), width=int(0.6 * S))
    od.line(sc([(172, 112), (220, 111)]), fill=OL, width=int(0.8 * S))
    od.line(sc([(176, 109), (196, 110)]), fill=BONEG, width=int(1.2 * S))                                      # the green bone at the jaw
    od.polygon(sc(spline([(156, 118), (140, 122), (142, 128), (156, 122)], 6)), fill=GB, outline=OL)           # the pectoral
    eye(od, 166, 109, 4.6, iris=(20, 30, 40, 255))
    return out


def gar_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 186), (cx - 14, 214), (cx - 9, 218), (cx, 200), (cx + 9, 218), (cx + 14, 214), (cx, 186)], 6)), fill=GBD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 8, 64), (cx + s * 20, 74), (cx + s * 8, 78)]), fill=GB)
    d.polygon(sc([(cx - 3, 50), (cx, 4), (cx + 3, 50)]), fill=GBD)
    body = spline([(cx, 48), (cx + 9, 62), (cx + 10, 120), (cx + 6, 170), (cx, 190), (cx - 6, 170), (cx - 10, 120), (cx - 9, 62), (cx, 48)], 10)
    d.polygon(sc(body), fill=MIR)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 56), (cx, 186)]), fill=GB, width=int(9 * S))
    gd.line(sc([(cx, 56), (cx, 186)]), fill=GBD, width=int(4 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 14), (cx, 46)]), fill=BONEG, width=int(1.0 * S))
    for s in (-1, 1): eye(od, cx + s * 8, 58, 3.0, iris=(20, 30, 40, 255))
    return out


save_all('Fish_Pit_HollowCod', cod_side(), cod_top())
save_all('Fish_Pit_MirrorGar', gar_side(), gar_top())
print('ok')
