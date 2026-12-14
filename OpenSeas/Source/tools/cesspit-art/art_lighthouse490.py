# Round 490 of the perfect cesspit: the lighthouse island (PitPlacesA.cs, the end of LighthouseLayout).
#   WhitewashSplashes A/B/C  round the tower's foot: white drips and splashes on the ground, now and then a brush with
#                            stiff bristles or a pail on its side with a white tide line
#   LimpetMiddens A/B/C      out on the island: a low heap of white and grey limpet cones, ribbed, a few periwinkles
#                            and a crab's claw among them, sometimes a knife on top
#   RazorShells A/B/C        on the sea floor: long narrow razor shells, brown and olive with a sheen, lying all one way,
#                            a few standing up out of the sand
#   128x128 each, drawn at 4x and brought down.
#   python art_lighthouse490.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def rotp(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]




def darker(c, k): return tuple(max(0, v - k) for v in c[:3]) + (255,)


def splashes(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    WH = (246, 246, 240, 255)
    for k in range(rng.randint(5, 8)):                                                          # splashes, each a blob with flicks
        x, y = rng.uniform(26, 102), rng.uniform(26, 102)
        r = rng.uniform(3, 8)
        d.polygon(sc(wob(x, y, r, r * rng.uniform(0.7, 1.0), rng, 20, 0.25, rng.uniform(0, 3))), fill=WH)
        for j in range(rng.randint(3, 7)):
            a = rng.uniform(0, 6.283); dd = r + rng.uniform(2, 9); rr = rng.uniform(0.6, 1.6)
            d.ellipse(sc([(x + math.cos(a) * dd - rr, y + math.sin(a) * dd - rr), (x + math.cos(a) * dd + rr, y + math.sin(a) * dd + rr)]), fill=WH)
    for k in range(rng.randint(10, 20)):                                                        # little drops
        x, y = rng.uniform(16, 112), rng.uniform(16, 112); rr = rng.uniform(0.6, 1.4)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=WH)
    drop(lay, im, 30)
    kind = rng.random()
    lay = new(); d = ImageDraw.Draw(lay)
    if kind < 0.45:                                                                             # a brush, stiff
        cx, cy, a = rng.uniform(44, 84), rng.uniform(44, 84), rng.uniform(0, 6.283)
        handle = rotp([(cx - 22, cy - 1.6), (cx, cy - 1.6), (cx, cy + 1.6), (cx - 22, cy + 1.6)], cx, cy, a)
        d.polygon(sc(handle), fill=(150, 112, 70, 255), outline=OL)
        stock = rotp([(cx, cy - 6), (cx + 6, cy - 6), (cx + 6, cy + 6), (cx, cy + 6)], cx, cy, a)
        d.polygon(sc(stock), fill=(120, 86, 52, 255), outline=OL)
        brist = rotp([(cx + 6, cy - 5.5), (cx + 14, cy - 6.5), (cx + 14, cy + 6.5), (cx + 6, cy + 5.5)], cx, cy, a)
        d.polygon(sc(brist), fill=(236, 232, 220, 255), outline=OL)
    elif kind < 0.8:                                                                            # a pail on its side
        cx, cy, a = rng.uniform(44, 84), rng.uniform(44, 84), rng.uniform(0, 6.283)
        body = rotp([(cx - 10, cy - 8), (cx + 8, cy - 10), (cx + 8, cy + 10), (cx - 10, cy + 8)], cx, cy, a)
        d.polygon(sc(body), fill=(150, 156, 162, 255), outline=OL)
        ex, ey = rotp([(cx + 8, cy)], cx, cy, a)[0]
        d.ellipse(sc([(ex - 4, ey - 10), (ex + 4, ey + 10)]), fill=(60, 64, 68, 255), outline=OL)
        d.ellipse(sc([(ex - 2.4, ey - 7), (ex + 2.4, ey + 7)]), fill=(240, 240, 234, 255))
        hx, hy = rotp([(cx - 2, cy)], cx, cy, a)[0]
        d.arc(sc([(hx - 12, hy - 12), (hx + 12, hy + 12)]), 200, 340, fill=OL, width=int(1.0 * S))
    drop(lay, im, 60)
    return im


def middens(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(wob(cx, cy + 4, 34, 22, rng, 30, 0.12, rng.uniform(0, 3))), fill=(184, 178, 164, 60))   # the spread of broken shell
    shells = []
    for k in range(rng.randint(40, 55)):
        a = rng.uniform(0, 6.283); r = 28 * math.sqrt(rng.random())
        shells.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.65, rng.uniform(3.2, 5.2)))
    shells.sort(key=lambda s: s[1])
    for x, y, r in shells:
        if rng.random() < 0.12:                                                                 # a periwinkle
            d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), fill=(70, 62, 60, 255), outline=OL)
            d.arc(sc([(x - r * 0.4, y - r * 0.4), (x + r * 0.4, y + r * 0.4)]), 0, 270, fill=(130, 120, 110, 255), width=max(1, int(0.6 * S)))
            continue
        col = rng.choice([(232, 228, 216), (206, 200, 186), (180, 174, 160), (220, 212, 190)])
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,), outline=OL)
        for j in range(5):                                                                     # the ribs
            aa = j * 1.2566 + rng.uniform(-0.2, 0.2)
            d.line(sc([(x, y), (x + math.cos(aa) * r * 0.9, y + math.sin(aa) * r * 0.9)]), fill=darker(col, 40), width=max(1, int(0.5 * S)))
        d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 200, 330, fill=(250, 248, 240, 150))           # the light on the cone's near side
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(90, 84, 76, 255))
    if rng.random() < 0.6:                                                                      # a crab's claw
        x, y = cx + rng.uniform(-14, 14), cy + rng.uniform(-8, 8)
        d.polygon(sc([(x - 6, y - 2), (x + 4, y - 4), (x + 8, y - 1), (x + 3, y), (x + 8, y + 2), (x + 2, y + 3), (x - 6, y + 2)]), fill=(214, 96, 60, 255), outline=OL)
    if rng.random() < 0.5:                                                                      # the knife
        a = rng.uniform(0, 6.283)
        k = rotp([(cx - 14, cy - 1.4), (cx, cy - 1.4), (cx, cy + 1.4), (cx - 14, cy + 1.4)], cx, cy, a)
        d.polygon(sc(k), fill=(110, 80, 50, 255), outline=OL)
        b = rotp([(cx, cy - 1.8), (cx + 14, cy - 0.6), (cx + 14, cy + 0.6), (cx, cy + 1.8)], cx, cy, a)
        d.polygon(sc(b), fill=(200, 204, 208, 255), outline=OL)
    drop(lay, im, 60)
    return im


def razors(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    base = rng.uniform(-0.5, 0.5)
    for k in range(rng.randint(9, 14)):
        x, y = rng.uniform(26, 102), rng.uniform(26, 102)
        a = base + rng.uniform(-0.18, 0.18)
        L, w = rng.uniform(20, 28), rng.uniform(3.8, 4.8)
        col = rng.choice([(150, 120, 76), (118, 116, 70), (170, 140, 96), (96, 90, 58)])
        if rng.random() < 0.2:                                                                  # standing up out of the sand
            d.ellipse(sc([(x - w * 1.2, y - w * 0.8), (x + w * 1.2, y + w * 0.8)]), fill=darker(col, 30), outline=OL)
            d.ellipse(sc([(x - w * 0.6, y - w * 0.4), (x + w * 0.6, y + w * 0.4)]), fill=(40, 34, 28, 255))
            continue
        pts = rotp([(x - L / 2, y - w / 2), (x + L / 2, y - w / 2), (x + L / 2 + 1, y), (x + L / 2, y + w / 2), (x - L / 2, y + w / 2), (x - L / 2 - 1, y)], x, y, a)
        d.polygon(sc(pts), fill=col + (255,), outline=OL)
        for j in range(1, 4):                                                                  # growth lines and a sheen
            t = j / 4.0
            p0 = rotp([(x - L / 2 + L * t, y - w / 2), (x - L / 2 + L * t - 1, y + w / 2)], x, y, a)
            d.line(sc(p0), fill=darker(col, 30), width=max(1, int(0.5 * S)))
        sh = rotp([(x - L / 2 + 2, y - w * 0.2), (x + L / 2 - 2, y - w * 0.2)], x, y, a)
        d.line(sc(sh), fill=(220, 214, 190, 160), width=max(1, int(0.7 * S)))
    drop(lay, im, 50)
    return im


for n, sd in zip('ABC', (4901, 4902, 4903)):
    save(splashes(sd), 'WhitewashSplashes', 'WhitewashSplashes' + n)
    save(middens(sd + 10), 'LimpetMiddens', 'LimpetMiddens' + n)
    save(razors(sd + 20), 'RazorShells', 'RazorShells' + n)
print('ok')
