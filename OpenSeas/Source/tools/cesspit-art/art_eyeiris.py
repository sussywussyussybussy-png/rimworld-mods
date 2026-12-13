# Round 465 of the perfect cesspit: the open eye's iris (PitPlacesH.cs, the end of EyeLayout).
#   IrisCrypts A/B/C    in the iris's middle band: the crypts, almond hollows in the brown going down dark, rimmed with
#                       lighter gold and crossed by a few fine pale threads of the iris still bridging them
#   IrisFreckles A/B/C  in the iris's outer band: freckles, flat spots of chestnut and dark brown and a little gold,
#                       scattered in a loose run, one now and then bigger and speckled darker
#   CatchLights A/B/C   in the iris's inner band, rare: the light caught in the wet of the eye, the bright reflection of a
#                       window, four panes or an arch, glowing, with a small round glint beside it. There is no window.
#   128x128 each, drawn at 4x and brought down.
#   python art_eyeiris.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def crypts(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.choice((2, 3, 3, 4))
    spots = []
    tries = 0
    while len(spots) < n and tries < 200:
        tries += 1
        cx, cy = rng.uniform(32, 96), rng.uniform(32, 96)
        rx, ry = rng.uniform(13, 20), rng.uniform(6.5, 9.5)
        if any(math.hypot(cx - a, cy - b) < (rx + r2) * 0.9 for a, b, r2 in spots): continue
        spots.append((cx, cy, rx))
        rot = rng.uniform(-0.5, 0.5) + 0.6
        rim = wob(cx, cy, rx + 2.6, ry + 2.4, rng, w=0.1, rot=rot)
        blurred(im, lambda d: d.polygon(sc(rim), fill=(214, 170, 92, 170)), 1.4)        # the raised gold lip
        hole = wob(cx, cy, rx, ry, rng, n=32, w=0.16, rot=rot)
        lay = new(); d = ImageDraw.Draw(lay)
        d.polygon(sc(hole), fill=(96, 58, 30, 255))
        for k, (f, c) in enumerate(((0.72, (62, 34, 20, 255)), (0.45, (34, 18, 12, 255)), (0.22, (18, 10, 8, 255)))):
            inner = wob(cx + 0.8, cy + 0.6, rx * f, ry * f, rng, n=24, w=0.12, rot=rot)
            d.polygon(sc(inner), fill=c)
        lay = lay.filter(ImageFilter.GaussianBlur(0.9 * S))
        d = ImageDraw.Draw(lay)
        d.line(sc(hole + hole[:1]), fill=(70, 40, 22, 200), width=max(1, int(0.9 * S)))
        for t in range(rng.randint(1, 2)):                                       # the threads still bridging it
            u = rng.uniform(-0.35, 0.35)
            a0, b0 = math.cos(rot), math.sin(rot)
            px, py = cx - b0 * u * ry, cy + a0 * u * ry
            L = rx * math.sqrt(max(0.1, 1 - u * u)) * rng.uniform(0.7, 1.0)
            q = spline([(px - a0 * L, py - b0 * L), (px + rng.uniform(-1, 1), py + rng.uniform(-1, 1)), (px + a0 * L, py + b0 * L)])
            d.line(sc(q), fill=(150, 104, 58, 220), width=max(1, int(1.2 * S)))
            d.line(sc(q), fill=(222, 182, 112, 230), width=max(1, int(0.5 * S)))
        im.alpha_composite(lay)
    return im


def freckles(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    ax, ay = rng.uniform(-1, 1), rng.uniform(-1, 1)
    L = math.hypot(ax, ay) or 1; ax, ay = ax / L, ay / L
    for k in range(rng.randint(7, 12)):
        t = rng.uniform(-40, 40)
        cx, cy = 64 + ax * t + rng.uniform(-14, 14), 64 + ay * t + rng.uniform(-14, 14)
        r = rng.uniform(3.0, 6.5)
        c = rng.choice(((112, 58, 28), (86, 42, 22), (132, 76, 34), (190, 140, 60)))
        d.polygon(sc(wob(cx, cy, r, r * rng.uniform(0.7, 1.0), rng, n=16, w=0.25, rot=rng.uniform(0, 3))), fill=c + (230,))
    bx, by = 64 + rng.uniform(-14, 14), 64 + rng.uniform(-14, 14)        # the bigger one, speckled
    d.polygon(sc(wob(bx, by, 9, 7, rng, n=24, w=0.18, rot=rng.uniform(0, 3))), fill=(98, 50, 24, 235))
    lay = lay.filter(ImageFilter.GaussianBlur(0.7 * S))
    d = ImageDraw.Draw(lay)
    for k in range(14):
        a, r = rng.uniform(0, 6.28), rng.uniform(0, 6.5)
        x, y = bx + math.cos(a) * r, by + math.sin(a) * r * 0.75
        s = rng.uniform(0.6, 1.3)
        d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=(52, 26, 14, 230))
    for k in range(5):
        a, r = rng.uniform(0, 6.28), rng.uniform(0, 5)
        x, y = bx + math.cos(a) * r, by + math.sin(a) * r * 0.75
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(214, 168, 80, 230))
    im.alpha_composite(lay)
    return im


def catch(i, seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 60, 60
    halo = new()
    ImageDraw.Draw(halo).ellipse(sc([(cx - 30, cy - 32), (cx + 30, cy + 32)]), fill=(255, 250, 236, 70))
    im.alpha_composite(halo.filter(ImageFilter.GaussianBlur(7 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    sk = 0.18                                                                # bowed a little, on the curve of the eye
    def P(x, y): return (cx + x + y * sk * 0.3 - (y * y) * 0.004 * (1 if x > 0 else -1) * 0, cy + y + x * sk * 0.2 + x * x * 0.006)
    if i == 0:                                                               # four panes
        for qx in (-1, 1):
            for qy in (-1, 1):
                x0, x1 = (2, 16) if qx > 0 else (-16, -2)
                y0, y1 = (2, 18) if qy > 0 else (-18, -2)
                d.polygon(sc([P(x0, y0), P(x1, y0), P(x1, y1), P(x0, y1)]), fill=(255, 254, 246, 235))
    elif i == 1:                                                             # an arched window, two lights
        pts = [P(-13, 20), P(13, 20)]
        for k in range(17):
            a = k / 16.0 * math.pi
            pts.append(P(13 * math.cos(a), -4 - 15 * math.sin(a)))
        d.polygon(sc(pts), fill=(255, 254, 246, 235))
        d.line(sc([P(0, 21), P(0, -19)]), fill=(0, 0, 0, 0), width=int(3.2 * S))
        d.line(sc([P(-14, 6), P(14, 6)]), fill=(0, 0, 0, 0), width=int(2.4 * S))
    else:                                                                    # a long bright smear, the window seen edge-on
        pts = [P(-20, -6), P(18, -14), P(22, -8), P(-16, 4)]
        d.polygon(sc(pts), fill=(255, 254, 246, 225))
        d.polygon(sc([P(-12, 8), P(10, 3), P(12, 7), P(-10, 12)]), fill=(255, 254, 246, 170))
    lay = lay.filter(ImageFilter.GaussianBlur(0.8 * S))
    glow = lay.filter(ImageFilter.GaussianBlur(3 * S))
    im.alpha_composite(glow); im.alpha_composite(lay)
    gx, gy = cx + rng.uniform(22, 30), cy + rng.uniform(18, 28)              # the small round glint
    g = new(); ImageDraw.Draw(g).ellipse(sc([(gx - 4, gy - 4), (gx + 4, gy + 4)]), fill=(255, 255, 250, 230))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.5 * S)))
    ImageDraw.Draw(g).ellipse(sc([(gx - 1.6, gy - 1.6), (gx + 1.6, gy + 1.6)]), fill=(255, 255, 255, 255))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(0.4 * S)))
    return im


for i, L in enumerate('ABC'):
    save(crypts(4650 + i), 'IrisCrypts', 'IrisCrypts' + L)
    save(freckles(46500 + i), 'IrisFreckles', 'IrisFreckles' + L)
    save(catch(i, 465000 + i), 'CatchLights', 'CatchLights' + L)
