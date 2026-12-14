# Round 418 of the perfect cesspit: the unbottom's slab tops (PitPlacesH.cs, the end of UnbottomLayout).
#   StressCracks A/B/C   on the great slabs: the black stone crazed in a web of hairline cracks, each filled white, a
#                        branching main crack and the fine crazing off it, like old glaze
#   SiftedGrit A/B/C     on the great slabs: a little round cone of grey grit and pebbles sifted down out of the dark from
#                        the floor above, a few grains still landing on it, a pale ring of dust round the foot
#   128x128 each, drawn at 4x and brought down.
#   python art_unbottomslabs.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



def crack_path(rnd, x, y, a, L, step=4.0, wob=0.35):
    pts = [(x, y)]
    n = int(L / step)
    for _ in range(n):
        a += rnd.uniform(-wob, wob)
        x += math.cos(a) * step; y += math.sin(a) * step
        pts.append((x, y))
    return pts, a


def cracks(seed):
    rnd = random.Random(seed)
    im = new()
    paths = []
    a0 = rnd.uniform(0, math.pi)
    sx, sy = 64 - math.cos(a0) * 40, 64 - math.sin(a0) * 40
    main, _ = crack_path(rnd, sx, sy, a0, 84, 4, 0.3)
    paths.append((main, 1.6))
    for _ in range(rnd.randint(6, 8)):                                  # branches off the main crack
        k = rnd.randrange(2, len(main) - 2)
        x, y = main[k]
        b = math.atan2(main[k + 1][1] - main[k][1], main[k + 1][0] - main[k][0]) + rnd.choice((-1, 1)) * rnd.uniform(0.6, 1.3)
        br, _ = crack_path(rnd, x, y, b, rnd.uniform(16, 32), 3.5, 0.4)
        paths.append((br, 1.0))
        for _ in range(rnd.randint(1, 3)):                              # and the fine crazing off them
            j = rnd.randrange(1, len(br))
            x2, y2 = br[j]
            tw, _ = crack_path(rnd, x2, y2, b + rnd.choice((-1, 1)) * rnd.uniform(0.7, 1.4), rnd.uniform(6, 14), 2.5, 0.5)
            paths.append((tw, 0.6))
    # a soft darkening along the cracks, then the white fill, then a thin dark edge either side
    blurred(im, lambda d: [d.line(sc(pp), fill=(10, 10, 12, 90), width=int(w * 3.2 * S), joint='curve') for pp, w in paths], 1.6)
    d = ImageDraw.Draw(im)
    for pp, w in paths:
        pp = [(min(122, max(6, x)), min(122, max(6, y))) for x, y in pp]
        d.line(sc(pp), fill=(20, 20, 24, 255), width=max(1, int((w + 0.9) * S)), joint='curve')
    for pp, w in paths:
        pp = [(min(122, max(6, x)), min(122, max(6, y))) for x, y in pp]
        d.line(sc(pp), fill=lerp((170, 176, 172), (214, 216, 206), rnd.random()) + (255,), width=max(1, int(w * S)), joint='curve')
    return im


def grit(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8)
    R = rnd.uniform(24, 28)
    # the pale ring of dust round the foot
    blurred(im, lambda d: d.ellipse(sc([(cx - R - 9, cy - R - 8), (cx + R + 9, cy + R + 8)]), fill=(150, 148, 140, 70)), 3)
    shadow(im, cx, cy, R, R * 0.9, 100)
    d = ImageDraw.Draw(im)
    # the cone, lit from the top left: rings of grit getting paler to the top
    for k in range(10, 0, -1):
        r = R * k / 10
        col = lerp((150, 146, 138), (84, 82, 78), k / 10)
        d.ellipse(sc([(cx - r - (10 - k) * 0.2, cy - r * 0.92 - (10 - k) * 0.25), (cx + r - (10 - k) * 0.2, cy + r * 0.92 - (10 - k) * 0.25)]), fill=col + (255,))
    # the grains and pebbles on it and spilled round it
    for _ in range(480):
        a = rnd.uniform(0, 2 * math.pi); r = R * math.sqrt(rnd.random()) * 1.05
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.92
        c = lerp((60, 58, 56), (190, 186, 176), rnd.random())
        d.point([(x * S + dx, y * S + dy) for dx in range(2) for dy in range(2)], fill=c + (255,))
    for _ in range(rnd.randint(6, 10)):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(R * 0.4, R * 1.5)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.92
        pr = rnd.uniform(1.6, 3.2)
        c = lerp((90, 88, 84), (170, 164, 150), rnd.random())
        d.ellipse(sc([(x - pr, y - pr * 0.8), (x + pr, y + pr * 0.8)]), fill=c + (255,), outline=(30, 30, 30, 255))
        d.arc(sc([(x - pr * 0.7, y - pr * 0.6), (x + pr * 0.3, y + pr * 0.2)]), 180, 270, fill=(220, 216, 204, 255), width=max(1, int(0.6 * S)))   # the worn smooth side
    # a few grains still landing: little streaks over the top
    for _ in range(4):
        x, y = cx + rnd.uniform(-4, 4), cy + rnd.uniform(-5, 3)
        d.line(sc([(x, y - 5), (x, y - 1)]), fill=(200, 196, 186, 160), width=max(1, int(0.6 * S)))
    return im


for i, L in enumerate('ABC'):
    save(cracks(4180 + i), 'StressCracks', 'StressCracks' + L)
    save(grit(4183 + i), 'SiftedGrit', 'SiftedGrit' + L)
print('ok')
