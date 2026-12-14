# Round 494 of the perfect cesspit: the brinicle flat (PitPlacesG.cs, the end of BrinicleLayout).
#   Sastrugi A/B/C     on the open flat: hard ridges of ice cut by the current, sharp-topped and scooped under, all
#                      lying the one way like a frozen ploughed field, lit on one face and shadowed blue on the other
#   FrozenKelp A/B/C   on the grey of the cracks and shingle: brown and gold kelp fronds with round bladders, laid out
#                      flat under a clear skin of ice, a crack or two and a glint across it
#   128x128 each, drawn at 4x and brought down.
#   python art_brinicle494.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def mask_poly(pts, blur=0):
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m.filter(ImageFilter.GaussianBlur(blur * S)) if blur else m


def sastrugi(seed):
    rng = random.Random(seed)
    im = new()
    a = rng.uniform(-0.5, 0.5)                                                                  # the way the ridges lie
    patch = wob(64, 64, rng.uniform(40, 50), rng.uniform(32, 42), rng, 30, 0.18, rng.uniform(0, 3))
    lay = new(); d = ImageDraw.Draw(lay)
    n = rng.randint(6, 8)
    for k in range(n):
        off = -36 + k * 72 / (n - 1) + rng.uniform(-2, 2)
        pts = []
        for i in range(13):
            t = -50 + i * 100 / 12
            y = off + math.sin(t * 0.08 + k) * 3 + rng.uniform(-0.8, 0.8)
            pts.append((t, y))
        ridge = rotp([(64 + x, 64 + y) for x, y in pts], 64, 64, a)
        shade = rotp([(64 + x, 64 + y + 4.2) for x, y in pts], 64, 64, a)
        lit = rotp([(64 + x, 64 + y - 2.4) for x, y in pts], 64, 64, a)
        d.polygon(sc(ridge + shade[::-1]), fill=(150, 176, 206, 170))                          # the scooped blue underside
        d.polygon(sc(lit + ridge[::-1]), fill=(250, 252, 255, 230))                             # the lit face
        d.line(sc(ridge), fill=(255, 255, 255, 255), width=int(0.9 * S))                        # the sharp top
    m = mask_poly(patch, 5)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    return im


def frond(d, pts, w, col, rng):
    for i in range(len(pts) - 1):
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        ww = w * (0.6 + 0.4 * math.sin(i / len(pts) * math.pi)) * (1 + 0.25 * math.sin(i * 1.7))
        d.polygon(sc([(x0 + nx * ww, y0 + ny * ww), (x1 + nx * ww, y1 + ny * ww), (x1 - nx * ww, y1 - ny * ww), (x0 - nx * ww, y0 - ny * ww)]), fill=col)


def kelp(seed):
    rng = random.Random(seed)
    im = new()
    skin = wob(64, 64, 52, 48, rng, 30, 0.1, rng.uniform(0, 3))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(3, 5)):
        x, y = rng.uniform(34, 94), rng.uniform(34, 94); a = rng.uniform(0, 6.283)
        pts = [(x, y)]
        for i in range(5):
            a += rng.uniform(-0.5, 0.5); x += math.cos(a) * 9; y += math.sin(a) * 9
            pts.append((x, y))
        sp = spline(pts, 8)
        col = rng.choice([(140, 104, 46, 255), (168, 128, 54, 255), (116, 92, 40, 255)])
        w = rng.uniform(6, 9)
        body = ribbon(sp, w, w * 0.5)
        d.polygon(sc(body), fill=col, outline=darker(col, 50))
        d.line(sc(sp), fill=darker(col, 40), width=int(0.8 * S))                                # the midrib
        for i in range(4, len(sp) - 2, 7):                                                      # the bladders
            bx, by = sp[i]; r = rng.uniform(1.8, 2.6)
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=(196, 160, 70, 255), outline=darker(col, 60))
            d.ellipse(sc([(bx - r * 0.5, by - r * 0.6), (bx, by - r * 0.1)]), fill=(240, 220, 160, 255))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_poly(wob(64, 64, 46, 42, rng, 30, 0.08, 0), 1)))
    im.alpha_composite(lay)
    # the skin of clear ice over it
    ice = new(); di = ImageDraw.Draw(ice)
    di.polygon(sc(skin), fill=(200, 228, 244, 64))
    di.line(sc(skin + [skin[0]]), fill=(236, 248, 255, 170), width=int(1.4 * S))
    for k in range(rng.randint(2, 3)):                                                          # a crack or two
        x, y, a = rng.uniform(30, 98), rng.uniform(30, 98), rng.uniform(0, 6.283)
        pts = [(x, y)]
        for i in range(6):
            a += rng.uniform(-0.6, 0.6); x += math.cos(a) * 5; y += math.sin(a) * 5; pts.append((x, y))
        di.line(sc(pts), fill=(255, 255, 255, 200), width=int(0.7 * S))
    for k in range(3):                                                                          # glints
        x, y = rng.uniform(34, 94), rng.uniform(34, 94)
        di.line(sc([(x, y), (x + 10, y - 6)]), fill=(255, 255, 255, 150), width=int(1.4 * S))
    ice.putalpha(ImageChops.multiply(ice.split()[3], mask_poly(skin, 2)))
    im.alpha_composite(ice)
    return im


for i, n in enumerate('ABC'):
    save(sastrugi(4940 + i), 'Sastrugi', 'Sastrugi' + n)
    save(kelp(4950 + i), 'FrozenKelp', 'FrozenKelp' + n)
print('ok')
