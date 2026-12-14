# Round 515 of the perfect cesspit: the bone choir (PitPlacesF.cs, the end of BoneLayout).
#   FallenPipes A/B/C   two or three organ pipes fallen out of the bone organ and lying in the sand behind it: grey tin
#                       tubes with a flue mouth cut near the foot, a cone foot, sand drifted against them
#   HymnSheets A/B/C    sheets of a hymnal come loose and settled in the choir's aisles, yellowed, overlapping, ruled in
#                       staves with the notes still on them, a corner curling
#   Vertebrae A/B/C     one great vertebra of the long dead half sunk in the bone sand, ivory: the body, the two wings
#                       out to the sides, the spine up the back, the hole the cord went through
#   128x128 each, drawn at 4x and brought down.
#   python art_bone515.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




TIN, TIND, TINL = (176, 174, 166, 255), (112, 110, 104, 255), (222, 220, 210, 255)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def pipe(d, cx, cy, L, r, a):
    # a tin pipe lying along angle a, mouth toward the foot
    body = rot([(cx - L / 2, cy - r), (cx + L / 2 - 10, cy - r), (cx + L / 2 - 10, cy + r), (cx - L / 2, cy + r)], cx, cy, a)
    d.polygon(sc(body), fill=TIN, outline=OL)
    hi = rot([(cx - L / 2 + 2, cy - r * 0.55), (cx + L / 2 - 12, cy - r * 0.55), (cx + L / 2 - 12, cy - r * 0.2), (cx - L / 2 + 2, cy - r * 0.2)], cx, cy, a)
    d.polygon(sc(hi), fill=TINL)
    lo = rot([(cx - L / 2 + 2, cy + r * 0.45), (cx + L / 2 - 12, cy + r * 0.45), (cx + L / 2 - 12, cy + r * 0.9), (cx - L / 2 + 2, cy + r * 0.9)], cx, cy, a)
    d.polygon(sc(lo), fill=TIND)
    foot = rot([(cx + L / 2 - 10, cy - r), (cx + L / 2 + 4, cy - 1.2), (cx + L / 2 + 4, cy + 1.2), (cx + L / 2 - 10, cy + r)], cx, cy, a)
    d.polygon(sc(foot), fill=TIND, outline=OL)
    mouth = rot([(cx + L / 2 - 22, cy - r * 0.9), (cx + L / 2 - 16, cy - r * 0.15), (cx + L / 2 - 10, cy - r * 0.9)], cx, cy, a)
    d.polygon(sc(mouth), fill=(40, 38, 36, 255), outline=OL)
    end = rot([(cx - L / 2, cy)], cx, cy, a)[0]
    e2 = rot([(cx - L / 2 + 1.2, cy - r), (cx - L / 2 + 1.2, cy + r)], cx, cy, a)
    d.line(sc(e2), fill=(60, 58, 56, 255), width=int(1.6 * S))                                          # the open top, dark


def pipes(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    n = random.choice((2, 3, 3))
    base = random.uniform(-0.5, 0.5)
    for k in range(n):
        L = random.uniform(70, 100) - k * 10
        r = random.uniform(5.5, 7.5) - k * 0.8
        pipe(d, 64 + random.uniform(-6, 6), 40 + k * 22 + random.uniform(-3, 3), L, r, base + random.uniform(-0.25, 0.25))
    drop_shadow(im, lay, a=95, dx=1.5, dy=2.0, blur=1.4)
    sand = new(); sd = ImageDraw.Draw(sand)
    for k in range(5):
        x, y = random.uniform(24, 104), random.uniform(30, 100)
        sd.ellipse(sc([(x - 10, y - 4), (x + 10, y + 4)]), fill=(214, 204, 178, 200))
    im.alpha_composite(Image.composite(sand.filter(ImageFilter.GaussianBlur(2.5 * S)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), im.split()[3]))
    return im


PAPER, PAPERD = (226, 214, 178, 255), (186, 170, 128, 255)


def sheet(d, cx, cy, a, curl):
    w, h = 30, 38
    pts = rot([(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2 - (8 if curl else 0)), (cx + w / 2 - (8 if curl else 0), cy + h / 2), (cx - w / 2, cy + h / 2)], cx, cy, a)
    d.polygon(sc(pts), fill=PAPER, outline=OL)
    if curl:
        c = rot([(cx + w / 2, cy + h / 2 - 8), (cx + w / 2 - 8, cy + h / 2), (cx + w / 2 - 9, cy + h / 2 - 9)], cx, cy, a)
        d.polygon(sc(c), fill=PAPERD, outline=OL)
    for st in range(2):                                                                                   # two staves of five lines
        y0 = cy - h / 2 + 7 + st * 15
        for ln in range(5):
            y = y0 + ln * 1.8
            l = rot([(cx - w / 2 + 3, y), (cx + w / 2 - 3, y)], cx, cy, a)
            d.line(sc(l), fill=(120, 104, 80, 255), width=int(0.35 * S))
        for k in range(5):
            nx, ny = cx - w / 2 + 6 + k * 5, y0 + random.choice((0, 1.8, 3.6, 5.4, 7.2))
            p0 = rot([(nx, ny)], cx, cy, a)[0]
            d.ellipse(sc([(p0[0] - 1.2, p0[1] - 0.9), (p0[0] + 1.2, p0[1] + 0.9)]), fill=(50, 40, 34, 255))
            s0 = rot([(nx + 1.1, ny), (nx + 1.1, ny - 5)], cx, cy, a)
            d.line(sc(s0), fill=(50, 40, 34, 255), width=int(0.35 * S))


def hymns(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    n = random.choice((3, 4, 4, 5))
    for k in range(n):
        sheet(d, 64 + random.uniform(-22, 22), 64 + random.uniform(-22, 22), random.uniform(-0.9, 0.9), random.random() < 0.4)
    drop_shadow(im, lay, a=70, dx=1.0, dy=1.4, blur=1.0)
    stain = new(); sd = ImageDraw.Draw(stain)
    for k in range(6):
        x, y = random.uniform(30, 98), random.uniform(30, 98)
        sd.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(150, 128, 90, 70))
    im.alpha_composite(Image.composite(stain.filter(ImageFilter.GaussianBlur(3 * S)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), im.split()[3]))
    return im


BONE, BONED, BONEL = (230, 222, 196, 255), (168, 156, 126, 255), (248, 244, 228, 255)


def vertebra(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    span = random.uniform(40, 50)
    for s in (-1, 1):                                                                                     # the wings
        wing = spline([(cx + s * 10, cy - 6), (cx + s * span * 0.6, cy - 10), (cx + s * span, cy - 4 + random.uniform(-3, 3)), (cx + s * span * 0.95, cy + 4), (cx + s * span * 0.6, cy + 2), (cx + s * 10, cy + 6)], 6)
        d.polygon(sc(wing), fill=BONE, outline=OL)
        d.line(sc([(cx + s * 12, cy - 2), (cx + s * span * 0.85, cy - 3)]), fill=BONEL, width=int(1.4 * S))
    spine = spline([(cx - 6, cy - 8), (cx - 3, cy - 30), (cx, cy - 38), (cx + 3, cy - 30), (cx + 6, cy - 8)], 6)
    d.polygon(sc(spine), fill=BONE, outline=OL)
    d.line(sc([(cx - 1, cy - 12), (cx - 0.5, cy - 32)]), fill=BONEL, width=int(1.2 * S))
    d.ellipse(sc([(cx - 18, cy - 4), (cx + 18, cy + 30)]), fill=BONE, outline=OL, width=int(1.0 * S))   # the body
    d.ellipse(sc([(cx - 14, cy + 1), (cx + 14, cy + 26)]), fill=BONED)
    d.ellipse(sc([(cx - 12, cy + 3), (cx + 12, cy + 24)]), fill=BONE)
    for k in range(14):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(2, 9)
        x, y = cx + rr * math.cos(a), cy + 13 + rr * 1.0 * math.sin(a)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=BONED)                             # porous
    d.ellipse(sc([(cx - 6, cy - 10), (cx + 6, cy - 1)]), fill=(46, 40, 34, 255), outline=OL)           # the hole for the cord
    drop_shadow(im, lay, a=90, dx=1.4, dy=1.8, blur=1.3)
    sand = new(); sd = ImageDraw.Draw(sand)
    sd.polygon(sc(spline([(10, 92), (40, 84), (64, 90), (90, 82), (118, 90), (118, 128), (10, 128)], 6)), fill=(206, 196, 170, 235))
    sand = sand.filter(ImageFilter.GaussianBlur(3 * S))
    im.alpha_composite(Image.composite(sand, Image.new('RGBA', (W, W), (0, 0, 0, 0)), im.split()[3]))
    return im.rotate(random.choice((-1, 1)) * random.uniform(15, 50), resample=Image.BICUBIC)


for n, sd in zip('ABC', (5151, 5152, 5153)):
    os.makedirs(os.path.join(ROOT, 'FallenPipes'), exist_ok=True)
    os.makedirs(os.path.join(ROOT, 'HymnSheets'), exist_ok=True)
    os.makedirs(os.path.join(ROOT, 'Vertebrae'), exist_ok=True)
    save(pipes(sd), 'FallenPipes', 'FallenPipes' + n)
    save(hymns(sd + 10), 'HymnSheets', 'HymnSheets' + n)
    save(vertebra(sd + 20), 'Vertebrae', 'Vertebrae' + n)
print('ok')
