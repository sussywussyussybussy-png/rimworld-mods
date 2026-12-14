# Round 508 of the perfect cesspit: the kraken's garden, between the arms (PitPlacesH.cs, the end of KrakenLayout).
#   SettledInk A/B/C   a cloud of kraken ink come down on the pale churned silt and soaked into it: a blot dark as a
#                      bruise, violet-black, feathered at the edges, a fainter ring where it spread before it sank
#   EggFestoons A/B/C  strings of clear grape-sized eggs hung drooping from a stone, a tiny curled kraken in each with
#                      two dark eyes too big for it
#   128x128 each, drawn at 4x and brought down.
#   python art_kraken508.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def ink(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    R = random.uniform(30, 36)
    # the faint ring where it spread before it sank
    def ring(d):
        pts = []
        for k in range(49):
            a = k * 6.2832 / 48
            r = R * (1.12 + 0.08 * math.sin(a * 3 + seed) + 0.05 * math.sin(a * 7))
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85))
        d.polygon(sc(pts), fill=(70, 60, 90, 40))
    blurred(im, ring, 4.0)
    # the blot: many overlapping lobes, darker toward the heart
    def blot(d):
        for k in range(26):
            a = random.uniform(0, 6.2832); r = R * random.uniform(0.0, 0.75)
            rr = R * random.uniform(0.22, 0.42)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            d.ellipse(sc([(x - rr, y - rr * 0.85), (x + rr, y + rr * 0.85)]), fill=(30, 22, 50, 95))
    blurred(im, blot, 2.6)
    def heart(d):
        for k in range(12):
            a = random.uniform(0, 6.2832); r = R * random.uniform(0.0, 0.35)
            rr = R * random.uniform(0.18, 0.3)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            d.ellipse(sc([(x - rr, y - rr * 0.85), (x + rr, y + rr * 0.85)]), fill=(12, 8, 24, 130))
    blurred(im, heart, 2.0)
    # feathered fingers at the edge, where it ran along the silt's grain
    def fingers(d):
        for k in range(40):                                                     # small soft lobes, so the edge is feathered
            a = random.uniform(0, 6.2832); r = R * random.uniform(0.7, 1.05)
            rr = random.uniform(2.0, 5.0)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            d.ellipse(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), fill=(36, 26, 58, 80))
    blurred(im, fingers, 1.4)
    # specks thrown out beyond it, and a sheen of violet in the wet heart
    def specks(d):
        for k in range(16):
            a = random.uniform(0, 6.2832); r = R * random.uniform(1.0, 1.35)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85; rr = random.uniform(0.6, 1.6)
            d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(26, 18, 44, 200))
    blurred(im, specks, 0.5)
    blurred(im, lambda d: d.ellipse(sc([(cx - R * 0.3 - 4, cy - R * 0.25 - 3), (cx - R * 0.3 + 6, cy - R * 0.25 + 3)]), fill=(150, 110, 190, 60)), 2.0)
    return im


def eggs(seed):
    random.seed(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    a_ = random.uniform(0, 6.2832)
    sx, sy = 64 - math.cos(a_) * 18, 64 - math.sin(a_) * 18
    # the strings, drooping out from the stone in a fan
    n = random.randint(3, 4)
    a0 = a_
    strings = []
    for k in range(n):
        a = a0 + (k - (n - 1) / 2.0) * 0.5 + random.uniform(-0.12, 0.12)                     # all streaming one way, with the current
        L = random.uniform(30, 40)
        sag = random.uniform(-0.5, 0.5)
        pts = []
        for i in range(12):
            t = i / 11.0
            aa = a + sag * t * t
            pts.append((sx + math.cos(aa) * (6 + L * t), sy + math.sin(aa) * (6 + L * t)))
        strings.append(pts)
    for pts in strings:
        d.line(sc(pts), fill=(200, 196, 170, 200), width=int(1.2 * S))
    # the eggs along each string, smaller toward the ends
    egg_list = []
    for pts in strings:
        sp = spline(pts, 4)
        step = 0
        i = 4
        while i < len(sp):
            t = i / float(len(sp))
            r = 5.2 - 2.4 * t
            for e in range(3):
                egg_list.append((sp[i][0] + random.uniform(-r, r), sp[i][1] + random.uniform(-r, r), r * random.uniform(0.85, 1.0)))
            i += max(2, int(r * 0.9))
    random.shuffle(egg_list)
    for x, y, r in egg_list:
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(224, 232, 222, 150), outline=(120, 128, 118, 230), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(x - r * 0.55, y - r * 0.45), (x + r * 0.45, y + r * 0.55)]), fill=(236, 196, 140, 200))           # the yolk
        if r > 2.2:                                                                                                   # the little kraken, curled
            ex = x + r * 0.15; ey = y - r * 0.2
            d.ellipse(sc([(ex - 0.75, ey - 0.75), (ex + 0.05, ey + 0.05)]), fill=(20, 16, 22, 255))
            d.ellipse(sc([(ex + 0.25, ey - 0.75), (ex + 1.05, ey + 0.05)]), fill=(20, 16, 22, 255))
            d.arc(sc([(x - r * 0.7, y - r * 0.2), (x + r * 0.3, y + r * 0.8)]), 20, 200, fill=(196, 120, 110, 230), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(x - r * 0.65, y - r * 0.7), (x - r * 0.25, y - r * 0.35)]), fill=(255, 255, 255, 230))           # the glint
    # the stone they hang from
    st = []
    for k in range(16):
        a = k * 6.2832 / 16
        r = 7.5 * (1 + 0.15 * math.sin(a * 3 + seed))
        st.append((sx + math.cos(a) * r, sy + math.sin(a) * r * 0.8))
    d.polygon(sc(st), fill=(120, 116, 108, 255), outline=OL)
    d.ellipse(sc([(sx - 4, sy - 4.5), (sx + 1, sy - 1.5)]), fill=(156, 152, 142, 255))
    drop_shadow(im, lay, a=70, dx=1.2, dy=1.4, blur=1.3)
    return im


for n, sd in zip('ABC', (5081, 5082, 5083)):
    save(ink(sd), 'SettledInk', 'SettledInk' + n)
    save(eggs(sd + 10), 'EggFestoons', 'EggFestoons' + n)
print('ok')
