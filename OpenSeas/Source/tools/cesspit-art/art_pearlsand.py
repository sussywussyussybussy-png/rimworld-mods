# Round 445 of the perfect cesspit: the pearl beds' open sand (PitPlacesH.cs, the end of PearlLayout).
#   RayPits A/B/C      on the open sand between the beds, where a ray has fed: a shallow dish blown out of the sand by
#                      the ray flapping on the bottom, the sand thrown up in a rim on the downcurrent side, and in the
#                      dish the cracked shells of what it found
#   NacreChips A/B/C   on the pale ripple crests, where the current sorts the light things: chips of the beds' broken
#                      oyster shells lying nacre up, mother-of-pearl catching the light pink and green and blue, and
#                      now and then a whole valve, its lip worn
#   128x128 each, drawn at 4x and brought down.
#   python art_pearlsand.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def wob(cx, cy, r, ry, rng, n=26, j=0.12):
    ph = [rng.uniform(0, 6.28) for _ in range(3)]
    pts = []
    for k in range(n):
        a = k / n * 2 * math.pi
        rr = 1 + j * (0.5 * math.sin(a * 2 + ph[0]) + 0.3 * math.sin(a * 3 + ph[1]) + 0.2 * math.sin(a * 5 + ph[2]))
        pts.append((cx + r * rr * math.cos(a), cy + ry * rr * math.sin(a)))
    return pts


def shell_bit(d, x, y, r, a, rng, nacre):
    # a broken valve: a fan-shaped chip, outside grey-brown with growth lines, or inside up showing the nacre
    pts = [(x, y)]
    sp = rng.uniform(0.7, 1.4)
    for k in range(7):
        t = a - sp / 2 + sp * k / 6
        rr = r * rng.uniform(0.75, 1.05)
        pts.append((x + rr * math.cos(t), y + rr * math.sin(t)))
    if nacre:
        base = rng.choice([(236, 226, 232), (222, 236, 232), (226, 230, 242), (240, 232, 220)])
        d.polygon(sc(pts), fill=base + (255,), outline=(150, 140, 130, 255))
        for k in range(3):
            c = rng.choice([(255, 190, 220), (170, 255, 220), (170, 200, 255), (255, 240, 180)])
            t = a + rng.uniform(-sp / 3, sp / 3); rr = r * rng.uniform(0.3, 0.7)
            d.ellipse(sc([(x + rr * math.cos(t) - r * 0.18, y + rr * math.sin(t) - r * 0.12), (x + rr * math.cos(t) + r * 0.18, y + rr * math.sin(t) + r * 0.12)]), fill=c + (200,))
    else:
        d.polygon(sc(pts), fill=(146, 132, 112, 255), outline=(96, 84, 70, 255))
        for k in (0.45, 0.7):
            arc = [(x + r * k * math.cos(a - sp / 2 + sp * i / 6), y + r * k * math.sin(a - sp / 2 + sp * i / 6)) for i in range(7)]
            d.line(sc(arc), fill=(110, 98, 82, 255), width=max(1, int(0.5 * S)))


def raypit(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-3, 3), 64 + rng.uniform(-3, 3)
    r, ry = rng.uniform(26, 32), rng.uniform(20, 26)
    rim_a = rng.uniform(0, 6.28)
    # the thrown-up rim, heavier on one side
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(60):
        a = rim_a + rng.gauss(0, 1.1)
        rr = rng.uniform(0.95, 1.25)
        x, y = cx + r * rr * math.cos(a), cy + ry * rr * math.sin(a)
        s = rng.uniform(3, 6)
        d.ellipse(sc([(x - s, y - s * 0.7), (x + s, y + s * 0.7)]), fill=(226, 214, 180, 120))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.5 * S)))
    # the dish: darker toward the middle, its lit lip on the far side
    for k, (f, col, bl) in enumerate([(1.0, (150, 136, 104, 120), 3.0), (0.8, (130, 116, 88, 120), 3.5), (0.5, (116, 104, 80, 110), 3.0)]):
        pts = wob(cx, cy, r * f, ry * f, rng)
        blurred(im, lambda dd, pts=pts, col=col: dd.polygon(sc(pts), fill=col), bl)
    blurred(im, lambda dd: dd.arc(sc([(cx - r, cy - ry), (cx + r, cy + ry)]), 200, 340, fill=(240, 230, 200, 150), width=int(1.6 * S)), 1.0)
    # little ripple scallops in the floor of the dish from the ray's wings
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(4):
        rr = 0.3 + k * 0.15
        d.arc(sc([(cx - r * rr, cy - ry * rr), (cx + r * rr, cy + ry * rr)]), rng.uniform(0, 90), rng.uniform(180, 300), fill=(100, 90, 70, 90), width=int(0.8 * S))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.5 * S)))
    # the cracked shells of what it ate
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(rng.randint(5, 8)):
        a = rng.uniform(0, 6.28); rr = rng.uniform(0, 0.6)
        x, y = cx + r * rr * math.cos(a), cy + ry * rr * math.sin(a)
        shell_bit(d, x, y, rng.uniform(4.5, 7), rng.uniform(0, 6.28), rng, rng.random() < 0.4)
    sh = lay.copy(); sh = Image.composite(Image.new('RGBA', (W, W), (40, 30, 20, 110)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), lay.getchannel('A'))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), (int(0.8 * S), int(1.2 * S)))
    im.alpha_composite(lay)
    return im


def nacre(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64, 64
    # one whole valve, nacre up: a rounded oyster shape with its hinge, the nacre a smooth shifting sheen
    for _ in range(rng.randint(1, 2)):
        x, y = cx + rng.uniform(-22, 22), cy + rng.uniform(-22, 22)
        r = rng.uniform(11, 14); a = rng.uniform(0, 6.28)
        pts = []
        for k in range(30):
            t = k / 30 * 2 * math.pi
            rr = r * (1 - 0.22 * max(0, math.cos(t)) ** 3)          # flattened toward the hinge
            px, py = rr * math.cos(t), rr * 0.72 * math.sin(t)
            pts.append((x + px * math.cos(a) - py * math.sin(a), y + px * math.sin(a) + py * math.cos(a)))
        d.polygon(sc(pts), fill=(126, 114, 96, 255))
        inner = [(x + (px - x) * 0.84, y + (py - y) * 0.84) for px, py in pts]
        m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(inner), fill=255)
        sheen = Image.new('RGBA', (W, W), (230, 228, 236, 255)); sd = ImageDraw.Draw(sheen)
        for k in range(6):
            c = [(255, 196, 222), (180, 246, 222), (178, 204, 255), (255, 238, 190)][k % 4]
            t = a + k * 1.05; rr = r * 0.45
            sd.ellipse(sc([(x + rr * math.cos(t) - r * 0.5, y + rr * math.sin(t) - r * 0.35), (x + rr * math.cos(t) + r * 0.5, y + rr * math.sin(t) + r * 0.35)]), fill=c + (255,))
        sheen = sheen.filter(ImageFilter.GaussianBlur(2.2 * S)); sheen.putalpha(m)
        lay.alpha_composite(sheen)
        d = ImageDraw.Draw(lay)
        hx, hy = x + r * 0.86 * math.cos(a), y + r * 0.86 * math.sin(a)
        d.ellipse(sc([(hx - 2, hy - 2), (hx + 2, hy + 2)]), fill=(96, 84, 70, 255))                  # the hinge
        mx, my = x - r * 0.3 * math.cos(a), y - r * 0.3 * math.sin(a)
        blurred(lay, lambda q: q.ellipse(sc([(mx - 2.6, my - 2), (mx + 2.6, my + 2)]), fill=(200, 170, 190, 130)), 0.6)   # the muscle scar, off to one side
    for _ in range(rng.randint(9, 13)):
        a = rng.uniform(0, 6.28); rr = rng.uniform(4, 34)
        x, y = cx + rr * math.cos(a), cy + rr * 0.8 * math.sin(a)
        shell_bit(d, x, y, rng.uniform(4, 7.5), rng.uniform(0, 6.28), rng, rng.random() < 0.75)
    sh = Image.composite(Image.new('RGBA', (W, W), (60, 50, 30, 120)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), lay.getchannel('A'))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), (int(0.8 * S), int(1.2 * S)))
    im.alpha_composite(lay)
    # glints
    gl = new(); g = ImageDraw.Draw(gl)
    a = lay.getchannel('A').resize((128, 128))
    pts = [(x, y) for y in range(0, 128, 2) for x in range(0, 128, 2) if a.getpixel((x, y)) > 200]
    rng.shuffle(pts)
    for x, y in pts[:9]:
        g.line(sc([(x - 2.4, y), (x + 2.4, y)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
        g.line(sc([(x, y - 2.4), (x, y + 2.4)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
    im.alpha_composite(gl)
    return im


for n, sd in zip('ABC', (4451, 4452, 4453)):
    save(raypit(sd), 'RayPits', 'RayPits' + n)
    save(nacre(sd + 10), 'NacreChips', 'NacreChips' + n)
print('ok')
