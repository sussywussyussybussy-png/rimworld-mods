# Round 542 (14 Dec): the kraken's garden's shell middens, dragged spars and pulled buoys (PitPlacesH.cs, KrakenLayout).
#   python art_kraken542.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (26, 24, 20, 255)
def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out




def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in pts]


def middens(seed):
    rnd = random.Random(seed)
    im = new()
    shadow(im, 64, 70, 34, 24, 80)
    d = ImageDraw.Draw(im)
    items = []
    for k in range(rnd.randint(26, 34)):
        a = rnd.uniform(0, 2 * math.pi); r = 26 * math.sqrt(rnd.random())
        items.append((64 + math.cos(a) * r, 64 + math.sin(a) * r * 0.75, rnd.random()))
    items.sort(key=lambda t: t[1])
    for x, y, kind in items:
        a = rnd.uniform(0, 2 * math.pi)
        if kind < 0.35:          # a crab back, cracked open
            pts = rot([(-6, 0), (-4, -4), (0, -5), (4, -4), (6, 0), (3, 3), (-3, 3)], x, y, a)
            d.polygon(sc(pts), fill=rnd.choice([(196, 90, 60, 255), (210, 120, 70, 255)]), outline=OL)
            d.line(sc(rot([(-2, -4), (1, 2)], x, y, a)), fill=OL, width=max(1, int(0.7 * S)))
        elif kind < 0.7:         # a clam half, ribbed
            pts = rot([(-5, 2), (-5, -1), (-3, -4), (0, -5), (3, -4), (5, -1), (5, 2)], x, y, a)
            d.polygon(sc(pts), fill=rnd.choice([(230, 222, 204, 255), (212, 200, 180, 255)]), outline=OL)
            for k in (-2.5, 0, 2.5): d.line(sc(rot([(k * 0.6, 1.5), (k, -3.5)], x, y, a)), fill=(150, 140, 120, 255), width=max(1, int(0.5 * S)))
        else:                    # a whelk, drilled
            pts = rot([(-2, 4), (-3.5, 0), (-2, -3), (0, -6), (2, -3), (3.5, 0), (2, 4)], x, y, a)
            d.polygon(sc(pts), fill=rnd.choice([(220, 196, 150, 255), (200, 170, 130, 255)]), outline=OL)
            hx, hy = rot([(0.5, -1)], x, y, a)[0]
            d.ellipse(sc([(hx - 1, hy - 1), (hx + 1, hy + 1)]), fill=(30, 26, 22, 255))
    return im


def spars(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rnd.randint(2, 3)):
        x, y, a = rnd.uniform(44, 84), rnd.uniform(44, 84), rnd.uniform(0, math.pi)
        L = rnd.uniform(38, 52); w = rnd.uniform(3.2, 4.2)
        body = rot([(-L / 2, -w), (L / 2 - 3, -w), (L / 2, -w + 1), (L / 2 - 1.5, 0), (L / 2 + 1, w - 0.5), (L / 2 - 3, w), (-L / 2, w)], x, y, a)
        d.polygon(sc(body), fill=(132, 108, 80, 255), outline=OL)
        d.line(sc(rot([(-L / 2 + 2, -w * 0.3), (L / 2 - 4, -w * 0.3)], x, y, a)), fill=(170, 146, 110, 255), width=max(1, int(0.7 * S)))
        d.polygon(sc(rot([(L / 2 - 3, -w), (L / 2, -w + 1), (L / 2 - 1.5, 0), (L / 2 + 1, w - 0.5), (L / 2 - 3, w)], x, y, a)), fill=(206, 184, 150, 255), outline=OL)   # the pale snapped end
        if rnd.random() < 0.6:   # an iron band
            d.polygon(sc(rot([(-L / 4, -w - 0.4), (-L / 4 + 2.4, -w - 0.4), (-L / 4 + 2.4, w + 0.4), (-L / 4, w + 0.4)], x, y, a)), fill=(150, 80, 50, 255), outline=OL)
        else:                    # an oar blade
            d.polygon(sc(rot([(-L / 2, -w), (-L / 2 - 10, -w - 3), (-L / 2 - 13, 0), (-L / 2 - 10, w + 3), (-L / 2, w)], x, y, a)), fill=(140, 116, 86, 255), outline=OL)
    drop_shadow(im, lay, 80, 1, 1.5, 1.0)
    return im


def buoys(seed):
    rnd = random.Random(seed)
    im = new()
    x, y = rnd.uniform(52, 76), rnd.uniform(48, 70)
    r = rnd.uniform(14, 18)
    lay = new(); d = ImageDraw.Draw(lay)
    # the chain, running off into the silt
    a = rnd.uniform(0, 2 * math.pi)
    px, py = x + math.cos(a) * r, y + math.sin(a) * r
    for k in range(9):
        a += rnd.uniform(-0.4, 0.4)
        nx, ny = px + math.cos(a) * 4.2, py + math.sin(a) * 4.2
        d.ellipse(sc([(min(px, nx) - 1.2, min(py, ny) - 1.2), (max(px, nx) + 1.2, max(py, ny) + 1.2)]), outline=OL, width=int(1.8 * S))
        d.ellipse(sc([(min(px, nx) - 1.2, min(py, ny) - 1.2), (max(px, nx) + 1.2, max(py, ny) + 1.2)]), outline=(130, 70, 40, 255), width=int(1 * S))
        px, py = nx, ny
    # the buoy, rusted and dented
    pts = [(x + math.cos(t) * r * (0.86 if abs(math.sin(t * 1.0 + 0.6)) > 0.97 else 1.0), y + math.sin(t) * r) for t in [i * 2 * math.pi / 48 for i in range(48)]]
    d.polygon(sc(pts), fill=(160, 64, 40, 255), outline=OL)
    drop_shadow(im, lay, 80, 1.5, 2, 1.2)
    d = ImageDraw.Draw(im)
    for k in range(12):          # rust blooms
        a2 = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.random()) * 0.85
        bx, by = x + math.cos(a2) * rr, y + math.sin(a2) * rr
        q = rnd.uniform(1.5, 4)
        d.ellipse(sc([(bx - q, by - q), (bx + q, by + q)]), fill=rnd.choice([(120, 50, 30, 255), (190, 96, 50, 255), (100, 40, 26, 255)]))
    d.arc(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), 200, 290, fill=(230, 150, 110, 255), width=int(1.6 * S))   # the sheen
    d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(80, 70, 60, 255), outline=OL)      # the eye the chain is shackled to
    # the dent where an arm wrapped it, and its sucker rings
    for k in range(4):
        sx, sy = x - r * 0.4 + k * 3.4, y + r * 0.35 - k * 1.2
        d.ellipse(sc([(sx - 1.4, sy - 1.4), (sx + 1.4, sy + 1.4)]), outline=(70, 30, 20, 255), width=max(1, int(0.7 * S)))
    return im


for i, L in enumerate('ABC'):
    save(middens(5420 + i), 'ShellMiddens', 'ShellMiddens' + L)
    save(spars(5423 + i), 'DraggedSpars', 'DraggedSpars' + L)
    save(buoys(5426 + i), 'PulledBuoys', 'PulledBuoys' + L)
print('ok')
