# Round 414, the bell field: the prints the bells left where they sat and were hauled up again, the sounding leads let
# down ahead of them on their marked lines, and air still seeping up out of the hollows from bells buried under them.
#   python art_bellfield414.py "<staged Textures>/OpenSeas/Cesspit/Features"
#                         under them, like a lamprey's, lying where they fell, pale and ridged, some whole, some split,
#                         one still sharp enough to cut
#   BreathPores A/B/C     out in the open lanes between the rows: pores in the black floor that breathe, a ring of
#                         dull pink, puckered tissue round each dark mouth, the warm water shimmering up out of it
#                         with a string of bubbles
#   128x128 each, drawn at 4x and brought down.
#   python art_mawcaps.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


SILT = (88, 80, 70)
ABYSS = (58, 56, 56)


def bell_print(seed):
    random.seed(seed)
    im = new()
    cx, cy = 60 + random.uniform(-4, 4), 60 + random.uniform(-4, 4)
    R = random.uniform(24, 30)
    # the drag: where it was hauled off sideways before it lifted, a shallow groove and the chain's prints along it
    a = random.uniform(0, 2 * math.pi)
    ex, ey = cx + math.cos(a) * (R + 22), cy + math.sin(a) * (R + 22)
    ex, ey = max(10, min(118, ex)), max(10, min(118, ey))
    sx, sy = cx + math.cos(a) * R * 0.8, cy + math.sin(a) * R * 0.8
    blurred(im, lambda d: d.line(sc([(sx, sy), (ex, ey)]), fill=(40, 34, 28, 80), width=int(11 * S)), 3)
    blurred(im, lambda d: d.line(sc([(sx - 1, sy - 1), (ex - 1, ey - 1)]), fill=(150, 140, 120, 60), width=int(2 * S)), 1)
    d = ImageDraw.Draw(im)
    n = int(math.hypot(ex - sx, ey - sy) / 3.2)
    for i in range(n if random.random() < 0.5 else 0):
        t = (i + 0.5) / n
        x, y = sx + (ex - sx) * t, sy + (ey - sy) * t
        rot = a + (math.pi / 2 if i % 2 else 0)
        rx, ry = 1.1 * abs(math.cos(rot)) + 0.6, 1.1 * abs(math.sin(rot)) + 0.6
        d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), outline=(36, 30, 26, 200), width=int(0.6 * S))
    # the flattened floor inside the rim, a little darker, rust where the iron lip sat
    blurred(im, lambda dd: dd.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=(46, 40, 34, 120)), 2)
    # the rim of silt pushed up round it: lit on the upper left, shadowed on the lower right
    def rim(dd):
        for k in range(180):
            t = 2 * math.pi * k / 180
            x, y = cx + math.cos(t) * (R + 2.5), cy + math.sin(t) * (R + 2.5)
            lit = 0.5 + 0.5 * math.cos(t + math.pi * 0.75)
            col = lerp((44, 38, 32), (170, 160, 138), lit)
            dd.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=col + (int(90 + 90 * abs(lit - 0.5)),))
    blurred(im, rim, 0.9)
    d = ImageDraw.Draw(im)
    for _ in range(28):
        t = random.uniform(0, 2 * math.pi); rr = R - random.uniform(0.5, 3.5)
        x, y = cx + math.cos(t) * rr, cy + math.sin(t) * rr
        r = random.uniform(0.6, 1.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=lerp((120, 60, 30), (170, 96, 50), random.random()) + (int(random.uniform(90, 170)),))
    # a few rivet heads pressed into the silt in a ring, and a lost one lying there
    for k in range(14):
        t = 2 * math.pi * k / 14 + random.uniform(-0.05, 0.05)
        x, y = cx + math.cos(t) * (R - 2), cy + math.sin(t) * (R - 2)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(30, 26, 22, 200))
    x, y = cx + random.uniform(-8, 8), cy + random.uniform(-8, 8)
    d.ellipse(sc([(x - 1.5, y - 1.5), (x + 1.5, y + 1.5)]), fill=(70, 50, 38, 255))
    d.ellipse(sc([(x - 1.1, y - 1.2), (x + 0.2, y - 0.1)]), fill=(150, 110, 80, 255))
    return im


def sounding_lead(seed):
    random.seed(seed)
    im = new()
    # the line, laid out snaking across the silt
    pts = [(random.uniform(12, 18), random.uniform(40, 88))]
    a = random.uniform(-0.4, 0.4)
    for i in range(7):
        a = max(-1.0, min(1.0, a + random.uniform(-0.8, 0.8)))
        x, y = pts[-1]
        nx, ny = x + math.cos(a) * 11, y + math.sin(a) * 11
        if not 22 < ny < 106: a = -a * 0.5; ny = y + math.sin(a) * 11
        pts.append((nx, ny))
    line = spline(pts, 10)
    blurred(im, lambda d: d.line(sc([(x + 1, y + 1.5) for x, y in line]), fill=(20, 16, 12, 110), width=int(2 * S)), 1)
    d = ImageDraw.Draw(im)
    d.line(sc(line), fill=(52, 44, 34, 255), width=int(1.9 * S), joint='curve')
    d.line(sc(line), fill=(150, 132, 100, 255), width=int(1.2 * S), joint='curve')
    for i in range(0, len(line) - 1, 3):
        x, y = line[i]
        d.line(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(100, 86, 64, 255), width=int(0.5 * S))
    # its marks at every fathom: leather, white calico, red bunting, blue serge, a knot
    marks = [(120, 80, 50), (232, 228, 214), (190, 40, 40), (52, 70, 130), (120, 80, 50), (232, 228, 214)]
    step = len(line) // 7
    for k in range(1, 7):
        x, y = line[k * step]
        x1, y1 = line[k * step + 1]
        aa = math.atan2(y1 - y, x1 - x) + math.pi / 2
        col = marks[(k - 1) % len(marks)]
        tip = (x + math.cos(aa) * 3.2, y + math.sin(aa) * 3.2)
        d.polygon(sc([(x - math.cos(aa - 1.57) * 1.2, y - math.sin(aa - 1.57) * 1.2), tip, (x + math.cos(aa - 1.57) * 1.2, y + math.sin(aa - 1.57) * 1.2)]), fill=col + (255,), outline=(36, 30, 26, 255))
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(60, 50, 38, 255))
    # the lead: a long cone lying on its side, dull blue-grey, the tallow in its hollowed base with silt stuck in it
    lx, ly = line[-1]
    px, py = line[-6]
    ang = math.atan2(ly - py, lx - px)
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (lx + (ca * u - sa * v) * 1.5, ly + (sa * u + ca * v) * 1.5)
    blurred(im, lambda dd: dd.polygon(sc([P(-1, 5.5), P(20, 8.5), P(20, -5.5), P(-1, -3.5)]), fill=(20, 16, 12, 120)), 1.4)
    d = ImageDraw.Draw(im)
    body = [P(0, -2.2), P(18, -5.2), P(19.5, -3), P(19.5, 3), P(18, 5.2), P(0, 2.2)]
    d.polygon(sc(body), fill=(96, 104, 112, 255), outline=(30, 32, 36, 255))
    d.polygon(sc([P(1, -1.6), P(17.5, -4.2), P(17.5, -2.2), P(1, -0.4)]), fill=(150, 158, 166, 255))
    cxe, cye = P(19.5, 0)
    d.ellipse(sc([(cxe - 4.8, cye - 4.8), (cxe + 4.8, cye + 4.8)]), fill=(70, 76, 84, 255), outline=(30, 32, 36, 255))
    d.ellipse(sc([(cxe - 3.3, cye - 3.3), (cxe + 3.3, cye + 3.3)]), fill=(228, 220, 196, 255))
    for _ in range(6):
        r = random.uniform(0.3, 0.6); x, y = cxe + random.uniform(-1.6, 1.6), cye + random.uniform(-1.6, 1.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(90, 80, 64, 255))
    # the eye at the narrow end, the line tied to it
    ex, ey = P(-0.5, 0)
    d.ellipse(sc([(ex - 1.8, ey - 1.8), (ex + 1.8, ey + 1.8)]), outline=(50, 54, 60, 255), width=int(0.9 * S))
    return im


def air_seep(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-10, 10), 80 + random.uniform(-6, 10)
    # the hole, and the silt stirred up and settled round it
    blurred_on(im, lambda d: d.ellipse(sc([(cx - 16, cy - 12), (cx + 16, cy + 12)]), fill=(110, 104, 96, 110)), 3, ABYSS)
    blurred(im, lambda d: d.ellipse(sc([(cx - 5.5, cy - 4.2), (cx + 5.5, cy + 4.2)]), fill=(14, 12, 12, 255)), 0.8)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 6, cy - 4.8), (cx + 6, cy + 4.8)]), 190, 340, fill=(140, 132, 120, 200), width=int(0.8 * S))
    # the bubbles: out of the hole and away, growing as they go, wobbling, a few breaking into smaller ones
    a0 = random.uniform(-2.0, -1.1)
    x, y, r = cx, cy - 2, 1.0
    for i in range(15):
        a = a0 + 0.5 * math.sin(i * 0.9 + seed)
        x += math.cos(a) * (2.2 + r * 0.9) + random.uniform(-1.2, 1.2)
        y += math.sin(a) * (2.2 + r * 0.9) + random.uniform(-0.6, 0.6)
        if not (14 < x < 114 and 14 < y < 114): break
        r = min(4.6, r * random.uniform(1.04, 1.14))
        rr = r * random.uniform(0.8, 1.1)
        for (ox, oy, q) in [(0, 0, rr)] + ([(random.uniform(-4, 4), random.uniform(-3, 3), rr * 0.4)] if random.random() < 0.4 else []):
            bx, by = x + ox, y + oy
            d.ellipse(sc([(bx - q, by - q * 0.9), (bx + q, by + q * 0.9)]), fill=(150, 176, 190, 70), outline=(210, 230, 240, 200), width=max(1, int(0.5 * S)))
            d.ellipse(sc([(bx - q * 0.6, by - q * 0.6), (bx - q * 0.1, by - q * 0.15)]), fill=(255, 255, 255, 220))
    # and a bloom of tiny ones round the mouth of the hole
    for _ in range(14):
        bx, by = cx + random.uniform(-7, 7), cy + random.uniform(-7, 2)
        q = random.uniform(0.4, 0.9)
        d.ellipse(sc([(bx - q, by - q), (bx + q, by + q)]), fill=(200, 222, 232, 180))
    return im


for i, s in enumerate('ABC'):
    save(bell_print(4140 + i), 'BellPrint', 'BellPrint' + s)
    save(sounding_lead(4150 + i), 'SoundingLead', 'SoundingLead' + s)
    save(air_seep(4160 + i), 'AirSeep', 'AirSeep' + s)
print('ok')
