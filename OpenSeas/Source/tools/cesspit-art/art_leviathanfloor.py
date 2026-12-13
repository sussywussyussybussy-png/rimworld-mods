# Round 433 of the perfect cesspit: the leviathan's open floor (PitPlacesH.cs, the end of LeviathanLayout).
#   SloughedBarnacles A/B/C  on the abyss, whale barnacles the leviathan scraped off its hide as it passed: white
#                            crowns each the size of a fist, six-ribbed, hollow in the middle, some still with a strip
#                            of grey skin they grew into
#   SnotFlowers A/B/C        on the bone sand, broken bone with bone-eating worms rooted in it: a red fuzz of feathery
#                            plumes the size of a fingernail each, crowded on the bone, nothing else living near
#   128x128 each, drawn at 4x and brought down.
#   python art_leviathanfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def crown(im, x, y, r, rot, rnd):
    shadow(im, x, y, r * 1.05, r, 120)
    d = ImageDraw.Draw(im)
    pts = []
    for k in range(36):                                   # six-lobed outline
        a = rot + k / 36 * 2 * math.pi
        rr = r * (0.9 + 0.1 * math.cos(6 * (a - rot)))
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=(206, 204, 192, 255), outline=(60, 58, 54, 255))
    lay = new(); dl = ImageDraw.Draw(lay)                  # lit from the top left, shaded to the bottom right
    dl.ellipse(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.2, y + r * 0.2)]), fill=(250, 248, 238, 150))
    dl.ellipse(sc([(x - r * 0.1, y - r * 0.1), (x + r, y + r)]), fill=(120, 116, 104, 120))
    lay = lay.filter(ImageFilter.GaussianBlur(r * 0.35 * S))
    mask = Image.new('L', (W, W), 0); ImageDraw.Draw(mask).polygon(sc(pts), fill=255)
    im.paste(Image.alpha_composite(im, lay), (0, 0), mask)
    d = ImageDraw.Draw(im)
    for k in range(6):                                    # the ribs run up the cone
        a = rot + k / 6 * 2 * math.pi
        d.line(sc([(x + math.cos(a) * r * 0.42, y + math.sin(a) * r * 0.42), (x + math.cos(a) * r * 0.9, y + math.sin(a) * r * 0.9)]), fill=(150, 146, 134, 255), width=max(1, int(0.9 * S)))
        a2 = a + math.pi / 6
        d.line(sc([(x + math.cos(a2) * r * 0.45, y + math.sin(a2) * r * 0.45), (x + math.cos(a2) * r * 0.78, y + math.sin(a2) * r * 0.78)]), fill=(232, 230, 220, 255), width=max(1, int(0.7 * S)))
    h = r * 0.4                                           # the hollow where the animal sat
    d.ellipse(sc([(x - h, y - h * 0.9), (x + h, y + h * 0.9)]), fill=(46, 40, 38, 255), outline=(90, 86, 80, 255))
    d.ellipse(sc([(x - h * 0.6 + h * 0.3, y - h * 0.5 + h * 0.3), (x + h * 0.6 + h * 0.3, y + h * 0.5 + h * 0.3)]), fill=(24, 20, 20, 255))
    if rnd.random() < 0.4:                                # a sea pig's tooth? no: a speck of pink tissue left inside
        d.ellipse(sc([(x - h * 0.3, y - h * 0.3), (x + h * 0.1, y + h * 0.05)]), fill=(150, 96, 96, 220))


def barnacles(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    if rnd.random() < 0.75:                               # the strip of hide they grew into
        a = rnd.uniform(0, math.pi); ca, sa = math.cos(a), math.sin(a)
        L, w = rnd.uniform(30, 38), rnd.uniform(16, 20)
        ps = spline([(cx - ca * L + sa * rnd.uniform(-3, 3), cy - sa * L), (cx + sa * 3, cy - ca * 2), (cx + ca * L, cy + sa * L + rnd.uniform(-3, 3))], 8)
        rib = ribbon(ps, w, w * 0.6)
        shadow(im, cx, cy, L * 0.9, w * 0.6, 90)
        d = ImageDraw.Draw(im)
        d.polygon(sc(rib), fill=(84, 88, 96, 255), outline=(36, 38, 42, 255))
        for k in range(10):                               # the hide's grooves and the frayed torn edge
            t = rnd.uniform(-0.9, 0.9)
            px, py = cx + ca * L * t, cy + sa * L * t
            d.line(sc([(px - sa * w * 0.4, py + ca * w * 0.4), (px + sa * w * 0.4 + ca * 3, py - ca * w * 0.4 + sa * 3)]), fill=(110, 114, 122, 255), width=S)
        for k in range(5):
            t = rnd.uniform(-0.8, 0.8)
            px, py = cx + ca * L * t, cy + sa * L * t
            d.ellipse(sc([(px - 1.6, py - 1.2), (px + 1.6, py + 1.2)]), fill=(196, 190, 196, 255))   # pale scars
    spots = []
    for _ in range(rnd.randint(3, 6)):
        for t in range(60):
            r = rnd.uniform(7, 11.5)
            x, y = cx + rnd.gauss(0, 15), cy + rnd.gauss(0, 13)
            if r + 6 < x < 122 - r and r + 6 < y < 122 - r and all(math.hypot(x - a2, y - b2) > r + r2 - 1 for a2, b2, r2 in spots):
                spots.append((x, y, r)); break
    spots.sort(key=lambda s: s[1])
    for x, y, r in spots: crown(im, x, y, r, rnd.uniform(0, 1), rnd)
    d = ImageDraw.Draw(im)
    for _ in range(rnd.randint(4, 8)):                    # crumbs of broken shell
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 20)
        if 10 < x < 118 and 10 < y < 118:
            s = rnd.uniform(1.2, 2.4)
            d.polygon(sc([(x - s, y), (x, y - s * 0.8), (x + s, y + s * 0.3), (x - s * 0.2, y + s)]), fill=(214, 210, 198, 255), outline=(80, 76, 70, 255))
    return im


def plume(d, x, y, a, L, rnd):
    ca, sa = math.cos(a), math.sin(a)
    tip = (x + ca * L, y + sa * L)
    d.line(sc([(x, y), tip]), fill=(120, 24, 34, 255), width=max(1, int(1.1 * S)))
    for k in range(1, 5):                                 # the feathered sides
        t = k / 5
        px, py = x + ca * L * t, y + sa * L * t
        for s in (-1, 1):
            b = a + s * 0.9
            d.line(sc([(px, py), (px + math.cos(b) * L * 0.32 * (1.1 - t), py + math.sin(b) * L * 0.32 * (1.1 - t))]), fill=(214, 60, 70, 255), width=max(1, int(0.7 * S)))
    d.ellipse(sc([(tip[0] - 1.1, tip[1] - 1.1), (tip[0] + 1.1, tip[1] + 1.1)]), fill=(255, 150, 150, 255))


def snot(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    a = rnd.uniform(0, math.pi); ca, sa = math.cos(a), math.sin(a)
    L, w = rnd.uniform(26, 34), rnd.uniform(11, 15)
    ps = spline([(cx - ca * L, cy - sa * L), (cx + sa * 2, cy - ca * 2), (cx + ca * L, cy + sa * L)], 8)
    rib = ribbon(ps, w * 1.15, w * 0.8)
    blurred(im, lambda dd: dd.polygon(sc([(x + 2, y + 3) for x, y in rib]), fill=(30, 22, 16, 120)), 2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(rib), fill=(196, 182, 150, 255), outline=(70, 60, 46, 255))   # the bone, a broken length of rib
    for e, ww in ((ps[0], w * 1.15), (ps[-1], w * 0.8)):                         # the broken ends, spongy inside
        d.ellipse(sc([(e[0] - ww * 0.45, e[1] - ww * 0.45), (e[0] + ww * 0.45, e[1] + ww * 0.45)]), fill=(150, 128, 96, 255), outline=(70, 60, 46, 255))
        for k in range(6):
            q = (e[0] + rnd.uniform(-ww, ww) * 0.3, e[1] + rnd.uniform(-ww, ww) * 0.3)
            d.ellipse(sc([(q[0] - 0.9, q[1] - 0.9), (q[0] + 0.9, q[1] + 0.9)]), fill=(96, 78, 58, 255))
    d.line(sc([(cx - ca * L * 0.8 - sa * w * 0.3, cy - sa * L * 0.8 + ca * w * 0.3 - 1), (cx + ca * L * 0.7 - sa * w * 0.3, cy + sa * L * 0.7 + ca * w * 0.3 - 1)]), fill=(236, 226, 200, 255), width=max(1, int(1.4 * S)))
    blurred(im, lambda dd: dd.polygon(sc(ribbon(ps[2:-2], w * 0.9, w * 0.6)), fill=(150, 60, 60, 90)), 2)   # stained red where the worms root
    roots = []
    for _ in range(rnd.randint(11, 15)):
        t = rnd.uniform(-0.75, 0.75)
        roots.append((cx + ca * L * t + rnd.uniform(-w, w) * 0.35 * -sa, cy + sa * L * t + rnd.uniform(-w, w) * 0.35 * ca))
    roots.sort(key=lambda r: r[1])
    lay = new(); dl = ImageDraw.Draw(lay)
    for x, y in roots:
        for k in range(rnd.randint(2, 3)):
            plume(dl, x, y, rnd.uniform(0, 2 * math.pi), rnd.uniform(6, 10), rnd)
    sh = Image.new('RGBA', (W, W), (40, 10, 10, 0)); sh.putalpha(lay.split()[3].point(lambda v: v * 0.5))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.2 * S)), (S, 2 * S))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for x, y in roots: d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(240, 120, 120, 255))
    return im


for i, L in enumerate('ABC'):
    save(barnacles(4330 + i), 'SloughedBarnacles', 'SloughedBarnacles' + L)
    save(snot(4333 + i), 'SnotFlowers', 'SnotFlowers' + L)
print('ok')
