# Redraw: the lamp jaw of the twilight shelf (Fish_Pit_LampJaw). It was a plain dark lump with a mottled side; now it
# is what its description says, all mouth and teeth with a yellow light hung in front of them: a black anglerfish with
# a great underslung jaw thrust forward, rows of long glassy needle teeth lit yellow by its lamp, a rod off its
# forehead ending in a glowing bulb, a tiny pale eye, a warty hide, and a ragged tail.
#   python art_redraw_lampjaw.py <OpenSeas Textures>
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


BK, BKL, BKD = (44, 36, 40, 255), (84, 70, 72, 255), (20, 16, 18, 255)
LAMP, LAMPL = (255, 214, 80, 255), (255, 250, 200, 255)
TOOTH = (236, 236, 222, 255)


def teeth(d, pts, up, rnd, lmin, lmax):
    for k, (x, y) in enumerate(pts):
        L = rnd.uniform(lmin, lmax) * (1.0 if k % 3 else 1.35)
        tip = (x + rnd.uniform(-1.5, 1.5), y + (-L if up else L))
        d.polygon(sc([(x - 1.4, y), (x + 1.4, y), tip]), fill=TOOTH, outline=(120, 110, 90, 255))


def lamp(im, x, y, r):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r * 4, y - r * 4), (x + r * 4, y + r * 4)]), fill=(255, 210, 80, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 1.8 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=LAMP, outline=OL, width=int(0.9 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.2, y - r * 0.1)]), fill=LAMPL)
    for k in range(3):
        a = math.radians(200 + k * 50)
        d.line(sc([(x + math.cos(a) * r, y + math.sin(a) * r), (x + math.cos(a) * (r + 3), y + math.sin(a) * (r + 3))]), fill=LAMP, width=int(0.8 * S))   # little filaments


def jaw_side():
    rnd = random.Random(8101)
    im = new()
    body = spline([(170, 86), (150, 64), (110, 58), (74, 70), (52, 96), (48, 120), (64, 146), (100, 160), (150, 156), (184, 140), (196, 120)], 8)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(56, 108), (24, 84), (10, 92), (18, 112), (8, 130), (22, 138), (56, 124)], 6)), fill=BKD)          # the ragged tail
    for k in range(6): fd.line(sc([(54, 116), (12 + k * 2, 88 + k * 9)]), fill=BKL, width=int(0.7 * S))
    fd.polygon(sc(spline([(96, 62), (84, 46), (70, 54), (72, 72)], 6)), fill=BKD)                                           # a little dorsal
    fd.polygon(sc(spline([(116, 136), (100, 160), (84, 154), (98, 132)], 6)), fill=BKD)                                     # pectoral
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(body[:len(body) // 2]), fill=BKL, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    w = new(); wd = ImageDraw.Draw(w)                                                                                       # warts
    for k in range(40):
        x, y = rnd.uniform(56, 180), rnd.uniform(64, 156); r = rnd.uniform(0.8, 2.0)
        wd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(70, 58, 60, 255))
        wd.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x, y - r * 0.2)]), fill=(104, 90, 90, 255))
    im.alpha_composite(clip_to(w, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the mouth: a great gape, the lower jaw thrust forward past the upper
    mouth = [(198, 92), (150, 104), (128, 112), (150, 124), (210, 134)]
    od.polygon(sc(mouth), fill=(70, 20, 30, 255), outline=OL)
    gl = new(); gld = ImageDraw.Draw(gl); gld.polygon(sc(mouth), fill=(255, 190, 80, 120))
    out.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(4 * S)), mouth))
    od = ImageDraw.Draw(out)
    od.polygon(sc([(150, 124), (210, 134), (214, 142), (160, 140)]), fill=BK, outline=OL)                                     # the lower jaw's lip
    teeth(od, [(198 - k * 6.4, 93 + k * 1.6) for k in range(8)], False, rnd, 6, 11)                                       # upper teeth, down
    teeth(od, [(208 - k * 7, 133 - k * 1.2) for k in range(8)], True, rnd, 7, 13)                                          # lower teeth, up, longer
    eye(od, 160, 82, 2.6, iris=(200, 200, 170, 255))
    # the rod, off the forehead, arcing out over the mouth, and the lamp at its end
    rod = spline([(150, 66), (164, 40), (186, 28), (202, 38), (204, 52)], 10)
    od.line(sc(rod), fill=OL, width=int(3 * S)); od.line(sc(rod), fill=BKL, width=int(1.4 * S))
    lamp(out, 204, 58, 5.5)
    return out


def jaw_top(rnd):
    im = new()
    cx = 112
    body = spline([(cx, 70), (cx - 46, 80), (cx - 60, 118), (cx - 44, 160), (cx - 14, 176), (cx, 178), (cx + 14, 176), (cx + 44, 160), (cx + 60, 118), (cx + 46, 80), (cx, 70)], 8)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(cx, 172), (cx - 22, 206), (cx - 8, 216), (cx, 204), (cx + 8, 216), (cx + 22, 206), (cx, 172)], 6)), fill=BKD)
    for s in (-1, 1): fd.polygon(sc(spline([(cx + s * 50, 130), (cx + s * 74, 146), (cx + s * 64, 160), (cx + s * 44, 146)], 6)), fill=BKD)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BK)
    w = new(); wd = ImageDraw.Draw(w)
    for k in range(50):
        x, y = rnd.uniform(cx - 56, cx + 56), rnd.uniform(76, 174); r = rnd.uniform(0.8, 2.0)
        wd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(76, 62, 64, 255))
    im.alpha_composite(clip_to(w, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.chord(sc([(cx - 50, 62), (cx + 50, 98)]), 180, 360, fill=(70, 20, 30, 255), outline=OL)                                # the gape, seen from above
    teeth(od, [(cx - 44 + k * 8, 80) for k in range(12)], True, rnd, 5, 9)
    for s in (-1, 1): eye(od, cx + s * 18, 96, 2.2, iris=(200, 200, 170, 255))
    rod = [(cx, 100), (cx + 2, 60), (cx, 30)]
    od.line(sc(spline(rod, 8)), fill=OL, width=int(3 * S)); od.line(sc(spline(rod, 8)), fill=BKL, width=int(1.4 * S))
    lamp(out, cx, 24, 5.5)
    return out


# (redrawn in art_redraw590.py) save_all('Fish_Pit_LampJaw', jaw_side(), jaw_top(random.Random(8102)))
print('ok')
