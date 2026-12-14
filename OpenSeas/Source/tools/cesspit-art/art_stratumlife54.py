# The stratum's new life, LIV (PitStratumLifeLIV.cs): the lamp-oil blenny of the drowned lighthouse (a fat yellow blenny
# with frilled brows and a long dorsal, an oily rainbow sheen on it), the diving flyingfish of the drowned lido (a slim
# blue-silver flyingfish with great wing fins striped white at the edges like the changing huts, the lower lobe of its
# tail long), the haberdasher sole of the drowned department store (a flat sole patterned like herringbone tweed, a row
# of stitch-holes down its middle, both eyes on one side, its fin a fringe all round) and the lecturer lanternfish of the
# drowned planetarium (a small dark lanternfish with rows of lights down its belly and a great eye, and on its snout a
# long thin stalk with a bright light at its end, like a lecturer's pointer).
#   python art_stratumlife54.py <OpenSeas Textures>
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





def disc(cx, cy, rx, ry, n=90):
    return [(cx + math.cos(t) * rx, cy + math.sin(t) * ry) for t in [i * 2 * math.pi / n for i in range(n)]]


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


# ---------------- the franked remora
RM, RMB, RML = (150, 138, 120, 255), (80, 72, 62, 255), (214, 206, 190, 255)




def nosed2(spine, ws, nose=0.3):
    """nosed(), but rounded at the head end (the last point) instead of the tail; top is the upper edge."""
    top, bot = nosed(spine[::-1], ws[::-1], nose)
    top, bot = top[::-1], bot[::-1]
    if sum(q[1] for q in top) > sum(q[1] for q in bot): top, bot = bot, top
    return top, bot


def side_fish2(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.3):
    im = new()
    top, bot = nosed2(spine, ws, nose)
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


def topbody(L, ws):
    return poly(*nosed([(112, 112 - L / 2 + t * L / 30) for t in range(31)], ws, 0.1))


BL, BLB, BLL = (224, 182, 54, 255), (150, 112, 30, 255), (250, 228, 140, 255)
FF, FFB, FFL = (90, 140, 200, 255), (40, 70, 120, 255), (220, 232, 242, 255)
SO, SOD = (150, 120, 88, 255), (96, 72, 50, 255)
LF, LFB, LFL = (54, 60, 80, 255), (24, 28, 40, 255), (120, 130, 150, 255)


def blenny_side():
    rnd = random.Random(5401)
    spine = [(44 + t * 4.8, 116) for t in range(30)]
    ws = [10, 20, 30, 38, 42, 46, 46]
    top0, bot0 = nosed2(spine, ws, 0.3)
    dors = [at(top0, x) for x in range(64, 170, 4)]
    anal = [at(bot0, x) for x in range(70, 150, 4)]
    fins = [[(p[0], p[1] + 4) for p in dors] + [(p[0], p[1] - 2 - 9 * max(0.0, math.sin(math.pi * (len(dors) - 1 - i) / (len(dors) - 1))) ** 0.4 - 1.5 * math.sin(i * 1.3)) for i, p in enumerate(reversed(dors))],     # the long dorsal
            [(p[0], p[1] - 4) for p in anal] + [(p[0], p[1] + 8) for p in reversed(anal)],
            [(50, 108), (20, 96), (14, 116), (20, 136), (50, 124)],                                                        # the round tail
            [(at(bot0, 160)[0], at(bot0, 160)[1] - 10), (at(bot0, 148)[0], at(bot0, 148)[1] - 8), (138, at(bot0, 150)[1] + 12), (150, at(bot0, 160)[1] + 14)]]
    im, top, bot, body = side_fish2(spine, ws, BL, BLB, BLL, fins, (210, 150, 50, 240), nose=0.3)
    mottle(im, body, rnd, 22, [(150, 100, 30, 150)], 1.6, 3.4, 0.6)
    sh = new(); sd = ImageDraw.Draw(sh)                                   # the oily sheen, running every colour
    for k in range(7):
        x = 70 + k * 15
        sd.ellipse(sc([(x - 10, 100), (x + 10, 120)]), fill=hue(k / 7, 90, 0.6, 1.0))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    fx = max(q[0] for q in top0)
    d.line(sc(spline([(fx - 2, 124), (fx - 8, 128), (fx - 16, 127)], 4)), fill=OL, width=int(1.6 * S))
    eye(d, fx - 12, 104, 4.6, iris=(60, 40, 20, 255))
    for k, (bx, a) in enumerate(((fx - 14, -1.9), (fx - 9, -1.4))):     # the frilled brows
        tip = (bx + math.cos(a) * 12, 98 + math.sin(a) * 12)
        d.line(sc([(bx, 99), tip]), fill=OL, width=int(2.4 * S)); d.line(sc([(bx, 99), tip]), fill=(210, 150, 50, 255), width=int(1.2 * S))
        for j in range(3):
            q = (bx + math.cos(a) * (5 + j * 3), 98 + math.sin(a) * (5 + j * 3))
            d.line(sc([q, (q[0] + 3, q[1] - 1)]), fill=OL, width=int(1.4 * S))
    return im


def blenny_top(rnd):
    L = 150
    fins = [[(104, 184), (96, 204), (112, 210), (128, 204), (120, 184)],
            [(98, 82), (72, 96), (76, 108), (100, 98)], [(126, 82), (152, 96), (148, 108), (124, 98)]]
    im = top_fish(L, [26, 30, 26, 18, 10, 5], BL, (210, 150, 50, 255), fins, rnd, eyes=[(100, 50, 4.0), (124, 50, 4.0)], eyecol=(60, 40, 20, 255))
    sh = new(); sd = ImageDraw.Draw(sh)
    for k in range(5):
        sd.ellipse(sc([(100, 60 + k * 18), (124, 80 + k * 18)]), fill=hue(k / 6, 70, 0.6, 1.0))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), topbody(L, [26, 30, 26, 18, 10, 5])))
    d = ImageDraw.Draw(im)
    for ex in (100, 124):
        d.line(sc([(ex, 44), (ex + (ex - 112) * 0.3, 32)]), fill=OL, width=int(2.4 * S)); d.line(sc([(ex, 44), (ex + (ex - 112) * 0.3, 32)]), fill=(210, 150, 50, 255), width=int(1.2 * S))
    return im


def flyer_side():
    rnd = random.Random(5402)
    spine = [(40 + t * 5.2, 116) for t in range(30)]
    ws = [6, 12, 20, 26, 28, 28, 24]
    top0, bot0 = nosed2(spine, ws, 0.3)
    p1 = at(top0, 152)
    r2 = at(top0, 120)
    wing = [(p1[0], p1[1] + 6), (r2[0], r2[1] + 6), (58, 86), (60, 70), (100, 72)]                                     # the great wing, raised and back from the shoulder
    fins = [wing,
            [(at(bot0, 96)[0], at(bot0, 96)[1] - 4), (at(bot0, 84)[0], at(bot0, 84)[1] - 4), (66, at(bot0, 84)[1] + 18), (60, at(bot0, 84)[1] + 14)],   # the pelvic wings
            [(46, 112), (22, 84), (16, 88), (32, 116), (6, 156), (14, 160), (46, 122)]]                                  # the tail, the lower lobe long
    im, top, bot, body = side_fish2(spine, ws, FF, FFB, FFL, fins, (150, 190, 230, 230), nose=0.3)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # the wing's rays, and its edge striped white like the huts
        t = k / 4
        tip = (60 + (100 - 60) * t, 70 + (72 - 70) * t)
        d.line(sc([(p1[0] - 8, p1[1] + 4), tip]), fill=(70, 110, 170, 255), width=max(1, int(0.7 * S)))
    for k in range(6):
        x = 62 + k * 6
        d.line(sc([(x, 70.4 + k * 0.3), (x + 3, 70.6 + k * 0.3)]), fill=(255, 255, 255, 255), width=int(2 * S))
    d.line(sc([(60, 120), (190, 118)]), fill=(200, 220, 240, 200), width=max(1, int(1 * S)))
    fx = max(q[0] for q in top0)
    d.line(sc([(fx - 8, 122), (fx, 120)]), fill=OL, width=int(1.2 * S))
    eye(d, fx - 12, 112, 4.6, iris=(20, 30, 50, 255))
    return im


def flyer_top(rnd):
    L = 150
    fins = [[(108, 186), (90, 214), (112, 204), (134, 214), (116, 186)],
            [(104, 76), (20, 104), (18, 116), (50, 120), (104, 98)], [(120, 76), (204, 104), (206, 116), (174, 120), (120, 98)],   # the wings, spread wide
            [(106, 140), (80, 160), (84, 166), (108, 150)], [(118, 140), (144, 160), (140, 166), (116, 150)]]
    im = top_fish(L, [12, 16, 14, 10, 6, 3], FF, (150, 190, 230, 255), fins, rnd, eyes=[(104, 50, 3.6), (120, 50, 3.6)], eyecol=(20, 30, 50, 255))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(6):
            x = 112 + s * (34 + k * 13)
            d.line(sc([(x, 102 + k * 2), (x + s * 5, 104 + k * 2)]), fill=(255, 255, 255, 255), width=int(2 * S))
        for k in range(4):
            d.line(sc([(112 + s * 10, 84), (112 + s * (60 + k * 22), 106 + k * 3)]), fill=(70, 110, 170, 255), width=max(1, int(0.7 * S)))
    return im


def tweed(im, body, box, rot=0):
    s = new(); d = ImageDraw.Draw(s)
    x0, y0, x1, y1 = box
    k = 0
    for x in range(int(x0), int(x1), 6):                                 # herringbone: columns of slanted strokes, alternating
        sgn = 1 if k % 2 == 0 else -1
        for y in range(int(y0), int(y1), 3):
            a, b = (x, y), (x + 5, y + sgn * 3)
            if rot: a, b = (a[1], a[0]), (b[1], b[0])
            d.line(sc([a, b]), fill=(120, 92, 64, 200) if (y // 3) % 2 else (176, 148, 112, 200), width=max(1, int(0.9 * S)))
        k += 1
    im.alpha_composite(clip_to(s, body))


def sole_view(rnd, east):
    im = new()
    if east:
        body = disc(116, 112, 76, 44)
        fringe = disc(116, 112, 84, 52)
    else:
        body = disc(112, 116, 44, 76)
        fringe = disc(112, 116, 52, 84)
    fl = new(); ImageDraw.Draw(fl).polygon(sc(fringe), fill=(130, 104, 76, 240))
    tail = [(36, 100), (20, 90), (16, 112), (20, 134), (36, 124)] if east else [(100, 188), (90, 210), (112, 206), (134, 210), (124, 188)]
    ImageDraw.Draw(fl).polygon(sc(tail), fill=(130, 104, 76, 240))
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    if east:
        for k in range(40):
            a = k * math.pi * 2 / 40
            d.line(sc([(116 + math.cos(a) * 76, 112 + math.sin(a) * 44), (116 + math.cos(a) * 84, 112 + math.sin(a) * 52)]), fill=(100, 78, 56, 255), width=max(1, int(0.6 * S)))
    else:
        for k in range(40):
            a = k * math.pi * 2 / 40
            d.line(sc([(112 + math.cos(a) * 44, 116 + math.sin(a) * 76), (112 + math.cos(a) * 52, 116 + math.sin(a) * 84)]), fill=(100, 78, 56, 255), width=max(1, int(0.6 * S)))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SO)
    im.alpha_composite(outlined(b, 1.0))
    tweed(im, body, (30, 60, 200, 170) if east else (60, 30, 170, 200), rot=0)
    d = ImageDraw.Draw(im)
    if east:                                                              # the row of stitch holes down its middle, a dart, the eyes
        for k in range(14):
            x = 54 + k * 8.4
            d.line(sc([(x, 112), (x + 4, 112)]), fill=(240, 228, 200, 255), width=int(1 * S))
        eye(d, 172, 98, 4.2, iris=(50, 40, 30, 255)); eye(d, 178, 110, 3.8, iris=(50, 40, 30, 255))
        d.line(sc([(186, 118), (192, 114)]), fill=OL, width=int(1.4 * S))
    else:
        for k in range(14):
            y = 58 + k * 8.4
            d.line(sc([(112, y), (112, y + 4)]), fill=(240, 228, 200, 255), width=int(1 * S))
        eye(d, 104, 50, 4.2, iris=(50, 40, 30, 255)); eye(d, 118, 44, 3.8, iris=(50, 40, 30, 255))
    return im


def lantern_side():
    rnd = random.Random(5404)
    spine = [(48 + t * 4.6, 116) for t in range(30)]
    ws = [8, 16, 26, 32, 34, 34, 30]
    top0, bot0 = nosed2(spine, ws, 0.3)
    fins = [fpoly([at(top0, 104), at(top0, 130)], [(124, at(top0, 124)[1] - 14), (106, at(top0, 106)[1] - 10)]),
            fpoly([at(top0, 66), at(top0, 74)], [(72, at(top0, 72)[1] - 6), (66, at(top0, 66)[1] - 5)]),                   # the little fatty fin
            fpoly([at(bot0, 96), at(bot0, 76)], [(78, at(bot0, 78)[1] + 10), (96, at(bot0, 96)[1] + 8)]),
            [(54, 110), (30, 92), (26, 96), (38, 116), (26, 136), (30, 140), (54, 122)]]
    im, top, bot, body = side_fish2(spine, ws, LF, LFB, LFL, fins, (70, 80, 100, 230), nose=0.3)
    d = ImageDraw.Draw(im)
    for k in range(13):                                                   # the rows of lights down its belly and flank
        x = 66 + k * 9
        glowdot(im, x, at(bot0, x)[1] - 4, 2.2, (120, 210, 255, 230), 1.2)
        if 3 < k < 11: glowdot(im, x + 4, at(bot0, x)[1] - 11, 1.8, (120, 210, 255, 200), 1.0)
    d = ImageDraw.Draw(im)
    fx = max(q[0] for q in top0)
    d.line(sc([(fx - 14, 126), (fx, 121)]), fill=OL, width=int(1.4 * S))
    eye(d, fx - 12, 108, 7, iris=(10, 14, 24, 255))                         # the great eye
    stalk = spline([(fx - 2, 106), (fx + 10, 88), (fx + 22, 76), (fx + 30, 72)], 6)   # the pointer, out from its snout
    d.line(sc(stalk), fill=OL, width=int(2.4 * S)); d.line(sc(stalk), fill=(110, 120, 140, 255), width=int(1.2 * S))
    glowdot(im, stalk[-1][0], stalk[-1][1], 8, (200, 240, 255, 150), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(stalk[-1][0] - 2.6, stalk[-1][1] - 2.6), (stalk[-1][0] + 2.6, stalk[-1][1] + 2.6)]), fill=(240, 252, 255, 255), outline=OL)
    return im


def lantern_top(rnd):
    L = 140
    fins = [[(104, 180), (92, 202), (112, 194), (132, 202), (120, 180)],
            [(102, 82), (86, 100), (100, 102)], [(122, 82), (138, 100), (124, 102)]]
    im = top_fish(L, [18, 20, 18, 12, 7, 4], LF, (70, 80, 100, 255), fins, rnd, eyes=[(100, 56, 6.0), (124, 56, 6.0)], eyecol=(10, 14, 24, 255))
    for k in range(7):
        for s in (-1, 1):
            glowdot(im, 112 + s * 12, 80 + k * 14, 1.8, (120, 210, 255, 220), 1.0)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 44), (112, 18)]), fill=OL, width=int(2.4 * S)); d.line(sc([(112, 44), (112, 18)]), fill=(110, 120, 140, 255), width=int(1.2 * S))
    glowdot(im, 112, 16, 7, (200, 240, 255, 150), 3.5)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(109.4, 13.4), (114.6, 18.6)]), fill=(240, 252, 255, 255), outline=OL)
    return im


r = random.Random(5400)
save_all('Fish_Pit_LampOilBlenny', blenny_side(), blenny_top(r))
save_all('Fish_Pit_DivingFlyingfish', flyer_side(), flyer_top(r))
save_all('Fish_Pit_HaberdasherSole', sole_view(r, True), sole_view(r, False))
save_all('Fish_Pit_LecturerLanternfish', lantern_side(), lantern_top(r))
print('ok')
