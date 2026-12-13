# Round 397 of the perfect cesspit: the ship graveyard's spilled cargo and sunk buoys (PitPlacesE.cs, GraveyardLayout).
#   SpilledCargo A/B/C   close under the wrecks: burst crates and staved-in barrels spilled over the silt, sodden goods
#                        gone grey, a bolt of cloth unrolled, split sacks
#   SunkBuoys A/B/C      far out in the open silt: iron buoys that marked the wrecks, fallen on their sides half sunk,
#                        their red and white bands gone to flakes and rust, the stub of chain trailing with weed up it
#                        (a can buoy, a round mooring buoy, a cage-topped nun buoy)
#   128x128 each, drawn at 4x and brought down.
#   python art_graveyardcargo.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




WOOD, WOODD, WOODL = (122, 92, 60, 255), (78, 58, 38, 255), (156, 124, 86, 255)
HOOP = (92, 70, 58, 255)
SOG, SOGD = (132, 128, 112, 255), (96, 92, 80, 255)
SILT = (186, 170, 136)
RED, WHITE, RUST, RUSTD = (150, 52, 40, 255), (206, 196, 176, 255), (138, 78, 40, 255), (88, 50, 30, 255)
WEED, WEEDD = (70, 104, 60, 255), (44, 70, 40, 255)


def silt_skirt(im, cx, cy, rx, ry):
    lay = Image.new('RGBA', (W, W), SILT + (0,)); ImageDraw.Draw(lay).ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=SILT + (110,))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(5 * S)))


def crate(d, cx, cy, s, ang, burst, rnd):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + u * ca - v * sa, cy + u * sa + v * ca)
    box = [P(-s, -s), P(s, -s), P(s, s), P(-s, s)]
    d.polygon(sc(box), fill=WOOD, outline=OL)
    for k in (-0.5, 0, 0.5):                         # the planks
        d.line(sc([P(-s, k * s * 1.4), P(s, k * s * 1.4)]), fill=WOODD, width=int(1 * S))
    d.line(sc([P(-s, -s), P(s, s)]), fill=WOODL, width=int(2 * S))     # the brace
    if burst:                                         # one corner burst open, the sodden goods out of it
        hole = [P(s * 0.2, s * 0.2), P(s, s * 0.1), P(s, s), P(s * 0.1, s)]
        d.polygon(sc(hole), fill=(46, 38, 30, 255), outline=OL)
        for _ in range(7):
            u, v = rnd.uniform(s * 0.9, s * 2.2), rnd.uniform(s * 0.4, s * 2.0)
            x, y = P(u, v); r = rnd.uniform(2, 4)
            d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice([SOG, SOGD, (150, 140, 106, 255)]), outline=OL)
        for _ in range(3):                            # splintered planks
            u, v = rnd.uniform(s * 0.8, s * 1.8), rnd.uniform(-s * 0.6, s * 1.6); a = rnd.uniform(0, math.pi)
            x, y = P(u, v)
            d.line(sc([(x - math.cos(a) * 6, y - math.sin(a) * 6), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=OL, width=int(3.4 * S))
            d.line(sc([(x - math.cos(a) * 6, y - math.sin(a) * 6), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=WOODL, width=int(1.8 * S))


def barrel_side(d, cx, cy, l, r, ang, staved):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + u * ca - v * sa, cy + u * sa + v * ca)
    body = [P(-l, -r * 0.85)] + [P(u, -r * (0.85 + 0.15 * math.cos(u / l * math.pi / 2))) for u in [-l + k * l / 6 for k in range(13)]] + [P(l, r * 0.85)] + [P(u, r * (0.85 + 0.15 * math.cos(u / l * math.pi / 2))) for u in [l - k * l / 6 for k in range(13)]]
    d.polygon(sc(body), fill=WOOD, outline=OL)
    for v in (-0.45, 0, 0.45): d.line(sc([P(-l, v * r), P(l, v * r)]), fill=WOODD, width=int(1 * S))
    for u in (-0.65, 0.65): d.line(sc([P(u * l, -r * 0.98), P(u * l, r * 0.98)]), fill=HOOP, width=int(2.4 * S))
    end = [P(l + math.cos(t) * r * 0.25, math.sin(t) * r * 0.85) for t in [k * math.pi / 8 for k in range(17)]]
    d.polygon(sc(end), fill=WOODL, outline=OL)
    if staved:                                         # staved in on top, a dark gap, two staves sprung loose
        d.polygon(sc([P(-l * 0.2, -r * 0.9), P(l * 0.35, -r * 0.95), P(l * 0.3, -r * 0.2), P(-l * 0.15, -r * 0.25)]), fill=(46, 38, 30, 255), outline=OL)
        for k in (0, 1):
            a, b = P(-l * 0.1 + k * 6, -r * 1.0), P(l * 0.2 + k * 8, -r * 1.9 - k * 3)
            d.line(sc([a, b]), fill=OL, width=int(3.4 * S)); d.line(sc([a, b]), fill=WOODL, width=int(1.8 * S))


def barrel_up(d, cx, cy, r, sprung):
    d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), fill=WOOD, outline=OL)
    d.ellipse(sc([(cx - r * 0.82, cy - r * 0.64), (cx + r * 0.82, cy + r * 0.64)]), fill=WOODL, outline=OL)      # the head, boards across it
    for k in (-0.4, 0, 0.4):
        w = r * 0.82 * math.sqrt(max(0, 1 - (k / 0.64) ** 2 * 0.64))
        d.line(sc([(cx - w, cy + k * r), (cx + w, cy + k * r)]), fill=WOODD, width=int(1 * S))
    d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), outline=HOOP, width=int(2.4 * S))
    d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), outline=OL, width=int(0.8 * S))
    if sprung:                                         # the hoop sprung off and lying beside it
        d.ellipse(sc([(cx + r * 0.4, cy + r * 0.5), (cx + r * 2.1, cy + r * 1.3)]), outline=OL, width=int(3 * S))
        d.ellipse(sc([(cx + r * 0.4, cy + r * 0.5), (cx + r * 2.1, cy + r * 1.3)]), outline=HOOP, width=int(1.6 * S))


def cloth(d, pts, w, col):
    path = spline(pts, 8)
    rib = ribbon(path, w, w * 1.3)
    d.polygon(sc(rib), fill=col, outline=OL)
    dark = tuple(int(c * 0.72) for c in col[:3]) + (255,)
    for i in range(4, len(path) - 2, 6):               # the folds across it where it lay down in the silt
        x0, y0 = path[i - 1]; x1, y1 = path[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        ww = (w + (w * 0.3) * i / len(path)) / 2 * 0.85
        x, y = path[i]
        d.line(sc([(x - nx * ww, y - ny * ww), (x + nx * ww * 0.6 + 2, y + ny * ww * 0.6)]), fill=dark, width=int(1.2 * S))


def cargo(n):
    rnd = random.Random(3970 + n)
    im = new()
    silt_skirt(im, 64, 70, 50, 36)
    shadow(im, 64, 68, 40, 26, 60)
    d = ImageDraw.Draw(im)
    if n == 0:
        crate(d, 52, 56, 17, 0.3, True, rnd)
        barrel_side(d, 80, 92, 18, 11, -0.4, True)
        crate(d, 28, 92, 9, -0.5, False, rnd)
    elif n == 1:
        cloth(d, [(24, 40), (44, 48), (66, 46), (88, 54), (108, 50)], 16, (150, 122, 132, 255))     # a bolt of dyed cloth unrolled, gone dull
        d.ellipse(sc([(14, 28), (32, 52)]), fill=(150, 122, 132, 255), outline=OL)
        d.ellipse(sc([(18, 34), (28, 46)]), fill=(108, 86, 96, 255), outline=OL)
        barrel_up(d, 46, 86, 14, True)
        barrel_side(d, 86, 90, 16, 10, 0.25, False)
    else:
        crate(d, 76, 50, 15, -0.2, True, rnd)
        for x, y, a in ((34, 70, 0.3), (48, 96, -0.6)):                                           # split sacks, grain spilled out of them grey
            d.ellipse(sc([(x - 14, y - 9), (x + 14, y + 9)]), fill=(168, 150, 112, 255), outline=OL)
            d.line(sc([(x - 8, y - 2), (x + 8, y + 2)]), fill=(120, 104, 76, 255), width=int(1 * S))
            for _ in range(18):
                gx, gy = x + rnd.uniform(10, 26), y + rnd.uniform(-4, 10)
                d.ellipse(sc([(gx - 1, gy - 0.8), (gx + 1, gy + 0.8)]), fill=SOG)
        barrel_up(d, 92, 94, 11, False)
    save(im, 'SpilledCargo', 'SpilledCargo' + 'ABC'[n])


def chain_trail(d, pts, rnd):
    path = spline(pts, 10)
    for i in range(0, len(path) - 1, 3):
        x, y = path[i]; a = math.atan2(path[i + 1][1] - y, path[i + 1][0] - x)
        horiz = (i // 3) % 2 == 0
        w, h = (4.2, 2.6) if horiz else (2.4, 1.4)
        pts4 = [(x + math.cos(a) * w * sx - math.sin(a) * h * sy, y + math.sin(a) * w * sx + math.cos(a) * h * sy) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        d.polygon(sc(pts4), fill=RUST if horiz else RUSTD, outline=OL)
    for i in range(4, len(path) - 2, 9):               # the weed grown up the chain
        x, y = path[i]
        for k in range(2):
            a = rnd.uniform(-2.6, -0.5); L = rnd.uniform(8, 14)
            frond = spline([(x, y), (x + math.cos(a) * L * 0.5 + rnd.uniform(-3, 3), y + math.sin(a) * L * 0.5), (x + math.cos(a) * L, y + math.sin(a) * L)], 6)
            d.polygon(sc(ribbon(frond, 3.2, 0.6)), fill=rnd.choice([WEED, WEEDD]), outline=OL)


def flakes(im, mask_poly, rnd, n):
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(n):
        x, y = rnd.uniform(10, 118), rnd.uniform(10, 118); r = rnd.uniform(1.5, 4)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([RUST, RUSTD, (166, 102, 56, 255)]))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(mask_poly), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)


def buoy(n):
    rnd = random.Random(3980 + n)
    im = new()
    if n != 1: shadow(im, 64, 74, 42, 22, 100)                 # the round one is sunk to its middle: no shadow under it
    d = ImageDraw.Draw(im)
    if n == 0:
        # a can buoy: a banded cylinder lying along the silt, its lifting eye at one end
        chain_trail(d, [(30, 70), (18, 88), (24, 106), (12, 118)], rnd)
        body = [(28, 52), (96, 46), (104, 56), (104, 82), (96, 92), (28, 86)]
        d.polygon(sc(body), fill=RED, outline=OL)
        for x0 in (44, 72):
            d.polygon(sc([(x0, 50), (x0 + 14, 49), (x0 + 14, 89), (x0, 87)]), fill=WHITE)
        flakes(im, body, rnd, 60)
        d = ImageDraw.Draw(im)
        d.polygon(sc(body), outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(18, 50), (38, 88)]), fill=(122, 60, 40, 255), outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(22, 60), (34, 78)]), outline=OL, width=int(2.4 * S))
        d.ellipse(sc([(22, 60), (34, 78)]), outline=RUST, width=int(1.2 * S))
    elif n == 1:
        # a round mooring buoy, half sunk, the band round its middle
        chain_trail(d, [(84, 82), (96, 92), (108, 90), (118, 104)], rnd)
        body = [(64 + math.cos(t) * 34, 66 + math.sin(t) * 30) for t in [k * math.pi / 24 for k in range(48)]]
        d.polygon(sc(body), fill=RED, outline=OL)
        d.polygon(sc([(30, 60), (98, 56), (98, 74), (30, 76)]), fill=WHITE)
        flakes(im, body, rnd, 70)
        d = ImageDraw.Draw(im)
        lip = [(14, 90)] + [(24 + k * 5, 78 + math.sin(k * 1.3) * 2.5 + rnd.uniform(-1, 1)) for k in range(17)] + [(114, 90), (104, 108), (24, 108)]
        lay = Image.new('RGBA', (W, W), SILT + (0,)); ImageDraw.Draw(lay).polygon(sc(lip), fill=SILT + (255,))
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2.5 * S)))     # blurred over silt-coloured clear, so no dark rim                       # the silt it has sunk into
        d = ImageDraw.Draw(im)
        d.line(sc(lip[1:-3]), fill=(150, 134, 104, 255), width=int(1.2 * S))
        d.ellipse(sc([(44, 40), (58, 50)]), fill=(255, 230, 210, 90))
        d.ellipse(sc([(58, 26), (70, 38)]), outline=OL, width=int(3 * S)); d.ellipse(sc([(58, 26), (70, 38)]), outline=RUST, width=int(1.6 * S))
    else:
        # a nun buoy with a cage on top, fallen over: the cone, the cage, the lamp in it dark
        chain_trail(d, [(102, 78), (112, 94), (104, 108), (116, 120)], rnd)
        body = [(40, 56), (100, 44), (106, 64), (100, 86), (40, 76)]
        d.polygon(sc(body), fill=RED, outline=OL)
        d.polygon(sc([(66, 52), (80, 49), (80, 82), (66, 80)]), fill=WHITE)
        flakes(im, body, rnd, 50)
        d = ImageDraw.Draw(im)
        d.polygon(sc(body), outline=OL, width=int(1.4 * S))
        for y in (52, 60, 68, 76):                     # the cage
            d.line(sc([(40, y + 2), (14, y - 2)]), fill=OL, width=int(2.4 * S)); d.line(sc([(40, y + 2), (14, y - 2)]), fill=RUSTD, width=int(1.2 * S))
        for x in (14, 26):
            d.line(sc([(x, 48), (x, 80)]), fill=OL, width=int(2.4 * S)); d.line(sc([(x, 48), (x, 80)]), fill=RUSTD, width=int(1.2 * S))
        d.ellipse(sc([(22, 58), (34, 70)]), fill=(70, 80, 76, 255), outline=OL)                    # the lamp, dark
        d.ellipse(sc([(24, 60), (28, 64)]), fill=(150, 170, 160, 255))
    save(im, 'SunkBuoys', 'SunkBuoys' + 'ABC'[n])


for n in range(3):
    cargo(n); buoy(n)
print('ok')
