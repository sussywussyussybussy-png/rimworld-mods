# Round 458 of the perfect cesspit: the salt cathedral's floor (PitPlacesF.cs, the end of SaltLayout).
#   SaltVotives A/B/C   at the feet of the pillars worn into people: what pilgrims leave, little figures carved out
#                       of the salt, candle ends in their pools of wax, prayers folded small, a coin
#   WindowLight A/B/C   on the window in the floor: the light coming up through the salt-glass, rose and gold,
#                       with the dark of the leading laid across it
#   SaltHoppers A/B/C   on the cathedral's floor elsewhere: hopper crystals grown where the brine stood, stepped
#                       hollow cubes of white and rose salt in a crust
#   128x128 each, drawn at 4x and brought down.
#   python art_saltfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)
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



INK = (30, 24, 24, 255)


def drop(lay, im, a=80):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def figure(d, x, y, h, col):
    # a little figure carved out of salt: a head, a body like a bell, arms folded in
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    d.polygon(sc([(x - h * 0.28, y + h * 0.5), (x - h * 0.18, y - h * 0.05), (x + h * 0.18, y - h * 0.05), (x + h * 0.28, y + h * 0.5)]), fill=col, outline=OL)
    d.ellipse(sc([(x - h * 0.16, y - h * 0.38), (x + h * 0.16, y - h * 0.04)]), fill=col, outline=OL)
    d.line(sc([(x - h * 0.14, y + h * 0.12), (x + h * 0.1, y + h * 0.18)]), fill=dark, width=max(1, int(0.5 * S)))
    d.line(sc([(x + h * 0.05, y + h * 0.5), (x + h * 0.15, y + h * 0.05)]), fill=dark, width=max(1, int(0.4 * S)))


def candle(d, x, y, r, h):
    d.ellipse(sc([(x - r * 2.2, y - r * 1.1 + h), (x + r * 2.2, y + r * 1.1 + h)]), fill=(236, 226, 196, 230))     # its pool of wax
    d.rectangle(sc([(x - r, y), (x + r, y + h)]), fill=(240, 232, 208, 255), outline=OL)
    d.ellipse(sc([(x - r, y - r * 0.45), (x + r, y + r * 0.45)]), fill=(250, 244, 226, 255), outline=OL)
    d.line(sc([(x, y), (x + 0.4, y - 2)]), fill=(20, 16, 14, 255), width=max(1, int(0.6 * S)))
    d.line(sc([(x - r + 0.6, y + 1), (x - r + 0.6, y + h - 1)]), fill=(255, 255, 255, 200), width=max(1, int(0.5 * S)))


def prayer(d, rng, x, y, s):
    a = rng.uniform(0, 6.28); ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    d.polygon(sc([P(-s, -s * 0.7), P(s, -s * 0.7), P(s, s * 0.7), P(-s, s * 0.7)]), fill=(232, 222, 198, 255), outline=OL)
    d.line(sc([P(0, -s * 0.7), P(0, s * 0.7)]), fill=(190, 178, 150, 255), width=max(1, int(0.5 * S)))
    for k in range(2):
        d.line(sc([P(-s * 0.8, -s * 0.2 + k * s * 0.35), P(-s * 0.15, -s * 0.2 + k * s * 0.35)]), fill=(70, 50, 60, 255), width=max(1, int(0.4 * S)))


def votives(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    items = []
    for k in range(rng.randint(2, 3)): items.append(('c', 64 + rng.uniform(-26, 26), 60 + rng.uniform(-22, 22)))
    for k in range(rng.randint(1, 2)): items.append(('f', 64 + rng.uniform(-24, 24), 60 + rng.uniform(-20, 20)))
    for k in range(rng.randint(3, 5)): items.append(('p', 64 + rng.uniform(-32, 32), 64 + rng.uniform(-28, 28)))
    if seed % 3 == 0: items.append(('m', 64 + rng.uniform(-20, 20), 70 + rng.uniform(-14, 14)))
    items.sort(key=lambda t: (t[0] != 'p', t[2]))
    for kind, x, y in items:
        if kind == 'c': candle(d, x, y, rng.uniform(2.4, 3.4), rng.uniform(5, 11))
        elif kind == 'f': figure(d, x, y, rng.uniform(14, 20), rng.choice([(244, 240, 236, 255), (236, 204, 204, 255)]))
        elif kind == 'p': prayer(d, rng, x, y, rng.uniform(3.5, 5))
        else:
            d.ellipse(sc([(x - 3.5, y - 3.5), (x + 3.5, y + 3.5)]), fill=(150, 120, 70, 255), outline=OL)
            d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), outline=(200, 170, 110, 255), width=max(1, int(0.5 * S)))
    drop(lay, im)
    return im


def window_light(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-8, 8), 64 + rng.uniform(-8, 8)
    cols = [(255, 170, 170), (255, 210, 140), (240, 150, 190)]
    def pools(dd):
        for k in range(4):
            x, y = cx + rng.uniform(-16, 16), cy + rng.uniform(-16, 16); r = rng.uniform(18, 30)
            c = rng.choice(cols)
            dd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=c + (115,))
        dd.ellipse(sc([(cx - 12, cy - 12), (cx + 12, cy + 12)]), fill=(255, 240, 220, 150))
    blurred_on(im, pools, 8, (255, 200, 170))
    # the leading's shadow across it: a few dark bars, and an arc
    lead = new(); d = ImageDraw.Draw(lead)
    a = rng.uniform(0, 3.14)
    for k in (-1, 0, 1):
        ox, oy = cx + math.cos(a + 1.57) * k * 18, cy + math.sin(a + 1.57) * k * 18
        d.line(sc([(ox - math.cos(a) * 44, oy - math.sin(a) * 44), (ox + math.cos(a) * 44, oy + math.sin(a) * 44)]), fill=(90, 50, 70, 34), width=int(2.4 * S))
    R = rng.uniform(22, 30)
    d.arc(sc([(cx - R, cy - R), (cx + R, cy + R)]), 0, 360, fill=(90, 50, 70, 30), width=int(2.2 * S))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).ellipse(sc([(cx - 46, cy - 46), (cx + 46, cy + 46)]), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(10 * S))
    lead.putalpha(ImageChops.multiply(lead.split()[3], m))
    im.alpha_composite(lead.filter(ImageFilter.GaussianBlur(1.2 * S)))
    # motes of salt hanging in the light
    d = ImageDraw.Draw(im)
    for k in range(10):
        x, y = cx + rng.uniform(-24, 24), cy + rng.uniform(-24, 24)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(255, 250, 240, 200))
    return im


def hopper(d, x, y, s, col):
    # a hopper crystal: a cube seen from above at an angle, its faces stepped in toward a hollow middle
    light = tuple(min(255, c + 18) for c in col[:3]) + (255,)
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    top = [(x, y - s), (x + s, y - s * 0.5), (x, y), (x - s, y - s * 0.5)]
    left = [(x - s, y - s * 0.5), (x, y), (x, y + s), (x - s, y + s * 0.5)]
    right = [(x + s, y - s * 0.5), (x, y), (x, y + s), (x + s, y + s * 0.5)]
    d.polygon(sc(left), fill=dark, outline=OL)
    d.polygon(sc(right), fill=col, outline=OL)
    d.polygon(sc(top), fill=light, outline=OL)
    for k in (0.66, 0.36):                                                    # the steps down into the hollow
        t = [(x, y - s * 0.5 - s * 0.5 * k), (x + s * k, y - s * 0.5), (x, y - s * 0.5 + s * 0.5 * k), (x - s * k, y - s * 0.5)]
        d.polygon(sc(t), outline=dark, fill=None)
    d.polygon(sc([(x, y - s * 0.62), (x + s * 0.22, y - s * 0.5), (x, y - s * 0.38), (x - s * 0.22, y - s * 0.5)]), fill=dark)


def hoppers(seed):
    rng = random.Random(seed)
    im = new()
    def crust(dd):
        for k in range(6):
            x, y = 64 + rng.uniform(-18, 18), 66 + rng.uniform(-16, 16); r = rng.uniform(12, 22)
            dd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(246, 240, 236, 110))
    blurred_on(im, crust, 3, (246, 240, 236))
    lay = new(); d = ImageDraw.Draw(lay)
    cols = [(244, 240, 236, 255), (236, 206, 204, 255), (250, 248, 246, 255), (226, 186, 186, 255)]
    pts = [(64 + rng.uniform(-26, 26), 64 + rng.uniform(-22, 22), rng.uniform(4, 12)) for k in range(rng.randint(6, 10))]
    pts.sort(key=lambda t: t[1])
    for x, y, s in pts: hopper(d, x, y, s, rng.choice(cols))
    drop(lay, im)
    return im


for i, L in enumerate('ABC'):
    save(votives(4580 + i), 'SaltVotives', 'SaltVotives' + L)
    save(window_light(45800 + i), 'WindowLight', 'WindowLight' + L)
    save(hoppers(458000 + i), 'SaltHoppers', 'SaltHoppers' + L)
