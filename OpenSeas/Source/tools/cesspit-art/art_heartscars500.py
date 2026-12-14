# Round 500 of the perfect cesspit: the beating heart's open flesh (PitPlacesH.cs, the end of HeartLayout).
#   ScarTissue A/B/C   four and five cells from a vein: pale puckered scar tissue, shiny and drawn tight, a star of
#                      little pulled creases round each, pinker at the edges where it meets the flesh
#   OldSutures A/B/C   out on the open flesh: a long healed cut closed with small even black stitches, the knots all
#                      tied off on the same side, the scar line pale between them
#   128x128 each, drawn at 4x and brought down.
#   python art_heartscars500.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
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




SCAR, SCARL, EDGE, CREASE = (236, 206, 196, 200), (252, 236, 230, 220), (196, 110, 110, 120), (170, 120, 116, 170)


def scar(seed):
    rng = random.Random(seed)
    im = new()
    for k in range(rng.randint(1, 2)):
        cx, cy = rng.uniform(44, 84), rng.uniform(44, 84)
        rx, ry, rot = rng.uniform(22, 32), rng.uniform(5, 8), rng.uniform(0, 3.1)
        outline = wob(cx, cy, rx + 4, ry + 4, rng, 30, 0.18, rot)
        blurred(im, lambda d: d.polygon(sc(outline), fill=EDGE), 3)                            # pinker where it meets the flesh
        body = wob(cx, cy, rx, ry, rng, 36, 0.3, rot)
        blurred(im, lambda d: d.polygon(sc(body), fill=SCAR), 1.2)
        lay = new(); d = ImageDraw.Draw(lay)
        d.polygon(sc(wob(cx - 1, cy - 1.5, rx * 0.7, ry * 0.35, rng, 24, 0.2, rot)), fill=SCARL)   # the shine
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(3 * S)))
        lay = new(); d = ImageDraw.Draw(lay)
        for i in range(rng.randint(10, 14)):                                                   # the pulled creases, a star round it
            t = i / 18 * 6.283 + rng.uniform(-0.1, 0.1)
            ex, ey = math.cos(t) * rx, math.sin(t) * ry
            x0, y0 = cx + ex * 1.0 * math.cos(rot) - ey * 1.0 * math.sin(rot), cy + ex * 1.0 * math.sin(rot) + ey * 1.0 * math.cos(rot)
            k2 = rng.uniform(1.25, 1.9)
            x1, y1 = cx + ex * k2 * math.cos(rot) - ey * k2 * math.sin(rot), cy + ex * k2 * math.sin(rot) + ey * k2 * math.cos(rot)
            d.line(sc([(x0, y0), (x1, y1)]), fill=CREASE, width=int(0.9 * S))
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6 * S)))
    return im


def sutures(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(0, 3.1)
    L = rng.uniform(40, 52)
    pts = []
    for t in range(9):
        u = -L + t * 2 * L / 8
        v = math.sin(t * 0.8 + seed) * 4
        pts.append((64 + math.cos(a) * u - math.sin(a) * v, 64 + math.sin(a) * u + math.cos(a) * v))
    pts = spline(pts, 8)
    blurred(im, lambda d: d.polygon(sc(ribbon(pts, 2, 5)), fill=EDGE), 2.5)                  # the healed flesh, pinker
    blurred(im, lambda d: d.line(sc(pts), fill=SCAR, width=int(2.4 * S)), 0.6)               # the scar line, pale
    lay = new(); d = ImageDraw.Draw(lay)
    n = len(pts)
    for i in range(3, n - 3, 4):                                                               # the stitches, small and even
        x, y = pts[i]; px, py = pts[i - 1]
        ang = math.atan2(y - py, x - px) + math.pi / 2 + 0.25
        dx, dy = math.cos(ang) * 4.2, math.sin(ang) * 4.2
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=(20, 16, 18, 255), width=int(1.1 * S))
        kx, ky = x + dx, y + dy                                                                # the knot, always the same side
        d.ellipse(sc([(kx - 1.1, ky - 1.1), (kx + 1.1, ky + 1.1)]), fill=(20, 16, 18, 255))
        for s_ in (-1, 1): d.line(sc([(kx, ky), (kx + dx * 0.4 + s_ * dy * 0.25, ky + dy * 0.4 - s_ * dx * 0.25)]), fill=(20, 16, 18, 255), width=int(0.6 * S))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.3 * S)))
    return im


for i, n in enumerate('ABC'):
    save(scar(5000 + i), 'ScarTissue', 'ScarTissue' + n)
    save(sutures(5010 + i), 'OldSutures', 'OldSutures' + n)
print('ok')
