# The stratum's new life, IX (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_BottleOctopus   a little sandy octopus coming out of the neck of a green glass bottle it lives in, a rolled
#                            letter tied with string lying in the bottle behind it
#   Fish_Pit_StarryFlounder  a starry flounder: a flat dark oval scattered with white spots (a few joined faintly, as a
#                            constellation), both eyes on one side, the fringe of fins barred orange and black
#   Fish_Pit_LeafSlug        a leaf sea slug: a leaf of bright green with veins running out across its wings, a small
#                            pale head with two rolled horns
#   Fish_Pit_PumpCucumber    a great brick-red sea cucumber, knobbed with paler papillae, a bush of feeding tentacles at
#                            one end and a jet of water spurting from the other
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife9.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the bottle octopus
GL, GLD, GLL = (70, 150, 90, 150), (30, 90, 50, 220), (200, 255, 210, 180)
OC, OCD, OCL = (196, 150, 104, 255), (140, 98, 64, 255), (230, 196, 156, 255)


def bottle_octo():
    rnd = random.Random(4250)
    im = new(); d = ImageDraw.Draw(im)
    # the bottle, lying on its side, neck to the right
    body = spline([(30, 96), (34, 80), (110, 78), (128, 86), (148, 98), (164, 100), (164, 124), (148, 126), (128, 138), (110, 146), (34, 144), (30, 128), (30, 96)], 8)
    # the letter inside, behind the glass
    d.polygon(sc(body), fill=GL)
    scroll = [(46, 118), (104, 112), (106, 130), (48, 136)]
    d.polygon(sc(scroll), fill=(236, 226, 196, 255))
    for k in range(4):
        y = 118 + k * 4
        d.line(sc([(52, y + 1), (100, y - 4)]), fill=(120, 100, 80, 200), width=max(1, int(0.7 * S)))
    d.ellipse(sc([(40, 116), (52, 138)]), fill=(214, 200, 166, 255))                     # the rolled end
    d.line(sc([(76, 112), (78, 134)]), fill=(170, 60, 50, 255), width=int(1.2 * S))      # the string round it
    # the glass over it: a sheen and the thick base
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.polygon(sc(body), fill=(90, 170, 110, 70))
    gd.line(sc(spline([(40, 88), (90, 84), (120, 88)], 6)), fill=GLL, width=int(3 * S), joint='curve')
    gd.ellipse(sc([(24, 92), (40, 140)]), fill=GLD)
    im.alpha_composite(gl)
    d = ImageDraw.Draw(im)
    d.line(sc(body), fill=GLD, width=int(1.6 * S), joint='curve')
    d.rectangle(sc([(164, 96), (170, 128)]), fill=GLD)                                   # the lip of the neck
    # the octopus coming out of the neck
    cx, cy = 176, 110
    for k in range(7):
        a = math.radians(-70 + k * 22 + rnd.uniform(-6, 6))
        pts = [(cx, cy)]
        for j in range(1, 5):
            r = j * 10
            pts.append((cx + math.cos(a) * r + math.sin(j + k) * 3, cy + math.sin(a) * r * 1.1 + j * 2))
        top, bot = tubei(spline(pts, 6), [10, 7, 4.5, 2.5, 1.2])
        d.polygon(sc(poly(top, bot)), fill=OC if k % 2 else OCD)
        for j in (1, 2, 3):
            x, y = pts[j]; d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=OCL)
    head = blob(172, 104, 12, 11)
    d.polygon(sc(head), fill=OC)
    mottle(im, head, rnd, 14, [OCL[:3] + (140,), OCD[:3] + (140,)], 1.0, 2.2, 0.6)
    d = ImageDraw.Draw(im)
    eye(d, 176, 98, 3.6, iris=(40, 30, 16, 255))
    d.rectangle(sc([(173.6, 97.4), (178.4, 98.6)]), fill=(20, 14, 10, 255))
    return outlined(im)


# ---------------------------------------------------------------- the starry flounder
FL, FLD = (58, 62, 44, 255), (36, 38, 28, 255)
OR, BK = (226, 130, 40, 255), (30, 26, 22, 255)


def flounder():
    rnd = random.Random(4251)
    im = new(); d = ImageDraw.Draw(im)
    # the body: a broad oval narrowing to the tail stalk; the fringe of fins round it from behind the head to the tail,
    # barred orange and black
    def edge(t, grow):
        # t from 0 (snout) to 1 (tail stalk), on the upper (-1) or lower (+1) side
        x = 186 - t * 150
        h = 44 * math.sin(math.pi * min(1.0, t * 1.08)) ** 0.8 + 4
        f = grow * math.sin(math.pi * min(1.0, max(0.0, (t - 0.1) / 0.9))) ** 0.7
        return x, h + f
    up = [(edge(k / 60.0, 0)[0], 112 - edge(k / 60.0, 0)[1]) for k in range(61)]
    dn = [(edge(k / 60.0, 0)[0], 112 + edge(k / 60.0, 0)[1] * 0.92) for k in range(61)]
    fup = [(edge(k / 60.0, 16)[0], 112 - edge(k / 60.0, 16)[1] - (1.5 if k % 2 else 0)) for k in range(61)]
    fdn = [(edge(k / 60.0, 15)[0], 112 + edge(k / 60.0, 15)[1] * 0.92 + (1.5 if k % 2 else 0)) for k in range(61)]
    d.polygon(sc(fup + fdn[::-1]), fill=OR)
    for k in range(4, 58, 4):
        for A, B in ((up, fup), (dn, fdn)):
            d.polygon(sc([A[k], A[k + 2], B[k + 2], B[k]]), fill=BK)
    for k in range(0, 61, 2):
        for A, B in ((up, fup), (dn, fdn)):
            d.line(sc([A[k], B[k]]), fill=(0, 0, 0, 60), width=max(1, int(0.6 * S)))
    # the tail
    d.polygon(sc(spline([(40, 112), (14, 88), (8, 112), (14, 136), (40, 112)], 6)), fill=OR)
    for k in range(3): d.line(sc([(36, 112), (12, 96 + k * 16)]), fill=BK, width=int(2.2 * S))
    body = up + dn[::-1]
    d.polygon(sc(body), fill=FL)
    mottle(im, body, rnd, 40, [FLD[:3] + (160,), (80, 84, 60, 140)], 3, 7, 1.5)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(40, 112), (100, 110), (160, 104)], 6)), fill=(30, 30, 22, 200), width=int(1.0 * S))   # the lateral line
    m = mask_of(body)
    stars = []
    while len(stars) < 46:
        x, y = rnd.uniform(44, 176), rnd.uniform(70, 152)
        if m.getpixel((int(x * S), int(y * S))) and not (148 < x < 172 and 86 < y < 112): stars.append((x, y, rnd.uniform(0.8, 2.4)))
    # a constellation picked out faintly
    con = sorted(stars[:6], key=lambda s: s[0])
    d.line(sc([(x, y) for x, y, r in con]), fill=(220, 230, 255, 70), width=max(1, int(0.6 * S)))
    for x, y, r in stars:
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 244, 236, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 160, 92, 4.4, iris=(30, 30, 20, 255)); eye(od, 168, 104, 4.0, iris=(30, 30, 20, 255))
    od.line(sc(spline([(176, 118), (182, 114), (184, 120)], 4)), fill=OL, width=int(1.2 * S))   # the crooked mouth
    for x, y, r in stars[:6]:
        g = new(); ImageDraw.Draw(g).ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=(200, 220, 255, 255))
        g = g.filter(ImageFilter.GaussianBlur(2.5 * S)); g.putalpha(g.split()[3].point(lambda v: min(34, v))); out.alpha_composite(g)
    return out


# ---------------------------------------------------------------- the leaf slug
LF, LFD, LFL, VEIN = (110, 200, 70, 255), (60, 140, 44, 255), (170, 236, 120, 255), (200, 246, 160, 255)


def leafslug():
    rnd = random.Random(4252)
    im = new(); d = ImageDraw.Draw(im)
    leaf = spline([(16, 112), (40, 82), (90, 64), (140, 72), (176, 96), (186, 112), (176, 128), (140, 152), (90, 160), (40, 142), (16, 112)], 12)
    d.polygon(sc(leaf), fill=LF)
    shade(im, mask_of(blob(100, 140, 80, 18)), LFD[:3] + (170,), 4.0)
    shade(im, mask_of(blob(100, 86, 60, 10)), LFL[:3] + (150,), 4.0)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(20, 112), (100, 111), (182, 112)], 8)), fill=VEIN, width=int(1.8 * S), joint='curve')   # the midrib
    for k in range(9):
        x0 = 36 + k * 16
        for s in (-1, 1):
            pts = spline([(x0, 112), (x0 + 12, 112 + s * 18), (x0 + 20 - k * 0.6, 112 + s * (36 - abs(k - 4) * 3))], 6)
            d.line(sc(pts), fill=VEIN[:3] + (200,), width=max(1, int(0.9 * S)), joint='curve')
            for j in (2, 4):
                a = pts[j * 2]; d.line(sc([a, (a[0] + 6, a[1] + s * 5)]), fill=VEIN[:3] + (130,), width=max(1, int(0.6 * S)))
    for _ in range(40):                                                         # little white speckles
        x, y = rnd.uniform(30, 170), rnd.uniform(76, 150)
        if mask_of(leaf).getpixel((int(x * S), int(y * S))): d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(240, 255, 230, 200))
    # the head, pale, with two rolled horns
    head = blob(192, 112, 14, 10)
    d.polygon(sc(head), fill=(180, 220, 130, 255))
    for s in (-1, 1):
        pts = spline([(196, 112 + s * 4), (208, 112 + s * 10), (214, 112 + s * 12)], 6)
        top, bot = tubei(pts, [4.5, 3.4, 2.2])
        d.polygon(sc(poly(top, bot)), fill=(170, 214, 120, 255))
        eye(d, 198, 112 + s * 4.5, 1.4, iris=(20, 30, 10, 255))
    return outlined(im)


# ---------------------------------------------------------------- the pump cucumber
PC, PCD, PCL = (170, 64, 44, 255), (110, 36, 26, 255), (222, 138, 104, 255)


def cucumber(top_view):
    rnd = random.Random(4253 + top_view)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(40, 116), (70, 108), (110, 112), (150, 106), (178, 112)], 10)
    top, bot = tubei(spine, [30, 40, 44, 40, 30] if not top_view else [32, 46, 50, 46, 32])
    body = poly(top, bot)
    d.polygon(sc(body), fill=PC)
    shade(im, mask_of(poly([(x, y + 14) for x, y in top], bot)), PCD[:3] + (200,), 4.0)
    shade(im, mask_of(poly(top, [(x, y + 8) for x, y in top])), PCL[:3] + (130,), 3.0)
    d = ImageDraw.Draw(im)
    m = mask_of(body)
    for _ in range(70):                                                         # the knobs, paler
        x, y = rnd.uniform(44, 176), rnd.uniform(88, 136)
        if not m.getpixel((int(x * S), int(y * S))): continue
        r = rnd.uniform(1.4, 3.0)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=PCL, outline=PCD, width=max(1, int(0.6 * S)))
    for k in range(5):                                                          # the creases along it
        d.line(sc(spline([(50 + k * 26, 96), (54 + k * 26, 112), (50 + k * 26, 130)], 4)), fill=PCD[:3] + (140,), width=max(1, int(0.9 * S)))
    # the bush of feeding tentacles at the front
    for k in range(9):
        a = math.radians(-60 + k * 15)
        base = (180, 112 + math.sin(a) * 10)
        tip = (base[0] + math.cos(a) * 18, base[1] + math.sin(a) * 18)
        d.line(sc([base, tip]), fill=(240, 200, 170, 255), width=int(2.0 * S))
        for j in range(3):
            q = (base[0] + (tip[0] - base[0]) * (0.5 + j * 0.25), base[1] + (tip[1] - base[1]) * (0.5 + j * 0.25))
            for s in (-1, 1): d.line(sc([q, (q[0] + math.cos(a + s * 1.0) * 4, q[1] + math.sin(a + s * 1.0) * 4)]), fill=(240, 210, 180, 255), width=max(1, int(1.0 * S)))
    out = outlined(im)
    # the jet of water out of the back
    jet = new(); jd = ImageDraw.Draw(jet)
    for k in range(5):
        y = 112 + (k - 2) * 3
        jd.line(sc(spline([(40, 116), (24, y), (6, y + (k - 2) * 2)], 6)), fill=(190, 225, 245, 150 - abs(k - 2) * 30), width=int((3.2 - abs(k - 2) * 0.8) * S), joint='curve')
    for _ in range(14):
        x, y = rnd.uniform(4, 30), 112 + rnd.gauss(0, 6); r = rnd.uniform(0.8, 1.8)
        jd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 240, 255, 200))
    out.alpha_composite(jet.filter(ImageFilter.GaussianBlur(0.5 * S)))
    return out


e = bottle_octo(); save_all('Fish_Pit_BottleOctopus', e, rot90(e))
e = flounder(); save_all('Fish_Pit_StarryFlounder', e, rot90(e))
e = leafslug(); save_all('Fish_Pit_LeafSlug', e, rot90(e))
save_all('Fish_Pit_PumpCucumber', cucumber(0), rot90(cucumber(1)))
print('ok')
