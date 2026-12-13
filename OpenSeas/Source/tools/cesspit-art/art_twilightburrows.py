# Round 400 of the perfect cesspit: the twilight shelf's tilefish burrows and sunk houses (PitPlacesG.cs, TwilightLayout).
#   TilefishBurrows A/B/C   out on the middle slope: the craters the tilefish dig into the dark silt, a ring of spoil
#                           thrown up round a black hole (one with the fish's gold-crested head looking out, one a pair of
#                           holes joined under a single heap, with the shells it dug up)
#   SunkHouses A/B/C        on the upper shelf: the larvaceans' cast-off mucus houses, sunk from the water above and come
#                           to rest here, glassy bags with the filter wings still folded inside and furred with the snow
#                           they caught on the way down (one big, three small, one slumped flat)
#   128x128 each, drawn at 4x and brought down.
#   python art_twilightburrows.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




DS, DSD, DSL = (104, 96, 84), (66, 60, 52), (138, 128, 110)
INK = (14, 12, 12)


def burrow(im, cx, cy, r, rng, face=False, open_dir=0.0):
    # spoil heaped round the rim, thicker down-current
    shadow(im, cx, cy, r * 1.7, r * 1.4, 90)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(70):
        a = rng.uniform(0, 2 * math.pi)
        rr = r * rng.uniform(1.0, 1.55) * (1.0 + 0.25 * math.cos(a - open_dir))
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.85
        s = rng.uniform(2.2, 4.5)
        col = lerp(DSD, DSL, rng.uniform(0.2, 1.0))
        d.ellipse(sc([(x - s, y - s * 0.8), (x + s, y + s * 0.8)]), fill=col + (255,))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6 * S)))
    # the bowl, darker toward the hole
    for i in range(10, 0, -1):
        t = i / 10.0
        col = lerp(INK, DSD, t)
        rx, ry = r * (0.35 + 0.75 * t), r * (0.3 + 0.62 * t)
        blurred(im, lambda dd, rx=rx, ry=ry, col=col: dd.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=col + (255,)), 0.5)
    d = ImageDraw.Draw(im)
    hx, hy = cx + math.cos(open_dir + math.pi) * r * 0.15, cy + math.sin(open_dir + math.pi) * r * 0.12
    d.ellipse(sc([(hx - r * 0.38, hy - r * 0.3), (hx + r * 0.38, hy + r * 0.3)]), fill=INK + (255,))
    # a lit lip on the up-light side
    d.arc(sc([(cx - r * 1.02, cy - r * 0.9), (cx + r * 1.02, cy + r * 0.9)]), 200, 330, fill=DSL + (255,), width=S * 2)
    if face:
        # the tilefish looking out: blunt head, gold crest on the nape, a big dark eye and heavy lips
        fx, fy = hx, hy + r * 0.05
        body = (120, 150, 170); belly = (226, 200, 170)
        d.ellipse(sc([(fx - r * 0.33, fy - r * 0.22), (fx + r * 0.33, fy + r * 0.3)]), fill=body + (255,), outline=OL, width=S)
        d.ellipse(sc([(fx - r * 0.22, fy + r * 0.05), (fx + r * 0.22, fy + r * 0.3)]), fill=belly + (255,))
        d.polygon(sc([(fx - r * 0.1, fy - r * 0.2), (fx, fy - r * 0.42), (fx + r * 0.12, fy - r * 0.2)]), fill=(236, 196, 60, 255), outline=OL)
        for sx in (-1, 1):
            ex = fx + sx * r * 0.17
            d.ellipse(sc([(ex - r * 0.09, fy - r * 0.08), (ex + r * 0.09, fy + r * 0.08)]), fill=(238, 222, 150, 255), outline=OL)
            d.ellipse(sc([(ex - r * 0.05, fy - r * 0.05), (ex + r * 0.05, fy + r * 0.05)]), fill=INK + (255,))
        d.line(sc([(fx - r * 0.1, fy + r * 0.2), (fx + r * 0.1, fy + r * 0.2)]), fill=(150, 80, 70, 255), width=S * 2)


def shells(im, pts, rng):
    d = ImageDraw.Draw(im)
    for x, y in pts:
        s = rng.uniform(2.5, 4)
        col = lerp((220, 210, 190), (190, 160, 140), rng.random())
        d.pieslice(sc([(x - s, y - s), (x + s, y + s)]), 180, 360, fill=col + (255,), outline=OL)
        for k in range(3):
            a = math.pi + (k + 1) * math.pi / 4
            d.line(sc([(x, y), (x + math.cos(a) * s, y + math.sin(a) * s)]), fill=(150, 130, 110, 255), width=2)


def burrows():
    rng = random.Random(400)
    im = new(); burrow(im, 64, 66, 24, rng, open_dir=0.6); save(im, 'TilefishBurrows', 'TilefishBurrowsA')
    im = new(); burrow(im, 62, 64, 26, rng, face=True, open_dir=-0.4); save(im, 'TilefishBurrows', 'TilefishBurrowsB')
    im = new(); burrow(im, 46, 58, 18, rng, open_dir=0.2); burrow(im, 82, 72, 20, rng, open_dir=2.6)
    shells(im, [(30, 88), (98, 40), (60, 96), (104, 92)], rng); save(im, 'TilefishBurrows', 'TilefishBurrowsC')


GEL = (196, 222, 228)
SNOW = (226, 228, 220)


def house(im, cx, cy, rx, ry, rng, slump=0.0):
    shadow(im, cx, cy + ry * 0.2, rx * 1.05, ry * 0.8, 60)
    # the bag: glassy, a faint fill, a brighter rim, a highlight
    lay = new(); d = ImageDraw.Draw(lay)
    pts = []
    for k in range(40):
        a = 2 * math.pi * k / 40
        w = 1.0 + 0.08 * math.sin(3 * a + rng.uniform(0, 1)) + rng.uniform(-0.03, 0.03)
        y = math.sin(a) * ry * w
        if y > 0: y *= (1.0 - slump * 0.5)
        pts.append((cx + math.cos(a) * rx * w * (1 + slump * 0.3), cy + y))
    d.polygon(sc(pts), fill=GEL + (95,))
    d.line(sc(pts + [pts[0]]), fill=(236, 248, 250, 170), width=S * 2)
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.4 * S)))
    d = ImageDraw.Draw(im)
    # the filter inside: a pair of folded wings with fine ribs, and the food tube between them
    for sx in (-1, 1):
        wing = [(cx, cy - ry * 0.1)]
        for k in range(9):
            t = k / 8.0
            a = -math.pi / 2 + sx * (0.4 + t * 1.6)
            wing.append((cx + math.cos(a) * rx * 0.55 * sx * sx + sx * rx * 0.05, cy - ry * 0.1 + math.sin(a) * ry * 0.5 + ry * 0.35 * t))
        d.polygon(sc(wing), fill=(214, 236, 236, 120), outline=(160, 196, 204, 200))
        for k in range(1, 8):
            d.line(sc([wing[0], wing[k + 1]]), fill=(170, 206, 210, 120), width=2)
    d.line(sc([(cx, cy - ry * 0.55), (cx, cy + ry * 0.45)]), fill=(206, 170, 120, 200), width=S)
    d.ellipse(sc([(cx - rx * 0.5, cy - ry * 0.75), (cx - rx * 0.15, cy - ry * 0.5)]), fill=(255, 255, 255, 150))
    # snow caught in it and settled on top, heavier on the up side
    for k in range(int(rx * ry * 0.09)):
        a = rng.uniform(0, 2 * math.pi); rr = math.sqrt(rng.random())
        x, y = cx + math.cos(a) * rx * rr, cy + math.sin(a) * ry * rr
        if rng.random() < 0.5 and math.sin(a) > 0: continue
        s = rng.uniform(0.5, 1.4)
        d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=SNOW + (rng.randint(150, 240),))


def houses():
    rng = random.Random(4000)
    im = new(); house(im, 64, 64, 36, 30, rng); save(im, 'SunkHouses', 'SunkHousesA')
    im = new()
    for x, y, r in [(38, 44, 16), (86, 52, 18), (58, 92, 15)]:
        house(im, x, y, r, r * 0.85, rng)
    save(im, 'SunkHouses', 'SunkHousesB')
    im = new(); house(im, 62, 70, 40, 22, rng, slump=0.6); house(im, 100, 30, 11, 9, rng); save(im, 'SunkHouses', 'SunkHousesC')


burrows()
houses()
