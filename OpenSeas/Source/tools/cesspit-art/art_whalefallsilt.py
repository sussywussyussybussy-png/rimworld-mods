# Round 453 of the perfect cesspit: the whale fall's open silt (PitPlacesG.cs, the end of WhaleFallLayout).
#   SharkTeeth A/B/C    round the skeleton: teeth the sleeper sharks shed in the whale as they fed, pale serrated
#                       triangles in the silt, some fresh and white, some gone black with years, a scrap of shark skin
#   HagfishSlime A/B/C  on the trails the feeders wore in: the slime the hagfish leave, a clear bluish jelly in threads
#                       and sheets across the shingle, with a knot of it where one tied itself to scrape it off
#   MarineSnow A/B/C    out on the far silt: the drift of what falls from above, flakes and fluff and tiny shells,
#                       banked soft and grey-white in the hollows
#   128x128 each, drawn at 4x and brought down.
#   python art_whalefallsilt.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def tooth(d, rng, cx, cy, s, a, col):
    # a shark's tooth: a broad root, a serrated blade, the tip leaning
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    lean = rng.uniform(-0.25, 0.25) * s
    pts = [P(-s * 0.9, s * 0.45)]
    n = 7
    for i in range(n + 1):                                                    # up one edge, serrated
        t = i / n
        u = -s * 0.9 + (lean + s * 0.9) * t; v = s * 0.45 - s * 1.45 * t
        pts.append(P(u + (0.35 if i % 2 else -0.2), v))
    for i in range(n + 1):
        t = i / n
        u = lean + (s * 0.9 - lean) * t; v = -s * 1.0 + s * 1.45 * t
        pts.append(P(u + (0.35 if i % 2 else -0.2), v))
    pts.append(P(s * 0.9, s * 0.45))
    root = [P(-s * 0.95, s * 0.35), P(s * 0.95, s * 0.35), P(s * 0.8, s * 0.75), P(-s * 0.8, s * 0.75)]
    rootcol = tuple(max(0, c - 50) for c in col[:3]) + (255,)
    d.polygon(sc(root), fill=rootcol, outline=OL)
    d.polygon(sc(pts), fill=col, outline=OL)
    d.line(sc([P(-s * 0.3, s * 0.2), P(lean * 0.8, -s * 0.75)]), fill=(255, 255, 255, 110), width=max(1, int(0.7 * S)))


def teeth(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    if rng.random() < 0.6:                                                    # a scrap of sleeper shark skin, grey-brown, rough
        x, y = 64 + rng.uniform(-16, 16), 64 + rng.uniform(-16, 16)
        pts = [(x + math.cos(t) * rng.uniform(8, 13), y + math.sin(t) * rng.uniform(5, 9)) for t in [i * 6.283 / 9 for i in range(9)]]
        d.polygon(sc(pts), fill=(92, 86, 78, 255), outline=OL)
        for k in range(30):
            u, v = x + rng.uniform(-8, 8), y + rng.uniform(-5, 5)
            d.point((u * S, v * S), fill=(130, 124, 112, 255))
    cols = [(236, 230, 214, 255), (220, 210, 186, 255), (70, 66, 62, 255), (50, 48, 46, 255), (200, 186, 156, 255)]
    n = rng.randint(4, 6)
    for k in range(n):
        x, y = 64 + rng.uniform(-28, 28), 64 + rng.uniform(-28, 28)
        tooth(d, rng, x, y, rng.uniform(6.0, 9.5), rng.uniform(0, 6.28), rng.choice(cols))
    drop_shadow(im, lay)
    return im


def slime(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    a0 = rng.uniform(0, 6.28)
    lay = new(); d = ImageDraw.Draw(lay)
    # sheets: soft clear blobs, a sheen of light along their edges
    for k in range(rng.randint(3, 5)):
        t = rng.uniform(-1, 1)
        x, y = cx + math.cos(a0) * t * 34 + rng.uniform(-8, 8), cy + math.sin(a0) * t * 34 + rng.uniform(-8, 8)
        pts = [(x + math.cos(u) * rng.uniform(8, 16), y + math.sin(u) * rng.uniform(5, 11)) for u in [i * 6.283 / 10 for i in range(10)]]
        d.polygon(sc(spline(pts + [pts[0]], 4)), fill=(184, 214, 226, 95), outline=(140, 176, 196, 180))
        d.arc(sc([(x - 8, y - 5), (x + 6, y + 4)]), 200, 300, fill=(240, 250, 255, 200), width=max(1, int(1.0 * S)))
    # threads drawn out between them
    for k in range(rng.randint(5, 8)):
        t0, t1 = rng.uniform(-1, 1), rng.uniform(-1, 1)
        p0 = (cx + math.cos(a0) * t0 * 38 + rng.uniform(-10, 10), cy + math.sin(a0) * t0 * 38 + rng.uniform(-10, 10))
        p1 = (cx + math.cos(a0) * t1 * 38 + rng.uniform(-10, 10), cy + math.sin(a0) * t1 * 38 + rng.uniform(-10, 10))
        m = ((p0[0] + p1[0]) / 2 + rng.uniform(-6, 6), (p0[1] + p1[1]) / 2 + rng.uniform(-6, 6))
        d.line(sc(spline([p0, m, p1], 8)), fill=(190, 216, 228, 170), width=max(1, int(1.1 * S)), joint='curve')
    if seed % 3 == 0:                                                         # a knot of it, where one tied itself to scrape it off
        x, y = cx + rng.uniform(-6, 6), cy + rng.uniform(-6, 6)
        for k in range(3):
            d.ellipse(sc([(x - 6 + k * 2, y - 4 + k), (x + 4 + k * 2, y + 5 - k)]), outline=(150, 186, 206, 230), width=max(1, int(1.6 * S)))
    im.alpha_composite(lay)
    return im


def snow(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-5, 5), 64 + rng.uniform(-5, 5)
    def bank(dd):
        for k in range(9):
            x, y = cx + rng.uniform(-24, 24), cy + rng.uniform(-18, 18); r = rng.uniform(8, 16)
            dd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(196, 200, 196, 110))
    blurred(im, bank, 4)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(40, 60)):                                      # the flakes and fluff
        x, y = cx + rng.gauss(0, 14), cy + rng.gauss(0, 11)
        r = rng.uniform(0.6, 1.8)
        col = rng.choice([(232, 234, 228, 220), (210, 214, 206, 200), (180, 176, 160, 200)])
        if rng.random() < 0.7:
            d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col)
        else:
            a = rng.uniform(0, 6.28)
            d.line(sc([(x - math.cos(a) * r * 1.8, y - math.sin(a) * r * 1.8), (x + math.cos(a) * r * 1.8, y + math.sin(a) * r * 1.8)]), fill=col, width=max(1, int(0.7 * S)))
    for k in range(rng.randint(4, 7)):                                        # tiny shells: a coil, a cone
        x, y = cx + rng.gauss(0, 13), cy + rng.gauss(0, 10)
        if rng.random() < 0.5:
            d.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=(236, 226, 206, 255), outline=(120, 110, 96, 255))
            d.arc(sc([(x - 1, y - 1), (x + 1, y + 1)]), 0, 270, fill=(120, 110, 96, 255), width=max(1, int(0.5 * S)))
        else:
            a = rng.uniform(0, 6.28)
            d.polygon(sc([(x + math.cos(a) * 2.6, y + math.sin(a) * 2.6), (x + math.cos(a + 2.6) * 1.2, y + math.sin(a + 2.6) * 1.2), (x + math.cos(a - 2.6) * 1.2, y + math.sin(a - 2.6) * 1.2)]), fill=(226, 220, 200, 255), outline=(120, 110, 96, 255))
    im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4531, 4532, 4533)):
    save(teeth(sd), 'SharkTeeth', 'SharkTeeth' + n)
    save(slime(sd + 10), 'HagfishSlime', 'HagfishSlime' + n)
    save(snow(sd + 20), 'MarineSnow', 'MarineSnow' + n)
print('ok')
