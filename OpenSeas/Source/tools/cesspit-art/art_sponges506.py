# Round 506 of the perfect cesspit: the sponge cathedral, outside the aisle walls (PitPlacesF.cs, the end of
# SpongesLayout).
#   SpongeSaplings A/B/C  young glass sponges, knee-high, three or four to a clump: pale see-through vases seen from
#                         above, a lattice of fine glass all through them, a frill round each mouth, a little rooting
#                         tuft of needles in the silt
#   128x128 each, drawn at 4x and brought down.
#   python art_sponges506.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def saplings(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.randint(3, 4)
    spots = []
    for k in range(80):
        if len(spots) >= n: break
        x, y = 64 + rng.uniform(-22, 22), 64 + rng.uniform(-14, 22)
        w = rng.uniform(3.6, 5.2)
        if all(abs(x - a) > w + c + 2 or abs(y - b) > 14 for a, b, c in spots): spots.append((x, y, w))
    spots.sort(key=lambda t: t[1])                                           # the further back first
    for x, y, w in spots:
        h = w * rng.uniform(4.6, 5.8)
        lean = rng.uniform(-5, 5)
        def body(t, side):                                                    # t 0 at the foot, 1 at the mouth; a vase, swelling then flaring
            ww = w * (0.35 + 0.3 * math.sin(t * 2.8) + 0.55 * t ** 3)
            return (x + lean * t + side * ww, y - h * t)
        left = [body(i / 10.0, -1) for i in range(11)]
        right = [body(i / 10.0, 1) for i in range(11)]
        def foot(dd):
            dd.ellipse(sc([(x - w * 1.3, y - 2.2), (x + w * 1.3, y + 2.6)]), fill=(90, 84, 70, 120))
        blurred(im, foot, 1.2)
        lay = new(); d = ImageDraw.Draw(lay)
        outline = left + right[::-1]
        d.polygon(sc(outline), fill=(214, 228, 224, 190), outline=(110, 128, 128, 255))
        lat = new(); ld = ImageDraw.Draw(lat)                                  # the lattice, crosshatched
        for k in range(-8, 9):
            ld.line(sc([(x + k * 3 - 12, y + 2), (x + k * 3 + 12, y - h - 2)]), fill=(250, 255, 252, 200), width=max(1, int(0.5 * S)))
            ld.line(sc([(x + k * 3 + 12, y + 2), (x + k * 3 - 12, y - h - 2)]), fill=(250, 255, 252, 200), width=max(1, int(0.5 * S)))
        for t in (0.25, 0.5, 0.75):
            a_, b_ = body(t, -1), body(t, 1)
            ld.line(sc([a_, b_]), fill=(236, 246, 242, 230), width=max(1, int(0.7 * S)))
        mask = Image.new('L', lay.size, 0); ImageDraw.Draw(mask).polygon(sc(outline), fill=255)
        lat.putalpha(ImageChops.multiply(lat.split()[3], mask))
        lay.alpha_composite(lat)
        d = ImageDraw.Draw(lay)
        mx_, my_ = body(1.0, 0)
        mw = w * (0.35 + 0.3 * math.sin(2.8) + 0.55)
        d.ellipse(sc([(mx_ - mw, my_ - mw * 0.4), (mx_ + mw, my_ + mw * 0.4)]), fill=(150, 170, 172, 230), outline=(110, 128, 128, 255))    # the mouth
        crest = []                                                            # the ruffled crest round it
        for k in range(25):
            a = k * 6.283 / 24
            rr = mw * (1.35 + 0.18 * math.sin(k * 2.1))
            crest.append((mx_ + math.cos(a) * rr, my_ + math.sin(a) * rr * 0.45 - 0.6))
        d.line(sc(crest), fill=(110, 128, 128, 255), width=max(1, int(1.6 * S)))
        d.line(sc(crest), fill=(244, 250, 248, 255), width=max(1, int(0.9 * S)))
        d.line(sc(left[2:9]), fill=(255, 255, 255, 230), width=max(1, int(0.9 * S)))
        drop_shadow(im, lay, a=70, dx=1.5, dy=1.0, blur=1.4)
    return im


for n, sd in zip('ABC', (5061, 5062, 5063)):
    save(saplings(sd), 'SpongeSaplings', 'SpongeSaplings' + n)
print('ok')
