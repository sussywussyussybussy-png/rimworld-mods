# Round 541 (14 Dec): the open eye's lid barnacles, tear film and iris specks (PitPlacesH.cs, EyeLayout).
#   python art_eye541.py <OpenSeas Textures>/Cesspit/Features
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




import colorsys


def barnacles(seed):
    rnd = random.Random(seed)
    im = new()
    spots = []
    n = rnd.randint(5, 9)
    for t in range(200):
        if len(spots) >= n: break
        x, y, r = rnd.uniform(34, 94), rnd.uniform(34, 94), rnd.uniform(5, 9)
        if all((x - a) ** 2 + (y - b) ** 2 > (r + c + 1) ** 2 for a, b, c in spots): spots.append((x, y, r))
    for x, y, r in spots: shadow(im, x + 1, y + 2, r + 1.5, r, 70)
    d = ImageDraw.Draw(im)
    for x, y, r in spots:
        # the cone: six wall plates round a top opening, shut by its little doors
        pts = []
        for k in range(12):
            a = 2 * math.pi * k / 12
            rr = r * (1.0 if k % 2 == 0 else 0.86)
            pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
        d.polygon(sc(pts), fill=(196, 196, 186, 255), outline=OL)
        for k in range(0, 12, 2):
            a = 2 * math.pi * k / 12
            d.line(sc([(x + math.cos(a) * r, y + math.sin(a) * r), (x + math.cos(a) * r * 0.45, y + math.sin(a) * r * 0.45)]), fill=(140, 140, 130, 255), width=max(1, int(0.6 * S)))
        d.ellipse(sc([(x - r * 0.75, y - r * 0.85), (x + r * 0.1, y - r * 0.1)]), fill=(232, 232, 224, 160))
        o = r * 0.42
        d.polygon(sc([(x - o, y), (x, y - o * 0.7), (x + o, y), (x, y + o * 0.7)]), fill=(110, 104, 96, 255), outline=OL)
        d.line(sc([(x - o, y), (x + o, y)]), fill=OL, width=max(1, int(0.6 * S)))
        d.line(sc([(x, y - o * 0.7), (x, y + o * 0.7)]), fill=(70, 66, 60, 255), width=max(1, int(0.5 * S)))
    return im


def film(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    for k in range(rnd.randint(2, 3)):
        cx, cy = rnd.uniform(48, 80), rnd.uniform(48, 80)
        rx, ry = rnd.uniform(16, 26), rnd.uniform(10, 18)
        ph = rnd.uniform(0, 1)
        for ring in range(10, 0, -1):                                    # bands of colour, outer to inner, like oil
            t = ring / 10.0
            h = (ph + t * 0.9) % 1.0
            col = colorsys.hsv_to_rgb(h, 0.75, 0.95)
            pts = [(cx + math.cos(a) * rx * t * (1 + 0.12 * math.sin(3 * a + ph * 6)), cy + math.sin(a) * ry * t * (1 + 0.12 * math.cos(2 * a + ph * 6))) for a in [i * 2 * math.pi / 60 for i in range(60)]]
            ImageDraw.Draw(lay).polygon(sc(pts), fill=(int(col[0] * 255), int(col[1] * 255), int(col[2] * 255), 115))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.6 * S)))
    hl = new(); hd = ImageDraw.Draw(hl)
    for k in range(3):                                                   # bright glints on the wet
        x, y = rnd.uniform(44, 84), rnd.uniform(44, 84)
        hd.ellipse(sc([(x - 3, y - 1.2), (x + 3, y + 1.2)]), fill=(255, 255, 255, 170))
    im.alpha_composite(hl.filter(ImageFilter.GaussianBlur(0.6 * S)))
    return im


def specks(seed):
    rnd = random.Random(seed)
    im = new()
    d = ImageDraw.Draw(im)
    for g in range(rnd.randint(2, 4)):
        gx, gy = rnd.uniform(40, 88), rnd.uniform(40, 88)
        for k in range(rnd.randint(3, 6)):
            x, y = gx + rnd.uniform(-11, 11), gy + rnd.uniform(-11, 11)
            r = rnd.uniform(2.6, 4.6)
            pts = [(x + math.cos(a) * r * rnd.uniform(0.75, 1.2), y + math.sin(a) * r * rnd.uniform(0.75, 1.2)) for a in [i * 2 * math.pi / 7 for i in range(7)]]
            d.polygon(sc([(px + 0.6, py + 0.8) for px, py in pts]), fill=(60, 50, 40, 120))
            d.polygon(sc(pts), fill=rnd.choice([(236, 232, 220, 255), (214, 212, 204, 255), (246, 244, 236, 255)]), outline=(70, 62, 52, 255))
            d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.1)]), fill=(255, 255, 255, 220))
    return im


for i, L in enumerate('ABC'):
    save(barnacles(5410 + i), 'LidBarnacles', 'LidBarnacles' + L)
    save(film(5413 + i), 'TearFilm', 'TearFilm' + L)
    save(specks(5416 + i), 'IrisSpecks', 'IrisSpecks' + L)
print('ok')
