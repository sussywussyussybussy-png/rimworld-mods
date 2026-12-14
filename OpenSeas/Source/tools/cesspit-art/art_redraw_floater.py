# Redraw (14 Dec): the floater of the open eye, which was a white hair with a few dots on it.
#   Fish_Pit_Floater    a see-through glassy thread as long as an eel, a chain of clear cells along it like beads in a
#                       tube, each ringed bright where the light bends round it; one knot tied in it and a loop thrown;
#                       one end swollen a little and paler, with two specks; a faint halo; side on, and from above
#   python art_redraw_floater.py "<mod>/Textures/OpenSeas"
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


def floater(seed, L=190):
    random.seed(seed)
    im = new()
    # the line of it: a lazy squiggle with one loop thrown in it, head to the right
    pts = []
    x0, y0 = 112 - L / 2, 112
    n = 9
    ph = random.uniform(0, 6.28)
    for i in range(n):
        t = i / (n - 1.0)
        pts.append((x0 + L * t, y0 + math.sin(ph + t * 7.5) * 16 + random.uniform(-4, 4)))
    sp = spline(pts, 14)
    # the loop: a small circle thrown in the thread a third of the way along
    k = len(sp) // 3
    lx, ly = sp[k]
    loop = [(lx + 13 * math.sin(a / 30.0 * 6.283), ly - 13 + 13 * math.cos(a / 30.0 * 6.283)) for a in range(31)]
    spine = sp[:k] + loop + sp[k:]
    ws = []
    for i in range(len(spine)):
        t = i / (len(spine) - 1.0)
        ws.append(7.0 + 3.5 * (t ** 6) * 1.0 - 3.0 * (1 - t) ** 8)             # thin at the tail, a little swollen at the head
    top, bot = tube(spine, ws)
    halo = new(); hd = ImageDraw.Draw(halo)
    hd.line(sc(spine), fill=(200, 230, 255, 90), width=int(16 * S))
    im.alpha_composite(halo.filter(ImageFilter.GaussianBlur(5 * S)))
    body = new(); bd = ImageDraw.Draw(body)
    for i in range(len(spine) - 1):                                              # the glass of it, in short pieces so the loop reads
        q = tube(spine[i:i + 2], ws[i:i + 2])
        bd.polygon(sc(poly(q[0], q[1])), fill=(178, 208, 230, 150))
    rims = new(); rd = ImageDraw.Draw(rims)
    rd.line(sc(top), fill=(236, 248, 255, 235), width=int(1.3 * S))
    rd.line(sc(bot), fill=(120, 150, 178, 220), width=int(1.1 * S))
    # the cells: clear beads in the tube, ringed bright, every few units
    cells = new(); cd = ImageDraw.Draw(cells)
    i = 6
    while i < len(spine) - 6:
        x, y = spine[i]; w = ws[i]
        r = w * random.uniform(0.38, 0.5)
        cd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(210, 232, 248, 120), outline=(248, 252, 255, 255), width=int(0.9 * S))
        cd.ellipse(sc([(x - r * 0.45, y - r * 0.7), (x - r * 0.05, y - r * 0.3)]), fill=(255, 255, 255, 230))
        cd.arc(sc([(x - r, y - r), (x + r, y + r)]), 20, 160, fill=(90, 120, 150, 220), width=int(0.7 * S))
        i += random.randint(5, 9)
    # the knot: a twist two thirds along
    kx, ky = spine[int(len(spine) * 0.68)]
    cd.ellipse(sc([(kx - 5.5, ky - 5), (kx + 5.5, ky + 5)]), fill=(196, 222, 240, 170), outline=(248, 252, 255, 255), width=int(1.0 * S))
    cd.arc(sc([(kx - 4, ky - 3.5), (kx + 4, ky + 3.5)]), 200, 340, fill=(110, 140, 170, 255), width=int(1.0 * S))
    cd.line(sc([(kx - 3, ky + 3), (kx + 3, ky - 3)]), fill=(240, 250, 255, 240), width=int(1.0 * S))
    # the head: swollen a little, paler, two specks
    hx, hy = spine[-1]
    cd.ellipse(sc([(hx - 7, hy - 5.5), (hx + 4, hy + 5.5)]), fill=(222, 240, 252, 210), outline=(248, 252, 255, 255), width=int(1.0 * S))
    cd.ellipse(sc([(hx - 1.5, hy - 2.6), (hx + 0.4, hy - 0.8)]), fill=(30, 40, 60, 255))
    cd.ellipse(sc([(hx - 1.5, hy + 0.8), (hx + 0.4, hy + 2.6)]), fill=(30, 40, 60, 255))
    lay = new(); lay.alpha_composite(body); lay.alpha_composite(rims); lay.alpha_composite(cells)
    lay = outlined(lay, 0.8)
    a = lay.split()[3].point(lambda v: v * 200 // 255)                           # the outline only half there: it is glass
    lay.putalpha(Image.composite(lay.split()[3], a, (body.split()[3].point(lambda v: 255 if v > 10 else 0))))
    im.alpha_composite(lay)
    return im


east = floater(611)
north = rot90(floater(612, L=176))
save_all('Fish_Pit_Floater', east, north)
for nm in ('east', 'north'):
    a = np.array(Image.open(os.path.join(T, 'FishAnimal', 'Fish_Pit_Floater_' + nm + '.png')))[:, :, 3] > 40
    ys, xs = np.where(a)
    print(nm, round((xs.max() - xs.min() + 1) / 224.0, 3), round((ys.max() - ys.min() + 1) / 224.0, 3))
