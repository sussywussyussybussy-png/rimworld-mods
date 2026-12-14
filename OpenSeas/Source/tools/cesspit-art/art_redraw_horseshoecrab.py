# Redraw: the horseshoe crab of the amber trench (Fish_Pit_HorseshoeCrab). It was a flat olive dome with a stick for a
# tail. Now, from above: a glossy domed shield the brown of old amber, lit from one side, with its three keels, the two
# kidney-shaped compound eyes on the side keels and the two little eyes at the front; the hinged plate behind with its
# six movable spines a side; the walking legs and the book gills peeping out under the rim, their joints blue with its
# blood; a ringed shining tail spike; two limpets and a worm tube riding on the shield.
#   python art_redraw_horseshoecrab.py <OpenSeas Textures>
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





AMB, AMBL, AMBD, AMBH = (150, 98, 40, 255), (214, 160, 76, 255), (84, 50, 22, 255), (255, 226, 160, 255)
BLUE = (90, 150, 220, 255)


def crab_top():
    """Head at the top, 224 square."""
    im = new(); rnd = random.Random(4471)
    cx = 112
    # under the rim: the walking legs and the book gills, blue at the joints
    lg = new(); ld = ImageDraw.Draw(lg)
    for sx in (-1, 1):
        for k, (y, l, a) in enumerate([(70, 13, -0.5), (82, 15, -0.15), (94, 15, 0.15), (104, 13, 0.45)]):
            x0 = cx + sx * 54
            x1 = x0 + sx * l * math.cos(a); y1 = y + l * math.sin(a)
            ld.line(sc([(x0, y), (x1, y1)]), fill=OL, width=int(5 * S)); ld.line(sc([(x0, y), (x1, y1)]), fill=(120, 84, 48, 255), width=int(3 * S))
            ld.ellipse(sc([(x1 - 2.4, y1 - 2.4), (x1 + 2.4, y1 + 2.4)]), fill=BLUE, outline=OL)
            ld.line(sc([(x1, y1), (x1 + sx * 5, y1 - 3)]), fill=OL, width=int(1.4 * S)); ld.line(sc([(x1, y1), (x1 + sx * 5, y1 + 1)]), fill=OL, width=int(1.4 * S))
    im.alpha_composite(lg)
    # the tail spike, ringed, shining
    tail = [(cx + 0.6 * math.sin(t * 0.3) * 2, 150 + t * 2.4) for t in range(30)]
    td = ImageDraw.Draw(im)
    td.polygon(sc([(cx - 5, 150), (cx + 5, 150), (cx + 1.2, 220), (cx - 1.2, 220)]), fill=AMBD, outline=OL)
    for y in range(156, 218, 8):
        w = 5 - (y - 150) / 70 * 3.8
        td.line(sc([(cx - w, y), (cx + w, y)]), fill=(60, 36, 16, 255), width=int(0.8 * S))
    td.line(sc([(cx - 1.4, 152), (cx - 0.4, 216)]), fill=AMBH, width=int(0.9 * S))
    # the hinged plate behind, with its movable spines
    plate = spline([(cx - 46, 100), (cx - 44, 122), (cx - 26, 146), (cx, 156), (cx + 26, 146), (cx + 44, 122), (cx + 46, 100)], 8)
    pl = new(); pd = ImageDraw.Draw(pl)
    for sx in (-1, 1):
        for k in range(6):
            t = (k + 0.5) / 6
            x = cx + sx * (46 - 22 * t); y = 104 + 42 * t
            pd.polygon(sc([(x, y - 2.4), (x + sx * 10, y + 3), (x, y + 2.4)]), fill=AMBD, outline=OL)
        pd.polygon(sc([(cx + sx * 44, 102), (cx + sx * 56, 98), (cx + sx * 46, 110)]), fill=AMBD, outline=OL)
    pd.polygon(sc(plate + [(cx + 46, 96), (cx - 46, 96)]), fill=AMB, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 100), (cx, 152)]), fill=AMBL, width=int(6 * S))
    for sx in (-1, 1): gd.line(sc(spline([(cx + sx * 20, 102), (cx + sx * 18, 128), (cx + sx * 10, 148)], 6)), fill=AMBD, width=int(3 * S))
    pl.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), plate + [(cx + 46, 96), (cx - 46, 96)]))
    for sx in (-1, 1):
        for k in range(5):
            y = 108 + k * 8
            ImageDraw.Draw(pl).ellipse(sc([(cx + sx * 28 - 2.4 + k * sx * -2.5, y - 1.6), (cx + sx * 28 + 2.4 + k * sx * -2.5, y + 1.6)]), fill=(70, 40, 18, 255))
    im.alpha_composite(pl)
    # the shield: a horseshoe dome
    shield = spline([(cx - 60, 104), (cx - 62, 72), (cx - 52, 38), (cx - 30, 16), (cx, 10), (cx + 30, 16), (cx + 52, 38), (cx + 62, 72), (cx + 60, 104), (cx + 40, 98), (cx, 96), (cx - 40, 98)], 10)
    d = ImageDraw.Draw(im)
    d.polygon(sc(shield), fill=AMB, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 54, 10), (cx + 30, 92)]), fill=AMBL)                         # lit from the upper left
    gd.ellipse(sc([(cx + 10, 40), (cx + 72, 108)]), fill=AMBD)
    gd.line(sc(spline([(cx - 58, 100), (cx - 60, 70), (cx - 50, 38), (cx - 28, 16), (cx, 12)], 8)), fill=AMBH, width=int(2.4 * S))   # the rim's glint
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(10 * S)), shield))
    # the three keels
    k3 = new(); kd = ImageDraw.Draw(k3)
    kd.line(sc([(cx, 16), (cx, 94)]), fill=AMBD, width=int(3 * S)); kd.line(sc([(cx - 1, 18), (cx - 1, 92)]), fill=AMBH, width=int(1 * S))
    for sx in (-1, 1):
        k = spline([(cx + sx * 18, 26), (cx + sx * 30, 50), (cx + sx * 32, 76), (cx + sx * 30, 96)], 8)
        kd.line(sc(k), fill=AMBD, width=int(3 * S)); kd.line(sc([(x - 1, y) for x, y in k]), fill=AMBL, width=int(1 * S))
    im.alpha_composite(clip_to(k3.filter(ImageFilter.GaussianBlur(0.6 * S)), shield))
    # pits and freckles on the shell
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(70):
        x, y = rnd.uniform(cx - 56, cx + 56), rnd.uniform(16, 100)
        r = rnd.uniform(0.4, 1.3)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(70, 40, 16, 140))
    im.alpha_composite(clip_to(sp, shield))
    # a big soft highlight, the gloss of the amber
    hl = new(); ImageDraw.Draw(hl).ellipse(sc([(cx - 40, 22), (cx - 8, 44)]), fill=(255, 240, 200, 120))
    im.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(4 * S)), shield))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the eyes: the kidney compound eyes on the side keels, the two little ones at the front
    for sx in (-1, 1):
        ex = cx + sx * 31
        od.ellipse(sc([(ex - 3.5, 40), (ex + 3.5, 52)]), fill=(26, 20, 16, 255), outline=OL)
        od.ellipse(sc([(ex - 1.6 + sx * -0.6, 42), (ex + 0.4 + sx * -0.6, 45)]), fill=(230, 220, 190, 255))
        od.ellipse(sc([(cx + sx * 3 - 1.2, 18), (cx + sx * 3 + 1.2, 20.4)]), fill=(26, 20, 16, 255))
    # riders: two limpets and a worm tube
    for (x, y, r) in [(cx + 22, 70, 5), (cx - 38, 80, 3.6)]:
        od.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=(200, 196, 180, 255), outline=OL)
        for a in range(0, 360, 45):
            od.line(sc([(x, y), (x + math.cos(math.radians(a)) * r * 0.9, y + math.sin(math.radians(a)) * r * 0.75)]), fill=(150, 144, 128, 255), width=int(0.5 * S))
        od.ellipse(sc([(x - r * 0.25, y - r * 0.25), (x + r * 0.25, y + r * 0.25)]), fill=(240, 236, 224, 255))
    worm = spline([(cx - 14, 60), (cx - 22, 56), (cx - 26, 64), (cx - 20, 70)], 8)
    od.line(sc(worm), fill=OL, width=int(3 * S)); od.line(sc(worm), fill=(236, 230, 214, 255), width=int(1.6 * S))
    return out


top = crab_top()
save_all('Fish_Pit_HorseshoeCrab', top.rotate(-90, resample=Image.BICUBIC), top)
print('ok')
