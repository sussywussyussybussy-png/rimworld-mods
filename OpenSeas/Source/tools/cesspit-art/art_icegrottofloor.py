# Round 462 of the perfect cesspit: the ice grotto's floor (PitPlacesG.cs, the end of IceLayout).
#   BrinicleWebs A/B/C   on the salt flats: where a brinicle touched down, a lump of white brine-ice with its frozen
#                        fingers run out over the floor in a web, and a starfish or an urchin caught in one
#   FallenIcicles A/B/C  on the shingle: icicles come down off the roof and broken, lying every way, blue in the
#                        thick of them, with the shards and the ice-dust round
#   FrozenFish A/B/C     out on the old blue ice: a fish frozen in a clear lens of it, seen through, mouth open, a cod
#                        or a red rockfish or three sprats together
#   128x128 each, drawn at 4x and brought down.
#   python art_icegrottofloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (40, 56, 72, 255)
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


def drop(lay, im, a=70):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def wob(cx, cy, rx, ry, rng, n=28, w=0.12, rot=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1 + rng.uniform(-w, w)
        x, y = math.cos(a) * rx * k, math.sin(a) * ry * k
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


ICE, ICED, ICEL, WHITE = (204, 228, 244, 255), (130, 170, 206, 255), (236, 246, 252, 255), (250, 252, 255, 255)


def branch(d, rng, x, y, a, L, w, depth):
    if depth == 0 or L < 3: return
    x2, y2 = x + math.cos(a) * L, y + math.sin(a) * L
    d.line(sc([(x, y), (x2, y2)]), fill=ICED, width=max(1, int((w + 1.2) * S)))
    d.line(sc([(x, y), (x2, y2)]), fill=ICEL, width=max(1, int(w * S)))
    d.ellipse(sc([(x2 - w * 0.5, y2 - w * 0.5), (x2 + w * 0.5, y2 + w * 0.5)]), fill=ICEL)
    branch(d, rng, x2, y2, a + rng.uniform(-0.35, 0.35), L * rng.uniform(0.7, 0.85), w * 0.8, depth - 1)
    if rng.random() < 0.65: branch(d, rng, x2, y2, a + rng.choice((-1, 1)) * rng.uniform(0.5, 1.0), L * rng.uniform(0.5, 0.7), w * 0.7, depth - 1)


def starfish(d, x, y, r, col, dark, rot):
    pts = []
    for k in range(10):
        a = rot + k * math.pi / 5
        rr = r if k % 2 == 0 else r * 0.42
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=col, outline=dark)
    for k in range(5):
        a = rot + k * 2 * math.pi / 5
        for j in range(1, 4):
            px, py = x + math.cos(a) * r * j / 4.5, y + math.sin(a) * r * j / 4.5
            d.ellipse(sc([(px - 0.7, py - 0.7), (px + 0.7, py + 0.7)]), fill=dark)


def brinicle(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    n = rng.randint(6, 9)
    tips = []
    for k in range(n):
        a = k * 6.283 / n + rng.uniform(-0.3, 0.3)
        branch(d, rng, cx, cy, a, rng.uniform(12, 18), 3.2, 4)
        tips.append(a)
    # the lump where it touched down
    d.polygon(sc(wob(cx, cy, 12, 10, rng, 30, 0.18)), fill=ICE, outline=ICED)
    d.polygon(sc(wob(cx - 2, cy - 2, 7, 5, rng, 24, 0.2)), fill=WHITE)
    for k in range(5):
        x, y = cx + rng.uniform(-8, 8), cy + rng.uniform(-6, 6)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=ICEL)
    # what it caught
    a = rng.choice(tips); r = rng.uniform(26, 34)
    x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
    if seed % 3 == 1:
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), fill=(110, 60, 120, 255), outline=(60, 30, 70, 255))       # an urchin
        for k in range(16):
            b = k * 6.283 / 16
            d.line(sc([(x + math.cos(b) * 7, y + math.sin(b) * 7), (x + math.cos(b) * 13, y + math.sin(b) * 13)]), fill=(80, 40, 90, 255), width=max(1, int(0.9 * S)))
    else:
        starfish(d, x, y, 12, (226, 120, 60, 255) if seed % 3 == 0 else (170, 80, 150, 255), (120, 56, 30, 255) if seed % 3 == 0 else (90, 40, 80, 255), rng.uniform(0, 6.28))
    # the ice glazed over it
    gl = new(); ImageDraw.Draw(gl).polygon(sc(wob(x, y, 12, 12, rng, 20, 0.15)), fill=(220, 236, 250, 80))
    lay.alpha_composite(gl)
    d = ImageDraw.Draw(lay)
    d.line(sc([(x - 8, y - 6), (x - 2, y - 9)]), fill=WHITE, width=max(1, int(1.2 * S)))
    drop(lay, im, 60)
    return im


def icicle(d, rng, x, y, a, L, w):
    ca, sa = math.cos(a), math.sin(a)
    px, py = -sa, ca
    base = [(x + px * w, y + py * w), (x - px * w, y - py * w)]
    tip = (x + ca * L, y + sa * L)
    # the broken base: jagged
    jag = [(x - px * w * 0.4 - ca * 2, y - py * w * 0.4 - sa * 2), (x + px * w * 0.2 - ca * 1, y + py * w * 0.2 - sa * 1)]
    pts = [base[0], tip, base[1]] + jag
    d.polygon(sc(pts), fill=ICE, outline=ICED)
    d.line(sc([(x + px * w * 0.4 + ca * 2, y + py * w * 0.4 + sa * 2), (x + ca * L * 0.8 + px * w * 0.1, y + sa * L * 0.8 + py * w * 0.1)]), fill=WHITE, width=max(1, int(1.2 * S)))
    for k in range(2, int(L / 6)):                                          # the rings it grew in
        t = k * 6.0 / L
        ww = w * (1 - t)
        cx, cy = x + ca * L * t, y + sa * L * t
        d.line(sc([(cx + px * ww, cy + py * ww), (cx - px * ww, cy - py * ww)]), fill=(170, 200, 228, 255), width=max(1, int(0.6 * S)))


def fallen(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(14, 22)):                                    # the ice dust and shards first
        x, y = 64 + rng.gauss(0, 18), 64 + rng.gauss(0, 14)
        r = rng.uniform(0.8, 2.4)
        d.polygon(sc(wob(x, y, r, r * 0.8, rng, 6, 0.3)), fill=ICEL, outline=ICED)
    for k in range(rng.randint(5, 7)):
        t = k * 6.283 / 6 + rng.uniform(-0.4, 0.4); rr = rng.uniform(12, 22)
        x, y = 64 + math.cos(t) * rr, 64 + math.sin(t) * rr * 0.8
        icicle(d, rng, x, y, t + rng.choice((-1, 1)) * math.pi / 2 + rng.uniform(-0.5, 0.5), rng.uniform(22, 36), rng.uniform(4.5, 7))
    drop(lay, im, 70)
    return im


def fish(d, x, y, L, a, body, belly, fin):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    d.polygon(sc([P(-L * 0.45, 0), P(-L * 0.62, -L * 0.16), P(-L * 0.56, 0), P(-L * 0.62, L * 0.16)]), fill=fin)      # tail
    d.polygon(sc([P(-L * 0.05, -L * 0.13), P(L * 0.1, -L * 0.24), P(L * 0.2, -L * 0.13)]), fill=fin)                  # dorsal
    pts = [P(L * 0.5 * math.cos(t), L * 0.15 * math.sin(t) * (1.0 if math.sin(t) < 0 else 0.9)) for t in [i * 6.283 / 30 for i in range(30)]]
    d.polygon(sc(pts), fill=body)
    d.polygon(sc([P(L * 0.45 * math.cos(t), L * 0.1 * abs(math.sin(t))) for t in [i * 3.1416 / 14 for i in range(15)]]), fill=belly)
    ex, ey = P(L * 0.36, -L * 0.04)
    d.ellipse(sc([(ex - L * 0.035, ey - L * 0.035), (ex + L * 0.035, ey + L * 0.035)]), fill=(250, 250, 240, 255))
    d.ellipse(sc([(ex - L * 0.018, ey - L * 0.018), (ex + L * 0.018, ey + L * 0.018)]), fill=(20, 20, 30, 255))
    mx, my = P(L * 0.5, L * 0.02)
    d.ellipse(sc([(mx - L * 0.03, my - L * 0.03), (mx + L * 0.03, my + L * 0.03)]), fill=(60, 40, 40, 255))      # the open mouth


def frozen(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64, 64
    lens = wob(cx, cy, rng.uniform(34, 40), rng.uniform(24, 30), rng, 34, 0.08, rng.uniform(-0.4, 0.4))
    d.polygon(sc(lens), fill=(186, 216, 238, 255), outline=ICED)
    inner = new(); di = ImageDraw.Draw(inner)
    kind = seed % 3
    if kind == 0:                                                           # a cod
        fish(di, cx, cy, 52, rng.uniform(-0.3, 0.3), (150, 140, 110, 255), (220, 214, 196, 255), (120, 110, 86, 255))
    elif kind == 1:                                                         # a red rockfish
        fish(di, cx, cy, 44, rng.uniform(2.8, 3.4), (200, 70, 50, 255), (236, 170, 140, 255), (160, 50, 40, 255))
    else:                                                                   # three sprats
        for k in range(3):
            fish(di, cx - 14 + k * 12, cy - 10 + k * 9, 24, rng.uniform(-0.5, 0.5) + 0.3, (150, 170, 180, 255), (230, 236, 240, 255), (110, 130, 150, 255))
    # seen through the ice: paled into it, and blurred a little
    inner = inner.filter(ImageFilter.GaussianBlur(0.6 * S))
    r, g, b, a = inner.split()
    tint = Image.new('RGBA', inner.size, (186, 216, 238, 255))
    seen = Image.blend(Image.merge('RGBA', (r, g, b, a)), tint, 0.35)
    seen.putalpha(a)
    lay.alpha_composite(seen)
    d = ImageDraw.Draw(lay)
    for k in range(rng.randint(3, 5)):                                      # the cracks and the shine
        x0, y0 = cx + rng.uniform(-26, 26), cy + rng.uniform(-16, 16)
        b = rng.uniform(0, 6.28)
        pts = [(x0, y0)]
        for j in range(3):
            b += rng.uniform(-0.6, 0.6)
            pts.append((pts[-1][0] + math.cos(b) * 7, pts[-1][1] + math.sin(b) * 7))
        d.line(sc(pts), fill=(240, 248, 255, 230), width=max(1, int(0.8 * S)))
    d.line(sc([(cx - 26, cy - 14), (cx - 10, cy - 20)]), fill=WHITE, width=int(1.8 * S))
    d.line(sc([(cx + 14, cy + 18), (cx + 24, cy + 12)]), fill=WHITE, width=int(1.4 * S))
    for k in range(6):                                                      # bubbles in it
        x, y = cx + rng.uniform(-28, 28), cy + rng.uniform(-18, 18)
        rr = rng.uniform(0.8, 1.8)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), outline=WHITE, width=max(1, int(0.6 * S)))
    drop(lay, im, 50)
    return im


for i, L in enumerate('ABC'):
    save(brinicle(4620 + i), 'BrinicleWebs', 'BrinicleWebs' + L)
    save(fallen(46200 + i), 'FallenIcicles', 'FallenIcicles' + L)
    save(frozen(462000 + i), 'FrozenFish', 'FrozenFish' + L)
