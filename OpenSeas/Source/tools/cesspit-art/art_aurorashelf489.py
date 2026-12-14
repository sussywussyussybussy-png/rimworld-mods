# Round 489 of the perfect cesspit: the aurora shelf (PitPlacesG.cs, the end of AuroraLayout).
#   WatchersHides A/B/C  round the hole and the watchers' ring: one or two hides laid flat, shaggy grey-brown with a
#                        paler belly, the hollow of a body pressed in, a bald patch where the head lay, a horn cup or a
#                        mitten beside
#   MeltPools A/B/C      out on the floor: shallow meltwater pools in the silt, dark and still, a green fold and a rose
#                        one of the lights lying in them, a rim of new ice
#   128x128 each, drawn at 4x and brought down.
#   python art_aurorashelf489.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def hide(o, im, rng, cx, cy, a, scale):
    # a hide: a rough stretched shape with leg flaps, fur ticks, a paler middle and the hollow of a body
    lay = new(); d = ImageDraw.Draw(lay)
    base = rng.choice([(118, 98, 78), (132, 116, 96), (104, 92, 80)])
    pts = []
    for k in range(36):
        t = k / 36.0 * 6.283
        rx, ry = 30 * scale, 19 * scale
        flap = 1.0 + 0.28 * max(0, math.cos(4 * (t - 0.785))) ** 6              # four leg flaps on the diagonals
        r = 1 + rng.uniform(-0.06, 0.06)
        pts.append((cx + math.cos(t) * rx * r * flap, cy + math.sin(t) * ry * r * flap))
    pts = rotp(pts, cx, cy, a)
    d.polygon(sc(pts), fill=base + (255,), outline=OL)
    mid = rotp([(cx + math.cos(t / 20.0 * 6.283) * 18 * scale, cy + math.sin(t / 20.0 * 6.283) * 10 * scale) for t in range(20)], cx, cy, a)
    d.polygon(sc(mid), fill=lerp(base, (200, 186, 160), 0.35) + (255,))
    for k in range(int(140 * scale)):                                            # fur ticks
        t = rng.uniform(0, 6.283); rr = math.sqrt(rng.random())
        x, y = cx + math.cos(t) * 28 * scale * rr, cy + math.sin(t) * 17 * scale * rr
        x, y = rotp([(x, y)], cx, cy, a)[0]
        ang = a + rng.uniform(-0.4, 0.4)
        d.line(sc([(x, y), (x + math.cos(ang) * 2.2, y + math.sin(ang) * 2.2)]), fill=darker(base, 28), width=int(0.6 * S))
    # the hollow of a body, long, and a bald patch at the head end
    hol = rotp([(cx + math.cos(t / 20.0 * 6.283) * 14 * scale, cy + math.sin(t / 20.0 * 6.283) * 5 * scale) for t in range(20)], cx, cy, a)
    d.polygon(sc(hol), fill=darker(lerp(base, (200, 186, 160), 0.35), 30))
    hx, hy = rotp([(cx - 15 * scale, cy)], cx, cy, a)[0]
    d.ellipse(sc([(hx - 4 * scale, hy - 3.5 * scale), (hx + 4 * scale, hy + 3.5 * scale)]), fill=(166, 140, 112, 255))
    drop(lay, im, 60)


def cup(im, rng, x, y):
    lay = new(); d = ImageDraw.Draw(lay)
    a = rng.uniform(0, 6.283)
    pts = rotp([(x - 6, y - 2.5), (x + 4, y - 3.5), (x + 6, y), (x + 4, y + 3.5), (x - 6, y + 2.5)], x, y, a)
    d.polygon(sc(pts), fill=(222, 206, 168, 255), outline=OL)
    ex, ey = rotp([(x + 5, y)], x, y, a)[0]
    d.ellipse(sc([(ex - 2.6, ey - 3.4), (ex + 2.6, ey + 3.4)]), fill=(96, 80, 60, 255), outline=OL)
    drop(lay, im, 60)


def mitten(im, rng, x, y):
    lay = new(); d = ImageDraw.Draw(lay)
    col = rng.choice([(176, 60, 52), (60, 90, 150), (200, 170, 70)])
    a = rng.uniform(0, 6.283)
    pts = rotp([(x - 5, y - 4), (x + 3, y - 4.5), (x + 6, y - 1), (x + 5, y + 3), (x - 5, y + 4)], x, y, a)
    d.polygon(sc(pts), fill=col + (255,), outline=OL)
    th = rotp([(x - 1, y - 4), (x + 1, y - 8), (x + 4, y - 7), (x + 3, y - 4)], x, y, a)
    d.polygon(sc(th), fill=col + (255,), outline=OL)
    cf = rotp([(x - 5, y - 4), (x - 8, y - 4), (x - 8, y + 4), (x - 5, y + 4)], x, y, a)
    d.polygon(sc(cf), fill=(236, 232, 222, 255), outline=OL)
    drop(lay, im, 60)


def hides(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.choice([1, 2, 2])
    if n == 1: hide(None, im, rng, 64, 64, rng.uniform(-0.6, 0.6), 1.2)
    else:
        hide(None, im, rng, 50, 56, rng.uniform(-0.5, 0.5), 0.95)
        hide(None, im, rng, 78, 74, rng.uniform(-0.5, 0.5) + 0.3, 0.95)
    if rng.random() < 0.7: cup(im, rng, rng.choice([24, 104]), rng.uniform(30, 98))
    if rng.random() < 0.5: mitten(im, rng, rng.uniform(40, 88), rng.choice([18, 108]))
    return im


def blob(px, py, rx, ry, ph, rot, n=48):
    pts = []
    for k in range(n):
        t = k / float(n) * 6.283
        r = 1 + 0.1 * math.sin(2 * t + ph[0]) + 0.07 * math.sin(3 * t + ph[1]) + 0.04 * math.sin(5 * t + ph[2])
        x, y = math.cos(t) * rx * r, math.sin(t) * ry * r
        pts.append((px + x * math.cos(rot) - y * math.sin(rot), py + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def melt(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-4, 4), 64 + rng.uniform(-4, 4)
    pools = [(cx, cy, rng.uniform(26, 32), rng.uniform(16, 20))]
    if rng.random() < 0.6:
        a = rng.uniform(0, 6.283)
        pools.append((cx + math.cos(a) * 30, cy + math.sin(a) * 22, rng.uniform(11, 14), rng.uniform(7, 9)))
    shapes = []
    for px, py, rx, ry in pools:
        ph = (rng.uniform(0, 6), rng.uniform(0, 6), rng.uniform(0, 6)); rot = rng.uniform(-0.4, 0.4)
        shapes.append((px, py, rx, ry, blob(px, py, rx, ry, ph, rot), blob(px, py, rx - 2.6, ry - 2.4, ph, rot)))
    lay = new(); d = ImageDraw.Draw(lay)
    for px, py, rx, ry, outer, inner in shapes: d.polygon(sc(outer), fill=(214, 230, 236, 255), outline=(150, 170, 180, 255))
    m = Image.new('L', (W, W), 0); md = ImageDraw.Draw(m)
    for px, py, rx, ry, outer, inner in shapes:
        d.polygon(sc(inner), fill=(34, 48, 64, 255)); md.polygon(sc(inner), fill=255)
    lights = new(); ld = ImageDraw.Draw(lights)
    tilt = rng.uniform(-0.25, 0.25)
    for col, off, wd in (((100, 240, 160), -6, 7), ((255, 130, 190), 6, 6)):            # the lights lying in it
        pts2 = [(cx - 40 + t * 4, cy + off + (t * 4 - 40) * tilt + math.sin(t * 0.45 + seed) * 4) for t in range(21)]
        ld.line(sc(pts2), fill=col + (230,), width=int(wd * S))
    lights = lights.filter(ImageFilter.GaussianBlur(2.2 * S))
    lm = new(); lm.paste(lights, (0, 0), ImageChops.multiply(m, lights.split()[3]))
    lay.alpha_composite(lm)
    d = ImageDraw.Draw(lay)
    for px, py, rx, ry, outer, inner in shapes:                                         # a glint of the sky
        d.arc(sc([(px - rx * 0.7, py - ry * 0.75), (px + rx * 0.1, py - ry * 0.05)]), 200, 290, fill=(240, 250, 255, 170), width=int(0.9 * S))
    drop(lay, im, 40)
    return im


for n, sd in zip('ABC', (4891, 4892, 4893)):
    save(hides(sd), 'WatchersHides', 'WatchersHides' + n)
    save(melt(sd + 10), 'MeltPools', 'MeltPools' + n)
print('ok')
