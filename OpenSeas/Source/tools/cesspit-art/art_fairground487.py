# Round 487 of the perfect cesspit: the fairground (PitPlaces2.cs, the end of FairLayout).
#   HelterMats A/B/C     at the foot of the helter-skelter: round coir mats, bristly brown, worn pale in the middle,
#                        one slid over another, now and then a name chalked on one
#   WheelDrops A/B/C     under the big wheel: a straw hat, a knitted scarf, a single shoe, a burst bag of sweets,
#                        spectacles; two or three of them together
#   DodgemScuffs A/B/C   on the dodgem floor: black tyre arcs and little spark-scorch stars
#   ConfettiDrifts A/B/C on the pale open ground: a drift of confetti discs of every colour, curls of streamer, now and
#                        then a flattened paper hat
#   128x128 each, drawn at 4x and brought down.
#   python art_fairground487.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
def darker(c, k=40): return tuple(max(0, min(255, v - k)) for v in c[:3]) + (255,)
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




COIR, COIRD, COIRL = (150, 102, 56), (104, 68, 36), (196, 150, 98)


def mat(d, x, y, r, rng, name):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=COIR + (255,), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.42), (x + r * 0.55, y + r * 0.42)]), fill=COIRL + (255,))
    for k in range(int(r * 9)):                                                                  # the bristle
        a = rng.uniform(0, 6.283); rr = r * math.sqrt(rng.uniform(0.1, 0.95))
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8
        d.line(sc([(px, py), (px + rng.uniform(-1.2, 1.2), py + rng.uniform(-1.2, 1.2))]), fill=COIRD + (200,), width=max(1, int(0.6 * S)))
    if name:
        d.line(sc([(x - r * 0.35, y), (x - r * 0.1, y - 2), (x + r * 0.05, y + 1), (x + r * 0.3, y - 2)]), fill=(236, 232, 220, 230), width=max(1, int(0.9 * S)))


def mats(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    n = rng.choice([1, 2, 2, 3])
    for k in range(n):
        x, y = 64 + rng.uniform(-18, 18) * (n > 1), 64 + rng.uniform(-16, 16) * (n > 1)
        mat(d, x, y, rng.uniform(22, 30) if n > 1 else 34, rng, rng.random() < 0.35)
    drop(lay, im, 60)
    return im


def hat(d, x, y, rng):
    d.ellipse(sc([(x - 18, y - 12), (x + 18, y + 12)]), fill=(222, 196, 120, 255), outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(x - 9, y - 7), (x + 9, y + 6)]), fill=(240, 216, 140, 255), outline=OL, width=int(1.0 * S))
    d.arc(sc([(x - 9, y - 7), (x + 9, y + 6)]), 180, 360, fill=(170, 40, 50, 255), width=int(2.2 * S))           # the band
    for k in range(8): d.line(sc([(x - 16 + k * 4, y - 8), (x - 14 + k * 4, y + 8)]), fill=(196, 168, 96, 160), width=max(1, int(0.5 * S)))


def scarf(d, x, y, rng):
    pts = [(x - 30 + k * 6, y + math.sin(k * 0.9) * 6) for k in range(11)]
    for k in range(len(pts) - 1):
        col = (190, 50, 60) if (k // 2) % 2 == 0 else (240, 230, 210)
        d.line(sc([pts[k], pts[k + 1]]), fill=OL, width=int(8.4 * S))
    for k in range(len(pts) - 1):
        col = (190, 50, 60) if (k // 2) % 2 == 0 else (240, 230, 210)
        d.line(sc([pts[k], pts[k + 1]]), fill=col + (255,), width=int(6.6 * S))
    for e in (pts[0], pts[-1]):
        for f in range(4): d.line(sc([(e[0] - 2 + f * 1.5, e[1] + 3), (e[0] - 2 + f * 1.5, e[1] + 8)]), fill=(190, 50, 60, 255), width=max(1, int(0.8 * S)))


def shoe(d, x, y, rng):
    d.polygon(sc([(x - 14, y + 4), (x - 14, y - 4), (x - 4, y - 7), (x + 10, y - 6), (x + 16, y), (x + 12, y + 6), (x - 10, y + 7)]), fill=(70, 40, 30, 255), outline=OL)
    d.ellipse(sc([(x - 10, y - 4), (x + 2, y + 4)]), fill=(150, 110, 80, 255))
    for k in range(3): d.line(sc([(x + 1 + k * 3, y - 4), (x + 3 + k * 3, y + 3)]), fill=(220, 210, 190, 255), width=max(1, int(0.7 * S)))


def sweets(d, x, y, rng):
    d.polygon(sc([(x - 8, y - 10), (x + 8, y - 12), (x + 10, y + 6), (x - 9, y + 8)]), fill=(236, 226, 206, 255), outline=OL)
    d.line(sc([(x - 7, y - 4), (x + 8, y - 5)]), fill=(80, 150, 200, 255), width=int(1.4 * S))
    for k in range(9):
        sx, sy = x + rng.uniform(4, 22), y + rng.uniform(-10, 14)
        col = rng.choice([(240, 90, 120), (250, 210, 80), (120, 210, 140), (150, 120, 230), (250, 150, 60)])
        d.ellipse(sc([(sx - 2.4, sy - 2.4), (sx + 2.4, sy + 2.4)]), fill=col + (255,), outline=OL, width=max(1, int(0.6 * S)))


def specs(d, x, y, rng):
    for s in (-1, 1): d.ellipse(sc([(x + s * 7 - 5, y - 5), (x + s * 7 + 5, y + 5)]), outline=OL, width=int(1.4 * S), fill=(200, 220, 230, 120))
    d.arc(sc([(x - 3, y - 4), (x + 3, y + 2)]), 200, 340, fill=OL, width=int(1.2 * S))
    for s in (-1, 1): d.line(sc([(x + s * 12, y - 1), (x + s * 20, y + 6)]), fill=OL, width=int(1.2 * S))


def drops(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    things = rng.sample([hat, scarf, shoe, sweets, specs], rng.choice([2, 3]))
    spots = [(44, 46), (84, 52), (60, 88), (36, 82), (90, 92)]
    rng.shuffle(spots)
    for f, (x, y) in zip(things, spots): f(d, x + rng.uniform(-4, 4), y + rng.uniform(-4, 4), rng)
    drop(lay, im, 60)
    return im


def scuffs(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(3, 5)):                                                           # tyre arcs
        r = rng.uniform(18, 34); cx, cy = 64 + rng.uniform(-(54 - r), 54 - r), 64 + rng.uniform(-(54 - r), 54 - r)
        a0 = rng.uniform(0, 360)
        for w, al in ((5.0, 70), (3.0, 130)):
            d.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), a0, a0 + rng.uniform(40, 90), fill=(20, 20, 24, al), width=int(w * S))
    for k in range(rng.randint(2, 4)):                                                           # spark scorches
        x, y = 64 + rng.uniform(-34, 34), 64 + rng.uniform(-34, 34)
        d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=(30, 26, 22, 150))
        for j in range(8):
            a = j * 0.785 + rng.uniform(-0.2, 0.2); L = rng.uniform(5, 10)
            d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=(40, 34, 28, 160), width=max(1, int(0.9 * S)))
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(120, 140, 170, 200))
    lay = lay.filter(ImageFilter.GaussianBlur(0.4 * S))
    fade = Image.new('L', lay.size, 0); ImageDraw.Draw(fade).ellipse([10 * S, 10 * S, 118 * S, 118 * S], fill=255)
    fade = fade.filter(ImageFilter.GaussianBlur(8 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], fade))
    im.alpha_composite(lay)
    return im


CONF = [(240, 90, 120), (250, 210, 80), (120, 210, 140), (110, 170, 240), (180, 120, 230), (250, 150, 60), (250, 250, 250)]


def confetti(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    for k in range(rng.randint(2, 3)):                                                          # streamer curls
        x0, y0 = cx + rng.uniform(-30, 30), cy + rng.uniform(-30, 30)
        col = rng.choice(CONF)
        pts = [(x0 + t * 1.6 + math.sin(t * 0.5) * 6, y0 + math.cos(t * 0.5) * 6) for t in range(26)]
        d.line(sc(pts), fill=darker(col, 60), width=int(3.4 * S))
        d.line(sc(pts), fill=col + (255,), width=int(2.4 * S))
    if rng.random() < 0.4:                                                                       # a paper hat, flattened
        hx, hy = cx + rng.uniform(-20, 20), cy + rng.uniform(-20, 20)
        col = rng.choice(CONF[:6])
        d.polygon(sc([(hx - 12, hy + 6), (hx + 12, hy + 6), (hx + 8, hy - 2), (hx + 4, hy + 2), (hx, hy - 4), (hx - 4, hy + 2), (hx - 8, hy - 2)]), fill=col + (255,), outline=OL)
    for k in range(rng.randint(90, 130)):                                                       # the confetti, thickest in the middle
        a = rng.uniform(0, 6.283); r = 44 * (rng.random() ** 0.8)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
        rr = rng.uniform(1.4, 2.4)
        d.ellipse(sc([(x - rr, y - rr * 0.7), (x + rr, y + rr * 0.7)]), fill=rng.choice(CONF) + (255,))
    drop(lay, im, 40)
    return im


for n, sd in zip('ABC', (4871, 4872, 4873)):
    save(mats(sd), 'HelterMats', 'HelterMats' + n)
    save(drops(sd + 10), 'WheelDrops', 'WheelDrops' + n)
    save(scuffs(sd + 20), 'DodgemScuffs', 'DodgemScuffs' + n)
    save(confetti(sd + 30), 'ConfettiDrifts', 'ConfettiDrifts' + n)
print('ok')
