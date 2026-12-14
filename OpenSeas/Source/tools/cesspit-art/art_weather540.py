# Round 540 (14 Dec): the weather station's fallen slates, storm wrack and sea thrift (PitPlacesC.cs, WeatherLayout).
#   python art_weather540.py <OpenSeas Textures>/Cesspit/Features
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


def slates(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    n = rnd.randint(3, 6)
    spots = []
    for t in range(60):
        if len(spots) >= n: break
        x, y = rnd.uniform(28, 100), rnd.uniform(28, 100)
        if all((x - a) ** 2 + (y - b) ** 2 > 380 for a, b in spots): spots.append((x, y))
    for x, y in spots:
        a = rnd.uniform(0, math.pi)
        w, h = rnd.uniform(15, 20), rnd.uniform(10, 13)
        base = rnd.choice([(92, 104, 118, 255), (84, 94, 108, 255), (104, 112, 124, 255)])
        if rnd.random() < 0.35:                                        # split: a corner gone
            pts = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h * 0.1), (w * 0.1, h / 2), (-w / 2, h / 2)]
        else:
            pts = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]
        d.polygon(sc(rot(pts, x, y, a)), fill=base, outline=OL)
        d.line(sc(rot([(-w / 2 + 1.5, -h / 2 + 1.5), (w / 2 - 1.5, -h / 2 + 1.5)], x, y, a)), fill=lerp(base, (200, 210, 220, 255), 0.5), width=max(1, int(0.8 * S)))
        for k in range(2):                                             # the nail holes at the top
            hx, hy = rot([(-w * 0.2 + k * w * 0.4, -h * 0.28)], x, y, a)[0]
            d.ellipse(sc([(hx - 0.9, hy - 0.9), (hx + 0.9, hy + 0.9)]), fill=(40, 44, 50, 255))
        for k in range(rnd.randint(1, 3)):                             # lichen
            lx, ly = rot([(rnd.uniform(-w / 3, w / 3), rnd.uniform(-h / 3, h / 3))], x, y, a)[0]
            r = rnd.uniform(1.2, 2.4)
            d.ellipse(sc([(lx - r, ly - r), (lx + r, ly + r)]), fill=rnd.choice([(200, 190, 110, 230), (170, 180, 150, 230)]))
    drop_shadow(im, lay, 80, 1, 1.5, 1.0)
    return im


def wrack(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    a0 = rnd.uniform(-0.4, 0.4)
    for k in range(rnd.randint(4, 6)):                                 # long strands of oarweed, all lying one way
        y0 = 40 + k * 10 + rnd.uniform(-4, 4)
        pts = [(16 + t * 96 / 8, y0 + math.sin(t * 0.9 + rnd.uniform(0, 3)) * 5 + (t * 96 / 8) * math.tan(a0)) for t in range(9)]
        pts = spline(pts, 6)
        col = rnd.choice([(56, 50, 30, 255), (70, 62, 34, 255), (44, 40, 26, 255)])
        d.polygon(sc(ribbon(pts, rnd.uniform(3.5, 5.5), rnd.uniform(1.5, 3))), fill=col, outline=OL)
        d.line(sc(pts), fill=lerp(col, (140, 120, 70, 255), 0.4), width=max(1, int(0.6 * S)))
    for k in range(rnd.randint(8, 14)):                                # bladderwrack: forked fronds with the air bladders
        x, y = rnd.uniform(24, 104), rnd.uniform(36, 96)
        a = rnd.uniform(0, 6.3)
        col = (88, 82, 40, 255)
        for s in (-0.4, 0.4):
            ex, ey = x + math.cos(a + s) * 8, y + math.sin(a + s) * 8
            d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(x, y), (ex, ey)]), fill=col, width=int(1.4 * S))
            d.ellipse(sc([(ex - 1.8, ey - 1.8), (ex + 1.8, ey + 1.8)]), fill=(120, 110, 52, 255), outline=OL)
    if rnd.random() < 0.8:                                             # a bleached stick of driftwood
        x, y, a = rnd.uniform(40, 88), rnd.uniform(50, 80), rnd.uniform(0, math.pi)
        stick = rot([(-24, -2.2), (24, -1.6), (25, 1.6), (-23, 2.4)], x, y, a)
        d.polygon(sc(stick), fill=(206, 196, 176, 255), outline=OL)
        d.line(sc(rot([(-18, 0), (20, 0.3)], x, y, a)), fill=(170, 160, 140, 255), width=max(1, int(0.6 * S)))
    drop_shadow(im, lay, 70, 1, 1.5, 1.0)
    return im


def thrift(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    n = rnd.choice([1, 2, 2, 3])
    spots = {1: [(64, 66, 26)], 2: [(50, 56, 20), (82, 80, 16)], 3: [(44, 50, 16), (86, 56, 15), (62, 88, 14)]}[n]
    for x, y, r in spots:
        shadow(im, x, y + 3, r + 2, r * 0.8, 60)
    for x, y, r in spots:
        # the cushion: a tight green dome of little leaves
        d.ellipse(sc([(x - r, y - r * 0.82), (x + r, y + r * 0.82)]), fill=(70, 110, 58, 255), outline=OL)
        for k in range(int(r * 6)):
            a = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.random()) * 0.92
            lx, ly = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8
            d.ellipse(sc([(lx - 1.1, ly - 1.1), (lx + 1.1, ly + 1.1)]), fill=rnd.choice([(92, 138, 70, 255), (60, 98, 50, 255), (104, 146, 80, 255)]))
        # the flowers on their stalks: round pink heads standing up out of it
        for k in range(int(r * 0.9)):
            a = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.random()) * 0.8
            fx, fy = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8 - 3
            d.line(sc([(fx, fy + 3), (fx, fy)]), fill=(80, 100, 60, 255), width=max(1, int(0.6 * S)))
            fr = rnd.uniform(2.6, 3.6)
            pink = rnd.choice([(232, 140, 180, 255), (240, 166, 196, 255), (220, 120, 170, 255)])
            d.ellipse(sc([(fx - fr, fy - fr), (fx + fr, fy + fr)]), fill=pink, outline=(110, 50, 80, 255))
            d.ellipse(sc([(fx - fr * 0.5, fy - fr * 0.7), (fx, fy - fr * 0.2)]), fill=(255, 214, 230, 255))
    drop_shadow(im, lay, 60, 0.8, 1.2, 0.8)
    return im


for i, L in enumerate('ABC'):
    save(slates(5400 + i), 'FallenSlates', 'FallenSlates' + L)
    save(wrack(5403 + i), 'StormWrack', 'StormWrack' + L)
    save(thrift(5406 + i), 'SeaThrift', 'SeaThrift' + L)
print('ok')
