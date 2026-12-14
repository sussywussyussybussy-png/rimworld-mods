# The stratum's new life, LI (PitStratumLifeLI.cs): the tribute dory of the wishing floor (a John Dory, tall, flat and
# gold-grey with its black thumbprint, long-threaded spines and a coin in its telescoping jaws), the nest gourami of
# the upturned aquarium (a paradise fish banded blue and red, trailing threads, a raft of bubbles over it), the finder
# gurnard of the lost property office (a red sea robin with great blue wing-fins and three finger-rays it walks on)
# and the steam blenny of the drowned bathhouse (fat, pink, frilled brows, eyes half shut, wisps of steam).
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))



def fpoly(base, tip): return list(base) + list(tip)   # a fin: along its base, then back along its edge


def side_fish(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.14):
    """A fish side view, head to the right: fins under the body, the body shaded dark on the back and pale below."""
    im = new()
    top, bot = nosed(spine, ws, nose)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=finc)
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(10 * S)); sd.line(sc(bot), fill=belly, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return im, top, bot, body


def fin_rays(d, base, tip_pts, col):
    for (a, b) in zip(base, tip_pts):
        d.line(sc([a, b]), fill=col, width=max(1, int(0.5 * S)))




def coin(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(214, 170, 60, 255), outline=OL, width=max(1, int(0.8 * S)))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), outline=(250, 220, 120, 255), width=max(1, int(0.7 * S)))
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 200, 260, fill=(255, 250, 220, 255), width=max(1, int(0.8 * S)))


# ---------------- the tribute dory
DO, DOL, DOD = (192, 182, 146, 255), (226, 220, 192, 255), (120, 112, 86, 255)


def dory_side():
    rnd = random.Random(5101)
    cx, cy = 112, 112
    body = [(cx + math.cos(t) * 60 * (1.0 + 0.12 * math.cos(t)), cy + math.sin(t) * 54 * (1.0 - 0.08 * math.cos(t))) for t in [i * 2 * math.pi / 90 for i in range(90)]]
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(52, 104), (40, 106), (16, 90), (12, 112), (16, 134), (40, 118), (52, 120)]), fill=(170, 160, 126, 230))   # the tail on its stalk
    fd.polygon(sc([(66, 70), (108, 60), (98, 46), (70, 52), (52, 70)]), fill=(170, 160, 126, 220))                              # the soft second dorsal
    fd.polygon(sc([(66, 154), (104, 166), (96, 178), (70, 172), (52, 154)]), fill=(170, 160, 126, 220))                         # the anal
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(8):                                                    # the spiny first dorsal: spines with long threads
        x0 = 112 + k * 7; y0 = 60 + k * 1.2
        tip = (x0 - 6 - k * 1.5, y0 - 30 - (8 - k) * 2)
        d.line(sc([(x0, y0), tip]), fill=OL, width=int(1.6 * S))
        d.line(sc([(x0, y0), tip]), fill=(220, 210, 176, 255), width=int(0.8 * S))
        d.line(sc([tip, (tip[0] - 10 - k, tip[1] + 6 - k * 2)]), fill=(90, 84, 64, 220), width=max(1, int(0.6 * S)))
    for k in range(5):                                                    # anal spines
        x0 = 112 + k * 7; y0 = 162 - k
        d.line(sc([(x0, y0), (x0 - 6, y0 + 16)]), fill=OL, width=int(1.4 * S))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=DO)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 70, cy - 74), (cx + 70, cy - 24)]), fill=DOD)
    sd.ellipse(sc([(cx - 50, cy + 20), (cx + 50, cy + 70)]), fill=DOL)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(10 * S)), body))
    ln = new(); lnd = ImageDraw.Draw(ln)                                   # faint wavy lines
    for k in range(9):
        y = cy - 44 + k * 11
        lnd.line(sc([(cx - 70 + j * 10, y + math.sin(j * 0.9 + k) * 2.4) for j in range(15)]), fill=(150, 140, 110, 110), width=max(1, int(0.8 * S)))
    for k in range(60):
        x, y = rnd.uniform(60, 170), rnd.uniform(64, 160)
        lnd.point(sc([(x, y)]), fill=(240, 230, 190, 160))
    im.alpha_composite(clip_to(ln, body))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 15, cy - 15), (cx + 15, cy + 15)]), fill=(236, 230, 206, 255))       # the thumbprint, ringed pale
    d.ellipse(sc([(cx - 11, cy - 11), (cx + 11, cy + 11)]), fill=(26, 24, 22, 255))
    for k in range(3):
        rr = 3 + k * 2.6
        d.arc(sc([(cx - rr - 1, cy - rr + 1), (cx + rr - 1, cy + rr + 1)]), 200 + k * 30, 340 + k * 20, fill=(70, 66, 60, 255), width=max(1, int(0.6 * S)))
    d.polygon(sc([(150, 118), (134, 108), (132, 132)]), fill=(214, 204, 170, 220), outline=OL)   # the pectoral
    # the head: a steep forehead, the jaws shot out forward and down, a coin in them
    d.polygon(sc([(166, 100), (190, 108), (194, 116), (184, 124), (168, 120)]), fill=(206, 196, 160, 255), outline=OL)
    d.line(sc([(170, 112), (192, 113)]), fill=OL, width=int(1 * S))
    coin(d, 198, 113, 8)
    eye(d, 156, 92, 6, iris=(190, 150, 40, 255))
    d.ellipse(sc([(154, 90), (157, 93)]), fill=(255, 255, 255, 230))
    return im


def dory_top(rnd):
    L = 150
    fins = [[(110, 182), (96, 204), (112, 196), (128, 204), (114, 182)],
            [(106, 92), (84, 104), (104, 108)], [(118, 92), (140, 104), (120, 108)]]
    im = top_fish(L, [6, 10, 12, 11, 8, 4], DO, (170, 160, 126, 255), fins, rnd, eyes=[(106, 52, 4.0), (118, 52, 4.0)], eyecol=(190, 150, 40, 255))
    d = ImageDraw.Draw(im)
    for k in range(8):                                                    # the threaded spines, seen from above as a line
        d.line(sc([(112, 70 + k * 6), (112 + (k % 2 * 2 - 1) * 8, 66 + k * 6)]), fill=(90, 84, 64, 230), width=max(1, int(0.7 * S)))
    d.polygon(sc([(108, 40), (116, 40), (114, 28), (110, 28)]), fill=(206, 196, 160, 255), outline=OL)
    coin(d, 112, 22, 7)
    return im


# ---------------- the nest gourami
GB, GR = (60, 120, 230, 255), (190, 60, 50, 255)


def gourami_side():
    rnd = random.Random(5102)
    spine = [(54 + t * 4.4, 112) for t in range(30)]
    ws = [16, 28, 36, 40, 36, 28, 16]
    fins = [fpoly(spline([(80, 94), (110, 88), (140, 90)], 8), [(124, 80), (96, 74), (64, 80), (46, 90)]),            # the long dorsal
            fpoly(spline([(76, 128), (110, 136), (150, 132)], 8), [(130, 144), (100, 150), (64, 146), (44, 136)]),   # the long anal
            [(58, 106), (30, 80), (18, 76), (28, 96), (24, 112), (28, 128), (18, 148), (30, 144), (58, 118)]]       # the lyre tail
    im, top, bot, body = side_fish(spine, ws, GB, (30, 60, 140, 255), (120, 170, 240, 255), fins, (200, 70, 60, 225), nose=0.2)
    bd = new(); bdd = ImageDraw.Draw(bd)
    for k in range(9):                                                    # the red bands
        x = 70 + k * 12
        bdd.polygon(sc([(x, 70), (x + 6, 70), (x + 2, 160), (x - 4, 160)]), fill=GR)
    im.alpha_composite(clip_to(bd.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    d = ImageDraw.Draw(im)
    for f, tips in (((46, 90), [(30, 92), (20, 100)]), ((44, 136), [(28, 142), (18, 150)]), ((18, 76), [(8, 68)]), ((18, 148), [(8, 158)])):
        d.line(sc([f] + tips), fill=(240, 120, 90, 220), width=max(1, int(0.9 * S)))      # the threads
    for k in range(12):                                                   # blue sheen along the fins
        d.line(sc([(62 + k * 6, 90 - math.sin(k / 3) * 3), (58 + k * 6, 82 - math.sin(k / 3) * 4)]), fill=(90, 150, 240, 180), width=max(1, int(0.6 * S)))
    d.polygon(sc([(150, 126), (138, 140), (142, 128)]), fill=(240, 140, 110, 230), outline=OL)   # the thread-like pelvic
    d.line(sc([(142, 134), (124, 160)]), fill=(240, 140, 110, 230), width=int(1 * S))
    eye(d, 168, 108, 4.4, iris=(160, 30, 30, 255))
    d.line(sc([(182, 116), (186, 114)]), fill=OL, width=int(1.2 * S))
    for k in range(12):                                                   # the raft of bubbles over it
        x, y, r = 76 + k * 7 + rnd.uniform(-3, 3), 60 + rnd.uniform(-3, 3), rnd.uniform(3, 5)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 240, 255, 90), outline=(160, 200, 230, 255), width=max(1, int(0.7 * S)))
        d.arc(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.2, y + r * 0.2)]), 180, 270, fill=(255, 255, 255, 230), width=max(1, int(0.7 * S)))
    return im


def gourami_top(rnd):
    L = 140
    fins = [[(108, 176), (82, 214), (104, 200), (112, 212), (120, 200), (142, 214), (116, 176)],
            [(104, 80), (80, 94), (102, 100)], [(120, 80), (144, 94), (122, 100)]]
    im = top_fish(L, [12, 18, 18, 15, 10, 6], GB, (200, 70, 60, 255), fins, rnd, eyes=[(103, 52, 3.6), (121, 52, 3.6)], eyecol=(160, 30, 30, 255))
    d = ImageDraw.Draw(im)
    for k in range(8):
        y = 72 + k * 12
        d.line(sc([(104, y), (120, y)]), fill=GR, width=int(3 * S))
    return outlined(im, 0.2)


# ---------------- the finder gurnard
GU, GUL, GUD = (210, 70, 56, 255), (246, 200, 180, 255), (130, 34, 30, 255)


def gurnard_side():
    rnd = random.Random(5103)
    spine = [(34 + t * 5.0, 108 + max(0, t - 18) * 0.4) for t in range(30)]
    ws = [8, 12, 18, 24, 30, 32, 26]
    wing = [(150, 116), (126, 112), (96, 116), (70, 132), (62, 150), (84, 160), (118, 154), (144, 132)]
    fins = [fpoly([(70, 98), (130, 96)], [(124, 84), (90, 82), (72, 88)]),                                    # the second dorsal
            fpoly([(70, 120), (126, 124)], [(118, 136), (84, 134), (72, 128)]),                                # the anal
            [(40, 104), (14, 88), (18, 108), (14, 128), (40, 114)]]                                             # the tail
    im, top, bot, body = side_fish(spine, ws, GU, GUD, GUL, fins, (220, 110, 90, 225), nose=0.1)
    # the great blue pectoral, spread like a wing, behind the head
    wg = new(); wgd = ImageDraw.Draw(wg)
    wgd.polygon(sc(wing), fill=(60, 130, 200, 235))
    wg = outlined(wg, 0.9); wgd = ImageDraw.Draw(wg)
    for k in range(7):
        wgd.line(sc([(150, 118), wing[1 + k]]), fill=(30, 70, 130, 220), width=max(1, int(0.8 * S)))
    wgd.line(sc([(146, 120), wing[5]]), fill=(150, 210, 250, 255), width=int(1.8 * S))
    for k in range(16):
        x, y = rnd.uniform(74, 136), rnd.uniform(126, 154)
        wgd.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(140, 220, 255, 230))
    wg.alpha_composite(im); im = wg
    d = ImageDraw.Draw(im)
    # the first dorsal, spiny, and the bony square head
    d.polygon(sc([(140, 82), (146, 64), (152, 60), (160, 66), (166, 84)]), fill=(220, 110, 90, 225), outline=OL)
    d.polygon(sc([(150, 82), (186, 86), (194, 100), (192, 118), (156, 124)]), fill=(196, 76, 60, 255), outline=OL)
    d.line(sc([(160, 90), (184, 96)]), fill=GUD, width=int(1 * S))
    d.line(sc([(186, 112), (194, 112)]), fill=OL, width=int(1.2 * S))
    # three free finger-rays under the head, walking
    for k in range(3):
        x0 = 156 + k * 6
        d.line(sc([(x0, 122), (x0 - 4 + k * 3, 138), (x0 + 2 + k * 4, 148)]), fill=OL, width=int(2.2 * S))
        d.line(sc([(x0, 122), (x0 - 4 + k * 3, 138), (x0 + 2 + k * 4, 148)]), fill=(250, 180, 160, 255), width=int(1.0 * S))
    eye(d, 176, 92, 4.6, iris=(40, 30, 20, 255))
    return im


def gurnard_top(rnd):
    L = 150
    fins = [[(108, 182), (94, 200), (112, 194), (130, 200), (116, 182)],
            [(104, 70), (40, 80), (30, 130), (56, 150), (104, 110)], [(120, 70), (184, 80), (194, 130), (168, 150), (120, 110)]]
    im = top_fish(L, [22, 26, 22, 16, 10, 6], GU, (60, 130, 200, 255), fins, rnd, eyes=[(102, 50, 3.8), (122, 50, 3.8)])
    d = ImageDraw.Draw(im)
    for k in range(10):
        for sgn in (-1, 1):
            d.line(sc([(112 + sgn * 10, 80), (112 + sgn * (40 + k * 6), 80 + k * 7)]), fill=(30, 70, 130, 200), width=max(1, int(0.7 * S)))
    for sgn in (-1, 1):
        for k in range(3):
            d.line(sc([(112 + sgn * 14, 60 + k * 5), (112 + sgn * 26, 56 + k * 7)]), fill=(250, 180, 160, 255), width=int(1.2 * S))
    return im


# ---------------- the steam blenny
BL, BLL, BLD = (236, 150, 150, 255), (252, 214, 206, 255), (180, 90, 96, 255)


def blenny_side():
    rnd = random.Random(5104)
    spine = [(40 + t * 4.8, 116) for t in range(30)]
    ws = [10, 16, 24, 30, 34, 32, 22]
    fins = [fpoly(spline([(52, 106), (110, 96), (170, 94)], 10), [(166, 80), (120, 82), (70, 90), (46, 100)]),   # the long dorsal
            fpoly([(56, 126), (130, 134)], [(124, 146), (80, 140), (56, 134)]),                                 # the anal
            blob(38, 116, 12, 14)]                                                                               # the round tail
    im, top, bot, body = side_fish(spine, ws, BL, BLD, BLL, fins, (240, 180, 176, 225), nose=0.32)
    hd = new(); ImageDraw.Draw(hd).ellipse(sc([(160, 97), (200, 135)]), fill=BL)     # the blunt round head
    hd = outlined(hd, 1.0)
    hs = new(); ImageDraw.Draw(hs).ellipse(sc([(166, 120), (198, 140)]), fill=BLL)
    hd.alpha_composite(clip_to(hs.filter(ImageFilter.GaussianBlur(4 * S)), blob(180, 116, 20, 19)))
    hd.alpha_composite(im); im = hd
    hd2 = new(); ImageDraw.Draw(hd2).ellipse(sc([(166, 99), (200, 133)]), fill=BL)
    hd2.alpha_composite(clip_to(hs.filter(ImageFilter.GaussianBlur(4 * S)), blob(183, 116, 17, 17)))
    im.alpha_composite(hd2)
    mottle(im, body, rnd, 26, [(200, 100, 110, 160), (250, 190, 180, 160)], 2, 5)
    d = ImageDraw.Draw(im)
    fin_rays(d, [(60 + k * 12, 100 - k * 0.6) for k in range(10)], [(56 + k * 12, 88 - k * 0.6) for k in range(10)], BLD)
    d.polygon(sc([(158, 122), (140, 112), (138, 136)]), fill=(250, 200, 196, 230), outline=OL)   # the pectoral, a fan
    fin_rays(d, [(156, 122)] * 4, [(141, 114 + k * 6) for k in range(4)], BLD)
    # the half-shut eye, with a heavy lid
    x, y, r = 178, 100, 5.4
    eye(d, x, y, r, iris=(60, 40, 40, 255))
    d.chord(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), 180, 360, fill=BL, outline=OL, width=max(1, int(0.8 * S)))
    d.line(sc([(x - r, y + 0.4), (x + r, y + 0.4)]), fill=OL, width=int(1.2 * S))
    # the frilled brows: branched tentacles over the eye
    for k in range(3):
        bx = x - 4 + k * 4
        d.line(sc([(bx, y - 6), (bx - 2, y - 16), (bx - 6, y - 22)]), fill=OL, width=int(2 * S))
        d.line(sc([(bx, y - 6), (bx - 2, y - 16), (bx - 6, y - 22)]), fill=(250, 170, 160, 255), width=int(1 * S))
        d.line(sc([(bx - 2, y - 16), (bx + 3, y - 21)]), fill=(250, 170, 160, 255), width=int(1 * S))
    d.arc(sc([(186, 112), (200, 124)]), 100, 200, fill=OL, width=int(1.4 * S))      # a contented mouth
    st = new(); std = ImageDraw.Draw(st)                                  # the steam rising off it
    for k in range(3):
        x0 = 120 + k * 22
        std.line(sc([(x0 + math.sin(j * 0.7 + k) * 4, 70 - j * 4) for j in range(10)]), fill=(255, 255, 255, 120), width=int(2.4 * S))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.4 * S)))
    return im


def blenny_top(rnd):
    L = 140
    fins = [blob(112, 112 + L / 2 + 6, 10, 10),
            [(100, 72), (72, 86), (78, 98), (100, 88)], [(124, 72), (152, 86), (146, 98), (124, 88)]]
    im = top_fish(L, [22, 26, 22, 16, 12, 8], BL, (240, 180, 176, 255), fins, rnd, eyes=[(102, 52, 4.4), (122, 52, 4.4)], eyecol=(60, 40, 40, 255))
    d = ImageDraw.Draw(im)
    for (x, y) in ((102, 52), (122, 52)):
        d.chord(sc([(x - 5.2, y - 5.2), (x + 5.2, y + 5.2)]), 180, 360, fill=BL, outline=OL, width=max(1, int(0.8 * S)))
        for k in range(3):
            d.line(sc([(x - 3 + k * 3, y - 4), (x - 5 + k * 4, y - 14)]), fill=(250, 170, 160, 255), width=int(1.2 * S))
    return im


r = random.Random(5100)
save_all('Fish_Pit_TributeDory', dory_side(), dory_top(r))
save_all('Fish_Pit_NestGourami', gourami_side(), gourami_top(r))
save_all('Fish_Pit_FinderGurnard', gurnard_side(), gurnard_top(r))
save_all('Fish_Pit_SteamBlenny', blenny_side(), blenny_top(r))
print('ok')
