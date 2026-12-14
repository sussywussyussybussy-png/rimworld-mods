# Round 503 of the perfect cesspit: the weather station's turf (PitPlacesC.cs, the end of WeatherLayout).
#   GrassThermometers A/B/C  inside the paling: grass minimum thermometers on their little pegs a hand above the turf,
#                            long glass with the blue spirit column and its bulb, two or three in a row
#   BurstBalloons A/B/C      out on the headland: a weather balloon come down, burst red rubber in rags, the string
#                            tangled in loops, and the radiosonde's little white box on the end with its red label
#   128x128 each, drawn at 4x and brought down.
#   python art_weather503.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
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




def P(cx, cy, a, u, v):
    return (cx + math.cos(a) * u - math.sin(a) * v, cy + math.sin(a) * u + math.cos(a) * v)


def thermos(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    a = rng.uniform(-0.25, 0.25) + (math.pi / 2 if seed % 2 else 0)
    n = rng.randint(2, 3)
    for k in range(n):
        off = (k - (n - 1) / 2.0) * 13 + rng.uniform(-1.5, 1.5)
        cx, cy = P(64, 64, a, rng.uniform(-3, 3), off)
        L = rng.uniform(19, 24)
        for s_ in (-1, 1):                                                   # the two pegs, a little forked top each
            px, py = P(cx, cy, a, s_ * L * 0.62, 0)
            peg = [P(px, py, a, u, v) for u, v in ((-1.4, -4.6), (1.4, -4.6), (1.4, 4.6), (-1.4, 4.6))]
            d.polygon(sc(peg), fill=(150, 112, 70, 255), outline=OL)
            d.line(sc([P(px, py, a, 0, -3.6), P(px, py, a, 0, 3.6)]), fill=(186, 146, 96, 255), width=max(1, int(0.7 * S)))
        g0, g1 = P(cx, cy, a, -L, 0), P(cx, cy, a, L * 0.86, 0)
        d.line(sc([g0, g1]), fill=OL, width=int(4.2 * S))                    # the glass
        d.line(sc([g0, g1]), fill=(226, 238, 242, 255), width=int(2.8 * S))
        col = rng.uniform(0.35, 0.7)
        s0, s1 = P(cx, cy, a, -L + 3, 0), P(cx, cy, a, -L + 3 + (L * 1.86 - 6) * col, 0)
        d.line(sc([s0, s1]), fill=(70, 110, 220, 255), width=int(1.1 * S))      # the blue spirit
        ix, iy = P(cx, cy, a, -L + 3 + (L * 1.86 - 6) * col - 1.2, 0)
        d.line(sc([P(ix, iy, a, -0.8, 0), P(ix, iy, a, 0.8, 0)]), fill=(30, 30, 40, 255), width=int(1.4 * S))   # the index
        bx, by = P(cx, cy, a, L * 0.86 + 2.4, 0)
        d.ellipse(sc([(bx - 3, by - 2.6), (bx + 3, by + 2.6)]), fill=(90, 130, 230, 255), outline=OL)           # the bulb
        for t in range(6):                                                   # the scale ticks
            tx, ty = P(cx, cy, a, -L + 5 + t * (L * 1.6 / 6), -1.0)
            d.point((tx * S, ty * S), fill=(40, 40, 50, 255))
        d.line(sc([P(cx, cy, a, -L + 2, -0.7), P(cx, cy, a, L * 0.7, -0.7)]), fill=(255, 255, 255, 200), width=max(1, int(0.6 * S)))
    drop_shadow(im, lay, a=90, dy=2.5, blur=1.6)
    return im


def balloon(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    bx, by = 64 + rng.uniform(-10, 10), 64 + rng.uniform(-10, 10)
    # the string first, loops across the turf from the rubber to the box
    ang = rng.uniform(0, 6.28)
    ex, ey = bx + math.cos(ang) * 34, by + math.sin(ang) * 26
    pts = [(bx, by)]
    for k in range(1, 8):
        t = k / 8.0
        pts.append((bx + (ex - bx) * t + rng.uniform(-9, 9), by + (ey - by) * t + rng.uniform(-9, 9)))
    pts.append((ex, ey))
    d.line(sc(spline(pts, 8)), fill=(236, 232, 220, 255), width=max(1, int(0.9 * S)), joint='curve')
    # the rubber, in rags round where it came down
    spread = ang + math.pi + rng.uniform(-0.5, 0.5)                          # the rubber lies spread away from the string
    for k in range(rng.randint(3, 4)):
        a = spread + rng.uniform(-0.8, 0.8)
        L, w = rng.uniform(14, 22), rng.uniform(3.5, 6)
        x0, y0 = bx + rng.uniform(-2, 2), by + rng.uniform(-2, 2)
        top = [P(x0, y0, a, t * L, -w * (1 - t * 0.5) + rng.uniform(-1.2, 1.2)) for t in [i / 6.0 for i in range(7)]]
        bot = [P(x0, y0, a, t * L, w * (1 - t * 0.6) + rng.uniform(-1.2, 1.2)) for t in [i / 6.0 for i in range(7)]]
        tip = P(x0, y0, a, L + rng.uniform(1, 4), rng.uniform(-2, 2))
        col = rng.choice([(206, 60, 44, 235), (188, 48, 38, 235), (220, 86, 62, 235)])
        d.polygon(sc(top + [tip] + bot[::-1]), fill=col, outline=OL)
        d.line(sc([P(x0, y0, a, L * 0.15, -w * 0.3), P(x0, y0, a, L * 0.75, -w * 0.2)]), fill=(255, 160, 140, 200), width=max(1, int(0.8 * S)))
    d.ellipse(sc([(bx - 2.4, by - 2.4), (bx + 2.4, by + 2.4)]), fill=(150, 30, 26, 255), outline=OL)       # the neck, tied
    # the radiosonde: a little white box with a red label and its aerial
    a = rng.uniform(-0.6, 0.6)
    box = [P(ex, ey, a, u, v) for u, v in ((-6, -4.5), (6, -4.5), (6, 4.5), (-6, 4.5))]
    d.polygon(sc([(x + 1.2, y + 2) for x, y in box]), fill=(150, 150, 140, 255))
    d.polygon(sc(box), fill=(240, 240, 232, 255), outline=OL)
    lab = [P(ex, ey, a, u, v) for u, v in ((-4, -2.4), (2, -2.4), (2, 1.6), (-4, 1.6))]
    d.polygon(sc(lab), fill=(200, 50, 40, 255))
    d.line(sc([P(ex, ey, a, 6, 0), P(ex, ey, a, 15, 2)]), fill=(70, 70, 70, 255), width=max(1, int(0.8 * S)))
    drop_shadow(im, lay, a=80, dy=1.5, blur=1.2)
    return im


for n, sd in zip('ABC', (5031, 5032, 5033)):
    save(thermos(sd), 'GrassThermometers', 'GrassThermometers' + n)
    save(balloon(sd + 10), 'BurstBalloons', 'BurstBalloons' + n)
print('ok')
