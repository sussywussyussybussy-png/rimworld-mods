# Redraw the pelican eel (one of the flattest fish in the pit, by the boring ranking).
#   Fish_Pit_PelicanEel   the black maw's gulper: a velvet-black eel that is nearly all mouth. The upper jaw a long thin
#                         hinge with a row of needle teeth and a pin of an eye right at the snout; the lower jaw a pouch
#                         of stretched dark-red skin with the light showing through it and the stretch lines across it;
#                         a low fin ridge all down the back; the body narrowing to a whip that ends in a pink-red lure,
#                         lit, with filaments trailing from it
#   python art_redraw_pelicaneel.py <OpenSeas Textures>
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





# ---- the pelican eel
VEL, VELL, VELD = (34, 30, 40, 255), (70, 62, 84, 255), (16, 14, 20, 255)
POUCH, POUCHL, POUCHD = (96, 26, 40, 255), (168, 62, 78, 255), (50, 12, 22, 255)
LURE = (255, 110, 150)


def lure(im, x, y, r, rnd):
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.ellipse(sc([(x - r * 4, y - r * 4), (x + r * 4, y + r * 4)]), fill=LURE + (150,))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(r * 1.6 * S)))
    g2 = new(); ImageDraw.Draw(g2).ellipse(sc([(x - r * 1.8, y - r * 1.8), (x + r * 1.8, y + r * 1.8)]), fill=LURE + (230,))
    im.alpha_composite(g2.filter(ImageFilter.GaussianBlur(r * 0.7 * S)))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                                                     # the filaments
        a = rnd.uniform(2.2, 4.0)
        pts = spline([(x, y), (x + math.cos(a) * r * 2.2, y + math.sin(a) * r * 2.2 + rnd.uniform(-1, 1)), (x + math.cos(a) * r * 4, y + math.sin(a) * r * 3.6 + rnd.uniform(-2, 2))], 6)
        d.line(sc(pts), fill=(255, 150, 180, 200), width=int(0.6 * S))
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 120, 160, 255))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.2, y)]), fill=(255, 230, 240, 255))


def pelican_side():
    im = new()
    rnd = random.Random(5291)
    # the body: from the jaw's hinge back in a long S to the whip
    spine = spline([(150, 92), (122, 100), (96, 112), (70, 116), (48, 110), (30, 118), (16, 132), (8, 142)], 8)
    ws = [14, 12, 9, 7, 5, 3.5, 2.2, 1.4]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    ridge = [(top[i][0], top[i][1] - 3.2 * (1 - i / len(top))) for i in range(0, int(len(top) * 0.8))]
    fd.polygon(sc(ridge + top[:int(len(top) * 0.8)][::-1]), fill=VELD)                                   # the low fin ridge
    im.alpha_composite(outlined(fl, 0.8))
    # the pouch: a balloon hung from the lower jaw, from the snout back to the throat
    pouch = spline([(212, 74), (214, 102), (204, 138), (180, 162), (150, 166), (128, 150), (124, 124), (140, 100), (160, 90), (212, 74)], 10)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=VEL)
    sh = new(); sd = ImageDraw.Draw(sh)                                                                   # velvet: a sheen down the back
    sd.line(sc([(p[0], p[1] + 1.2) for p in top[:int(len(top) * 0.7)]]), fill=VELL[:3] + (150,), width=int(2.2 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(1.4 * S)), body))
    pl = new(); pd = ImageDraw.Draw(pl)
    pd.polygon(sc(pouch), fill=POUCH)
    tone = new(); td = ImageDraw.Draw(tone)                                                               # the light through the stretched skin
    td.ellipse(sc([(150, 104), (200, 150)]), fill=POUCHL[:3] + (190,))
    td.ellipse(sc([(126, 128), (170, 170)]), fill=POUCHD[:3] + (200,))
    pl.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(7 * S)), pouch))
    ln = new(); lnd = ImageDraw.Draw(ln)                                                                  # the stretch lines, fanned from the hinge
    for k in range(9):
        a = math.radians(12 + k * 11)
        lnd.line(sc(spline([(150, 92), (150 + math.cos(a) * 30, 92 + math.sin(a) * 34), (150 + math.cos(a) * 70, 92 + math.sin(a) * 80)], 8)), fill=(40, 8, 16, 150), width=int(0.7 * S))
    pl.alpha_composite(clip_to(ln, pouch))
    im.alpha_composite(pl)
    # the upper jaw: a long thin blade from the hinge to the snout, needle teeth along it
    jaw = spline([(140, 92), (160, 80), (188, 70), (214, 66), (218, 72), (196, 78), (166, 88), (150, 96)], 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(jaw), fill=VEL)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(12):                                                                                    # the needle teeth
        x = 158 + k * 4.8; y = 84 - (x - 158) * 0.24 + 4
        od.line(sc([(x, y), (x + 0.6, y + 3.4)]), fill=(232, 228, 214, 255), width=int(0.8 * S))
    for k in range(9):
        x = 160 + k * 5.6; y = 104 + (x - 160) * 0.05 - (x - 160) ** 2 * 0.004
        od.line(sc([(x, y + 2), (x + 0.6, y - 1.6)]), fill=(232, 228, 214, 200), width=int(0.7 * S))
    od.line(sc([(150, 94), (156, 100)]), fill=OL, width=int(1.2 * S))                                    # the hinge
    eye(od, 208, 69, 2.4, iris=(20, 20, 30, 255))
    tip = spine[-1]
    lure(out, tip[0], tip[1], 2.8, rnd)
    for k in range(10):                                                                                   # faint photophores down the flank
        i = int(len(spine) * (0.08 + k * 0.06)); x, y = spine[i]
        od = ImageDraw.Draw(out)
        od.ellipse(sc([(x - 0.7, y + 0.6), (x + 0.7, y + 2.0)]), fill=(170, 120, 200, 170))
    return out


def pelican_top():
    im = new()
    rnd = random.Random(5292)
    cx = 112
    spine = spline([(cx, 70), (cx + 4, 100), (cx - 6, 132), (cx + 8, 164), (cx - 4, 192), (cx + 2, 212)], 8)
    top, bot = tubei(spine, [16, 11, 8, 5, 3, 1.4])
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=VEL)
    # the mouth from above: the open pouch, a wide dark bowl, the upper jaw's two arms round it
    bowl = spline([(cx, 74), (cx + 40, 62), (cx + 56, 34), (cx + 40, 12), (cx, 8), (cx - 40, 12), (cx - 56, 34), (cx - 40, 62), (cx, 74)], 10)
    pl = new(); pd = ImageDraw.Draw(pl)
    pd.polygon(sc(bowl), fill=POUCH)
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - 34, 16), (cx + 34, 60)]), fill=POUCHD[:3] + (230,))
    td.ellipse(sc([(cx - 50, 30), (cx - 30, 56)]), fill=POUCHL[:3] + (150,))
    td.ellipse(sc([(cx + 30, 30), (cx + 50, 56)]), fill=POUCHL[:3] + (150,))
    pl.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(6 * S)), bowl))
    im.alpha_composite(pl)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                                                      # the jaw's arms
        arm = spline([(cx + s * 6, 72), (cx + s * 42, 60), (cx + s * 56, 34), (cx + s * 40, 10), (cx + s * 10, 4)], 8)
        d.line(sc(arm), fill=VEL, width=int(5 * S), joint='curve')
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        for k in range(8):
            t = 0.15 + k * 0.1
            x = cx + s * (6 + 50 * math.sin(t * math.pi)); y = 72 - t * 66
            od.line(sc([(x, y), (x - s * 2.6, y)]), fill=(232, 228, 214, 230), width=int(0.7 * S))
        eye(od, cx + s * 8, 6, 2.0, iris=(20, 20, 30, 255))
    tip = spine[-1]
    lure(out, tip[0], tip[1], 3.0, rnd)
    return out


save_all('Fish_Pit_PelicanEel', pelican_side(), pelican_top())
print('ok')
