# Round 518 of the perfect cesspit: the wishing floor (PitPlaces14.cs, the end of WishesLayout).
#   BentPins A/B/C        the old wish before coins: a scatter of pins, each bent double before it was dropped down the
#                         well, steel and brass, a few with glass heads, lying every way on the silt
#   LostRings A/B/C       a ring thrown down a well, lying in the coins: a gold band, sometimes with a stone in it, among
#                         green coppers and black silver, catching what light there is
#   VerdigrisBloom A/B/C  a patch of coins grown together under a crust of blue-green verdigris, lumpy and crystalline,
#                         the edges of coins still showing round it
#   128x128 each, drawn at 4x and brought down.
#   python art_wishes518.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




COINS = [((170, 110, 60, 255), (110, 70, 36, 255)), ((96, 150, 120, 255), (60, 100, 80, 255)), ((70, 70, 76, 255), (40, 40, 46, 255)), ((214, 180, 90, 255), (150, 120, 50, 255))]


def coin(d, x, y, r, k):
    c, e = COINS[k]
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=c, outline=OL, width=int(0.6 * S))
    d.ellipse(sc([(x - r * 0.7, y - r * 0.55), (x + r * 0.7, y + r * 0.55)]), outline=e, width=int(0.5 * S))
    d.arc(sc([(x - r * 0.8, y - r * 0.65), (x + r * 0.8, y + r * 0.65)]), 200, 280, fill=(255, 255, 230, 200), width=int(0.5 * S))


def pins(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    for k in range(random.randint(3, 5)):
        coin(d, random.uniform(24, 104), random.uniform(28, 100), random.uniform(4, 5.5), random.randrange(4))
    for k in range(random.randint(14, 20)):
        x, y = random.uniform(22, 106), random.uniform(24, 104)
        a = random.uniform(0, 2 * math.pi)
        L1, L2 = random.uniform(6, 10), random.uniform(5, 9)
        bend = random.uniform(0.6, 1.6) * random.choice((1, -1))
        p1 = (x + math.cos(a) * L1, y + math.sin(a) * L1)
        p2 = (x + math.cos(a + bend) * L2, y + math.sin(a + bend) * L2)
        col = random.choice(((190, 192, 198, 255), (190, 192, 198, 255), (200, 168, 90, 255)))
        d.line(sc([p1, (x, y), p2]), fill=OL, width=int(1.8 * S), joint='curve')
        d.line(sc([p1, (x, y), p2]), fill=col, width=int(0.9 * S), joint='curve')
        head = random.choice(((40, 40, 44, 255), (200, 40, 50, 255), (60, 90, 200, 255), (240, 240, 230, 255), col))
        d.ellipse(sc([(p1[0] - 1.6, p1[1] - 1.6), (p1[0] + 1.6, p1[1] + 1.6)]), fill=head, outline=OL, width=int(0.4 * S))
    drop_shadow(im, lay, a=80, dx=0.8, dy=1.1, blur=0.8)
    return im


def rings(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    for k in range(random.randint(9, 14)):
        coin(d, 64 + random.gauss(0, 16), 64 + random.gauss(0, 13), random.uniform(4, 6), random.randrange(4))
    for k in range(random.choice((1, 1, 2))):
        x, y = 64 + random.uniform(-14, 14), 64 + random.uniform(-10, 10)
        r = random.uniform(12, 14)
        d.ellipse(sc([(x - r, y - r * 0.62), (x + r, y + r * 0.62)]), outline=OL, width=int(3.4 * S))
        d.ellipse(sc([(x - r, y - r * 0.62), (x + r, y + r * 0.62)]), outline=(230, 186, 60, 255), width=int(2.0 * S))
        d.arc(sc([(x - r + 0.6, y - r * 0.62 + 0.4), (x + r - 0.6, y + r * 0.62 - 0.4)]), 190, 300, fill=(255, 240, 170, 255), width=int(0.9 * S))
        if random.random() < 0.6:
            sx, sy = x, y - r * 0.62
            stone = random.choice(((200, 30, 50, 255), (40, 90, 220, 255), (240, 240, 255, 255), (40, 170, 90, 255)))
            d.polygon(sc([(sx, sy - 3.4), (sx + 3, sy), (sx, sy + 2.4), (sx - 3, sy)]), fill=stone, outline=OL)
            d.point((sx * S - 2, (sy - 1.4) * S), fill=(255, 255, 255, 255))
    drop_shadow(im, lay, a=80, dx=0.9, dy=1.2, blur=0.9)
    gl = new(); gd = ImageDraw.Draw(gl)
    for k in range(3):
        x, y = 64 + random.uniform(-18, 18), 64 + random.uniform(-14, 14)
        gd.line(sc([(x - 4, y), (x + 4, y)]), fill=(255, 250, 220, 220), width=int(0.6 * S))
        gd.line(sc([(x, y - 4), (x, y + 4)]), fill=(255, 250, 220, 220), width=int(0.6 * S))
    im.alpha_composite(gl)
    return im


VG, VGD, VGL = (92, 170, 150, 255), (52, 120, 104, 255), (160, 226, 206, 255)


def verdigris(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + random.uniform(-5, 5), 64 + random.uniform(-5, 5)
    for k in range(14):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(24, 34)
        coin(d, cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8, random.uniform(4, 5.5), random.choice((0, 1, 1, 3)))
    crust = []
    for i in range(48):
        a = 2 * math.pi * i / 48
        rr = 26 + 4 * math.sin(a * 3 + seed) + random.uniform(-2.5, 2.5)
        crust.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8))
    d.polygon(sc(crust), fill=VG, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(40):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(0, 22)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
        r = random.uniform(2, 5)
        gd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=random.choice((VGD, VGL, VG, VGD)))
    m = Image.new('L', g.size, 0); ImageDraw.Draw(m).polygon(sc(crust), fill=255)
    g = g.filter(ImageFilter.GaussianBlur(1.2 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m))
    lay.alpha_composite(g)
    d = ImageDraw.Draw(lay)
    for k in range(18):                                                                                  # crystals
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(0, 20)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
        s = random.uniform(1.0, 2.0)
        d.polygon(sc([(x, y - s * 1.6), (x + s, y), (x, y + s), (x - s, y)]), fill=(200, 246, 230, 255))
    for k in range(4):                                                                                   # a coin's edge still showing through
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(6, 18)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
        d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), random.uniform(0, 180), random.uniform(200, 340), fill=(170, 110, 60, 255), width=int(1.0 * S))
    drop_shadow(im, lay, a=85, dx=1.0, dy=1.4, blur=1.0)
    return im


for n, sd in zip('ABC', (5181, 5182, 5183)):
    for fo in ('BentPins', 'LostRings', 'VerdigrisBloom'): os.makedirs(os.path.join(ROOT, fo), exist_ok=True)
    save(pins(sd), 'BentPins', 'BentPins' + n)
    save(rings(sd + 10), 'LostRings', 'LostRings' + n)
    save(verdigris(sd + 20), 'VerdigrisBloom', 'VerdigrisBloom' + n)
print('ok')
