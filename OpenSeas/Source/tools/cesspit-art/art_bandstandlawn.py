# Round 398 of the perfect cesspit: the drowned bandstand's lost property and worm casts (PitPlacesC.cs, BandstandLayout).
#   LostProperty A/B/C   by the avenues: what the audience dropped and never came back for (a straw boater with a striped
#                        ribbon and a white glove; a parasol with a sprung spoke and a child's red ball; a beaded purse and
#                        a programme), the grass grown up round it
#   WormCasts A/B/C      out on the open lawns: lugworm casts, coiled heaps of silt like squeezed-out rope, each with its
#                        hollow beside it, and now and then a jelly bag of eggs on a thread
#   128x128 each, drawn at 4x and brought down.
#   python art_bandstandlawn.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




GRASS, GRASSD, GRASSL = (61, 92, 51), (40, 64, 34), (92, 128, 74)
SILT, SILTD, SILTL = (150, 136, 108, 255), (112, 100, 78, 255), (186, 172, 140, 255)


def tufts(d, rnd, cx, cy, rx, ry, n):
    # the grass grown up round it: a few blades leaning over the edge
    for _ in range(n):
        a = rnd.uniform(0, 2 * math.pi)
        x, y = cx + math.cos(a) * rx * rnd.uniform(0.8, 1.05), cy + math.sin(a) * ry * rnd.uniform(0.8, 1.05)
        lean = rnd.uniform(-0.5, 0.5); L = rnd.uniform(5, 9)
        d.line(sc([(x, y), (x + math.sin(lean) * L * 0.5, y - L)]), fill=rnd.choice([GRASSD, GRASSL]) + (255,), width=int(1.4 * S))


def boater(d, cx, cy, s):
    d.ellipse(sc([(cx - 22 * s, cy - 13 * s), (cx + 22 * s, cy + 13 * s)]), fill=(222, 198, 136, 255), outline=OL, width=int(1.2 * S))   # the brim
    for k in range(5):
        r = 22 * s - k * 2.4 * s
        d.ellipse(sc([(cx - r, cy - r * 0.59), (cx + r, cy + r * 0.59)]), outline=(186, 160, 100, 255), width=int(0.6 * S))
    d.ellipse(sc([(cx - 13 * s, cy - 10 * s), (cx + 13 * s, cy + 4 * s)]), fill=(230, 208, 148, 255), outline=OL)   # the crown
    d.chord(sc([(cx - 13 * s, cy - 6 * s), (cx + 13 * s, cy + 6 * s)]), 0, 180, fill=(40, 50, 110, 255), outline=OL)   # the band
    d.line(sc([(cx - 12 * s, cy + 2 * s), (cx + 12 * s, cy + 2 * s)]), fill=(200, 40, 40, 255), width=int(1.4 * S))


def glove(d, cx, cy, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + u * ca - v * sa, cy + u * sa + v * ca)
    palm = [P(-8, -6), P(4, -7), P(6, 6), P(-8, 6)]
    d.polygon(sc(palm), fill=(236, 232, 222, 255), outline=OL)
    for k, L in enumerate((10, 12, 11, 8)):
        y = -5 + k * 3.6
        d.line(sc([P(4, y), P(4 + L, y + (k - 1.5) * 1.2)]), fill=OL, width=int(4 * S)); d.line(sc([P(4, y), P(4 + L, y + (k - 1.5) * 1.2)]), fill=(236, 232, 222, 255), width=int(2.6 * S))
    d.line(sc([P(-4, 6), P(-2, 14)]), fill=OL, width=int(4.4 * S)); d.line(sc([P(-4, 6), P(-2, 14)]), fill=(236, 232, 222, 255), width=int(3 * S))


def parasol(d, cx, cy, r, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    # closed half way, lying on its side: a fan of panels, one spoke sprung through
    cols = [(232, 196, 206, 255), (248, 236, 238, 255)]
    for k in range(6):
        a0 = ang - 0.8 + k * 0.27; a1 = a0 + 0.27
        d.polygon(sc([(cx, cy), (cx + math.cos(a0) * r, cy + math.sin(a0) * r), (cx + math.cos(a1) * r * 0.94, cy + math.sin(a1) * r * 0.94)]), fill=cols[k % 2], outline=OL)
    sp = ang - 0.8 + 2.2 * 0.27
    d.line(sc([(cx + math.cos(sp) * r * 0.9, cy + math.sin(sp) * r * 0.9), (cx + math.cos(sp) * r * 1.2, cy + math.sin(sp) * r * 1.2 - 3)]), fill=OL, width=int(1.4 * S))
    hx, hy = cx - math.cos(ang) * r * 0.75, cy - math.sin(ang) * r * 0.75
    d.line(sc([(cx, cy), (hx, hy)]), fill=OL, width=int(2.6 * S)); d.line(sc([(cx, cy), (hx, hy)]), fill=(120, 80, 50, 255), width=int(1.4 * S))
    d.arc(sc([(hx - 5, hy - 2), (hx + 3, hy + 8)]), 90, 270, fill=OL, width=int(2.6 * S))


def ball(d, cx, cy, r):
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(204, 40, 40, 255), outline=OL, width=int(1.2 * S))
    d.arc(sc([(cx - r * 0.7, cy - r), (cx + r * 1.3, cy + r)]), 110, 250, fill=(250, 230, 120, 255), width=int(1.4 * S))
    d.ellipse(sc([(cx - r * 0.55, cy - r * 0.6), (cx - r * 0.15, cy - r * 0.25)]), fill=(255, 200, 200, 220))


def purse(d, cx, cy):
    d.chord(sc([(cx - 12, cy - 12), (cx + 12, cy + 12)]), 0, 180, fill=(70, 40, 90, 255), outline=OL)
    for k in range(9):
        x = cx - 10 + k * 2.5
        for j in range(3): d.ellipse(sc([(x - 0.6, cy + 2 + j * 3), (x + 0.6, cy + 3.2 + j * 3)]), fill=(220, 200, 230, 255))
    d.line(sc([(cx - 12, cy), (cx + 12, cy)]), fill=(214, 182, 90, 255), width=int(2.4 * S))
    d.ellipse(sc([(cx - 3, cy - 4), (cx - 0.5, cy - 1)]), fill=(214, 182, 90, 255), outline=OL)
    d.ellipse(sc([(cx + 0.5, cy - 4), (cx + 3, cy - 1)]), fill=(214, 182, 90, 255), outline=OL)


def programme(d, cx, cy, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + u * ca - v * sa, cy + u * sa + v * ca)
    d.polygon(sc([P(-11, -15), P(11, -15), P(11, 15), P(-11, 15)]), fill=(232, 222, 196, 255), outline=OL)
    d.polygon(sc([P(-11, -15), P(11, -15), P(11, -7), P(-11, -7)]), fill=(150, 40, 40, 255))
    for k in range(5):
        d.line(sc([P(-7, -3 + k * 3.6), P(7 - (k % 2) * 4, -3 + k * 3.6)]), fill=(120, 110, 96, 255), width=int(0.8 * S))
    d.polygon(sc([P(11, 15), P(5, 15), P(11, 9)]), fill=(200, 190, 166, 255), outline=OL)       # a dog-eared corner


def lost(n):
    rnd = random.Random(3980 + n)
    im = new()
    shadow(im, 64, 66, 40, 26, 70)
    d = ImageDraw.Draw(im)
    if n == 0:
        boater(d, 58, 58, 1.2)
        glove(d, 92, 90, 0.6)
    elif n == 1:
        parasol(d, 70, 60, 40, 0.5)
        ball(d, 38, 94, 10)
    else:
        programme(d, 50, 64, -0.35)
        purse(d, 86, 78)
    tufts(d, rnd, 64, 66, 42, 30, 26)
    save(im, 'LostProperty', 'LostProperty' + 'ABC'[n])


def cast(d, cx, cy, s, rnd):
    # a lugworm cast: a rope of silt squeezed out and piled on itself in loose loops, like a heap of spaghetti
    pts = [(cx + rnd.uniform(-8, 8) * s, cy + rnd.uniform(-5, 5) * s)]
    a = rnd.uniform(0, 2 * math.pi)
    for k in range(110):
        a += rnd.uniform(0.25, 0.65) * (1 if (k // 18) % 2 == 0 else -1)
        x, y = pts[-1]
        nx, ny = x + math.cos(a) * 2.6 * s, y + math.sin(a) * 1.8 * s
        dx, dy = nx - cx, (ny - cy) / 0.7
        r = math.hypot(dx, dy); lim = (17 - k * 0.07) * s
        if r > lim: nx, ny = cx + dx / r * lim, cy + dy / r * lim * 0.7; a += 1.2
        pts.append((nx, ny - k * 0.03 * s))                # it heaps up a little towards the end
    for i in range(len(pts) - 1):
        d.line(sc([pts[i], pts[i + 1]]), fill=OL, width=int((6 * s + 1.4) * S))
        d.line(sc([pts[i], pts[i + 1]]), fill=SILT if (i // 3) % 3 else SILTL, width=int(6 * s * S))
    for i in range(3, len(pts) - 1, 4):
        x, y = pts[i]
        d.arc(sc([(x - 1.8 * s, y - 1.4 * s), (x + 1.8 * s, y + 1.4 * s)]), 200, 340, fill=SILTD, width=int(0.7 * S))


def hollow(d, cx, cy, r):
    d.ellipse(sc([(cx - r, cy - r * 0.7), (cx + r, cy + r * 0.7)]), fill=(72, 66, 52, 255), outline=OL)
    d.ellipse(sc([(cx - r * 0.5, cy - r * 0.35), (cx + r * 0.5, cy + r * 0.35)]), fill=(40, 36, 28, 255))


def eggbag(d, cx, cy, r, rnd):
    d.line(sc([(cx, cy + r), (cx + 2, cy + r + 8)]), fill=(220, 220, 200, 255), width=int(0.8 * S))
    lay_col = (236, 214, 170, 200)
    d.ellipse(sc([(cx - r, cy - r * 1.3), (cx + r, cy + r)]), fill=lay_col, outline=OL, width=int(0.8 * S))
    for _ in range(14):
        x, y = cx + rnd.uniform(-r * 0.7, r * 0.7), cy + rnd.uniform(-r, r * 0.7)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(200, 150, 90, 255))


def casts(n):
    rnd = random.Random(3990 + n)
    im = new()
    d = ImageDraw.Draw(im)
    spots = [((44, 56), 1.0), ((86, 78), 0.85)] if n == 0 else [((40, 82), 0.9), ((70, 46), 1.05), ((98, 90), 0.75)] if n == 1 else [((60, 66), 1.2)]
    for (x, y), s in spots:
        blurred(im, lambda dd, x=x, y=y, s=s: dd.ellipse(sc([(x - 16 * s, y - 10 * s), (x + 16 * s, y + 12 * s)]), fill=(20, 30, 16, 90)), 2)
        d = ImageDraw.Draw(im)
        hollow(d, x + 18 * s, y + 6 * s, 4.5 * s)
        cast(d, x, y, s, rnd)
    if n == 2:
        eggbag(d, 96, 46, 8, rnd)
    save(im, 'WormCasts', 'WormCasts' + 'ABC'[n])


for n in range(3):
    lost(n); casts(n)
print('ok')
