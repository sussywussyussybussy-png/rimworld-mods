# Round 484 of the perfect cesspit: the amber trench's floor (PitPlacesG.cs, the end of AmberLayout).
#   ResinSeeps A/B/C   down the dark middle: a little pool of resin welling up through the silt, skinned gold on top,
#                      darker amber underneath, a bubble or two standing in it, a wet stain of it round the edge
#   FernPrints A/B/C   on the pale floor: fern fronds pressed flat in the stone, brown on cream, every leaflet, a curled
#                      head or two, now and then a beetle pressed with them
#   128x128 each, drawn at 4x and brought down.
#   python art_amberfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




AMB, AMBL, AMBD, GOLD = (214, 128, 32), (250, 196, 90), (128, 62, 14), (255, 226, 140)
FERN, FERND = (122, 82, 44), (84, 52, 26)


def seep(seed):
    rng = random.Random(seed)
    im = new()
    stain = new(); sd = ImageDraw.Draw(stain)
    sd.polygon(sc(wob(64, 66, 46, 36, rng, 26, 0.2)), fill=(110, 56, 10, 120))
    im.alpha_composite(stain.filter(ImageFilter.GaussianBlur(5 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    pools = [(64 + rng.uniform(-4, 4), 64 + rng.uniform(-4, 4), rng.uniform(30, 38), rng.uniform(22, 28))]
    for k in range(rng.randint(1, 3)):
        a = rng.uniform(0, 6.283)
        pools.append((64 + math.cos(a) * 30, 64 + math.sin(a) * 24, rng.uniform(8, 13), rng.uniform(6, 10)))
    for x, y, rx, ry in pools:
        poly = wob(x, y, rx, ry, rng, 22, 0.14)
        d.polygon(sc(poly), fill=AMBD + (255,), outline=OL)
        d.line(sc(poly + [poly[0]]), fill=OL, width=int(1.3 * S))
        d.polygon(sc(wob(x - rx * 0.05, y - ry * 0.08, rx * 0.84, ry * 0.8, rng, 22, 0.12)), fill=AMB + (255,))
        d.polygon(sc(wob(x - rx * 0.18, y - ry * 0.22, rx * 0.52, ry * 0.45, rng, 18, 0.15)), fill=AMBL + (255,))
        d.arc(sc([(x - rx * 0.7, y - ry * 0.7), (x + rx * 0.2, y + ry * 0.1)]), 200, 280, fill=GOLD + (255,), width=max(1, int(1.6 * S)))
    x, y, rx, ry = pools[0]
    for k in range(rng.randint(2, 4)):                                                           # bubbles standing in it
        bx, by, br = x + rng.uniform(-rx * 0.5, rx * 0.5), y + rng.uniform(-ry * 0.4, ry * 0.5), rng.uniform(2.2, 4.4)
        d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), fill=AMBL + (255,), outline=darker(AMB, 50), width=max(1, int(0.9 * S)))
        d.ellipse(sc([(bx - br * 0.55, by - br * 0.6), (bx - br * 0.1, by - br * 0.2)]), fill=(255, 250, 220, 255))
    for k in range(rng.randint(1, 2)):                                                           # a little thing caught in it
        tx, ty = x + rng.uniform(-rx * 0.4, rx * 0.4), y + rng.uniform(-ry * 0.3, ry * 0.3)
        ang = rng.uniform(0, 6.283)
        def Q(u, v): return (tx + u * math.cos(ang) - v * math.sin(ang), ty + u * math.sin(ang) + v * math.cos(ang))
        for sgn in (-1, 1):                                                                      # a gnat: two pale wings, a dark body
            d.polygon(sc([Q(0.5, 0), Q(-1.5, sgn * 3.6), Q(-3.8, sgn * 3.0), Q(-1.6, sgn * 0.4)]), fill=(255, 236, 190, 200), outline=(120, 70, 20, 200))
        d.line(sc([Q(-3.6, 0), Q(2.4, 0)]), fill=(52, 26, 8, 255), width=max(1, int(1.4 * S)))
        d.ellipse(sc([(Q(2.6, 0)[0] - 1.1, Q(2.6, 0)[1] - 1.1), (Q(2.6, 0)[0] + 1.1, Q(2.6, 0)[1] + 1.1)]), fill=(52, 26, 8, 255))
    drop(lay, im, 55)
    return im


def frond(d, x0, y0, L, ang, rng, col):
    pts = []
    curl = rng.uniform(-0.012, 0.012)
    a = ang
    x, y = x0, y0
    for k in range(int(L)):
        pts.append((x, y)); a += curl; x += math.cos(a); y += math.sin(a)
    d.line(sc(pts), fill=col + (255,), width=max(1, int(1.4 * S)))
    n = int(L / 3.2)
    for k in range(2, n):
        px, py = pts[min(len(pts) - 1, int(k * 3.2))]
        t = k / n
        ll = (1 - t) * L * 0.22 + 2.2
        pa = a = ang + curl * k * 3.2
        for s in (-1, 1):
            la = pa + s * 1.05
            mx, my = px + math.cos(la) * ll * 0.55, py + math.sin(la) * ll * 0.55
            ex, ey = px + math.cos(la + s * 0.25) * ll, py + math.sin(la + s * 0.25) * ll
            d.polygon(sc([(px, py), (mx + math.cos(la + 1.57) * 1.0, my + math.sin(la + 1.57) * 1.0), (ex, ey), (mx - math.cos(la + 1.57) * 1.0, my - math.sin(la + 1.57) * 1.0)]), fill=col + (230,))
    ex, ey = pts[-1]                                                                              # the curled head, if it has one
    if rng.random() < 0.5:
        d.arc(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), 0, 300, fill=col + (255,), width=max(1, int(1.3 * S)))


def ferns(seed):
    rng = random.Random(seed)
    im = new()
    slab = new(); sd = ImageDraw.Draw(slab)
    sd.polygon(sc(wob(64, 64, 52, 46, rng, 12, 0.1)), fill=(236, 222, 192, 120))
    im.alpha_composite(slab.filter(ImageFilter.GaussianBlur(3 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(2, 4)):
        col = FERN if rng.random() < 0.6 else FERND
        x0, y0 = 64 + rng.uniform(-26, 26), 64 + rng.uniform(-26, 26)
        frond(d, x0, y0, rng.uniform(30, 48), rng.uniform(0, 6.283), rng, col)
    for k in range(rng.randint(2, 4)):                                                           # little curled heads, unopened
        x, y, r = 64 + rng.uniform(-36, 36), 64 + rng.uniform(-36, 36), rng.uniform(2.5, 4)
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), 0, 320, fill=FERND + (255,), width=max(1, int(1.2 * S)))
        d.arc(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), 0, 300, fill=FERND + (255,), width=max(1, int(1 * S)))
    if rng.random() < 0.7:                                                                       # a beetle pressed with them
        bx, by = 64 + rng.uniform(-28, 28), 64 + rng.uniform(-28, 28)
        d.ellipse(sc([(bx - 3.2, by - 4.4), (bx + 3.2, by + 4.4)]), fill=(64, 40, 22, 255))
        d.line(sc([(bx, by - 4.2), (bx, by + 4.2)]), fill=(120, 84, 48, 255), width=max(1, int(0.6 * S)))
        for s in (-1, 1):
            for k in (-1, 0, 1): d.line(sc([(bx + s * 3, by + k * 2.4), (bx + s * 5.6, by + k * 3.2)]), fill=(64, 40, 22, 255), width=max(1, int(0.7 * S)))
    im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4841, 4842, 4843)):
    save(seep(sd), 'ResinSeeps', 'ResinSeeps' + n)
    save(ferns(sd + 10), 'FernPrints', 'FernPrints' + n)
print('ok')
