# Round 537 (14 Dec): the twilight shelf's brisingid stars, anchor chains and lost longlines (PitPlacesG.cs, TwilightLayout).
#   python art_twilight537.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (26, 24, 20, 255)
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



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out


def brisingid(lay, rnd, cx, cy, r):
    d = ImageDraw.Draw(lay)
    n = rnd.choice([10, 11, 12]); a0 = rnd.uniform(0, 30)
    for k in range(n):                                                 # the arms, long and thin, curving up into the current
        a = math.radians(a0 + k * 360 / n)
        bend = rnd.uniform(-0.5, 0.5)
        pts = [(cx + math.cos(a + bend * t * t) * r * t, cy + math.sin(a + bend * t * t) * r * t * 0.8 - t * t * 6) for t in [i / 10 for i in range(11)]]
        d.line(sc(pts), fill=OL, width=int(2.6 * S))
        d.line(sc(pts), fill=(236, 110, 54, 255), width=int(1.6 * S))
        for i in range(2, 11):                                         # the feathering, fine spines both sides
            x, y = pts[i]; x0, y0 = pts[i - 1]
            ang = math.atan2(y - y0, x - x0)
            for s in (-1, 1):
                aa = ang + s * 1.2
                d.line(sc([(x, y), (x + math.cos(aa) * 3, y + math.sin(aa) * 3)]), fill=(255, 190, 140, 230), width=max(1, int(0.5 * S)))
    d.ellipse(sc([(cx - 5, cy - 5), (cx + 5, cy + 5)]), fill=(214, 90, 44, 255), outline=OL)
    d.ellipse(sc([(cx - 2.5, cy - 3), (cx + 1, cy)]), fill=(255, 170, 120, 255))


def stars(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    spots = [(64, 64)] if rnd.random() < 0.4 else [(48, 56), (82, 76)]
    for (x, y) in spots: shadow(im, x, y + 4, 26, 12, 50)
    for (x, y) in spots: brisingid(lay, rnd, x + rnd.uniform(-4, 4), y + rnd.uniform(-4, 4), rnd.uniform(28, 38) if len(spots) == 1 else rnd.uniform(22, 28))
    drop_shadow(im, lay, 70, 1, 1.5, 1.0)
    return im


def link(d, x, y, a, horiz, rnd):
    c = (150, 70, 40) if rnd.random() < 0.7 else (120, 60, 40)
    w, h = (9, 5.5) if horiz else (4.5, 8)
    ca, sa = math.cos(a), math.sin(a)
    pts = []
    for k in range(20):
        t = k / 20 * 2 * math.pi
        px, py = math.cos(t) * w, math.sin(t) * h
        if not horiz: px, py = px * 0.55, py
        pts.append((x + px * ca - py * sa, y + px * sa + py * ca))
    d.polygon(sc(pts), fill=c + (255,), outline=OL)
    inner = [(x + (px - x) * 0.45, y + (py - y) * 0.45) for px, py in pts]
    d.polygon(sc(inner), fill=(70, 60, 54, 255) if horiz else lerp(c, (40, 30, 26), 0.3) + (255,))
    for k in range(3):                                                 # white fur of growth
        px, py = pts[rnd.randrange(len(pts))]
        d.ellipse(sc([(px - 1.2, py - 1.2), (px + 1.2, py + 1.2)]), fill=(232, 230, 220, 230))


def chains(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    pts = spline([(10 + rnd.uniform(0, 10), 30 + rnd.uniform(-10, 20)), (50, 60 + rnd.uniform(-14, 14)), (80, 64 + rnd.uniform(-14, 14)), (118, 100 + rnd.uniform(-20, 10))], 12)
    acc, out, last = 0, [], pts[0]
    for p in pts:
        acc += math.hypot(p[0] - last[0], p[1] - last[1]); last = p
        if acc >= 7: out.append(p); acc = 0
    for i, (x, y) in enumerate(out):
        j = min(len(out) - 1, i + 1); k = max(0, i - 1)
        a = math.atan2(out[j][1] - out[k][1], out[j][0] - out[k][0])
        link(d, x, y, a, i % 2 == 0, rnd)
    shadow(im, 64, 70, 54, 30, 40)
    drop_shadow(im, lay, 90, 1, 1.5, 1.0)
    return im


def lines(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    main = spline([(8, 40 + rnd.uniform(-10, 10)), (40, 70 + rnd.uniform(-16, 10)), (76, 48 + rnd.uniform(-10, 16)), (120, 80 + rnd.uniform(-14, 14))], 14)
    d.line(sc(main), fill=OL, width=int(1.6 * S))
    d.line(sc(main), fill=(200, 190, 150, 255), width=int(0.9 * S))
    for i in range(4, len(main) - 2, 6):                                # snoods and hooks
        x, y = main[i]
        a = rnd.uniform(0.6, 2.4)
        ex, ey = x + math.cos(a) * 9, y + math.sin(a) * 9
        d.line(sc([(x, y), (ex, ey)]), fill=(200, 190, 150, 255), width=max(1, int(0.6 * S)))
        d.arc(sc([(ex - 2.4, ey - 1), (ex + 2.4, ey + 4)]), 0, 220, fill=(170, 170, 176, 255), width=max(1, int(0.7 * S)))
        if rnd.random() < 0.18:                                        # a fish still on, or its bones
            if rnd.random() < 0.5:
                d.polygon(sc([(ex, ey + 3), (ex + 12, ey + 1), (ex + 16, ey + 4), (ex + 12, ey + 7)]), fill=(150, 150, 140, 255), outline=OL)
                d.polygon(sc([(ex + 15, ey + 4), (ex + 20, ey), (ex + 20, ey + 8)]), fill=(130, 130, 122, 255), outline=OL)
            else:
                d.line(sc([(ex, ey + 4), (ex + 16, ey + 4)]), fill=(226, 220, 204, 255), width=max(1, int(0.8 * S)))
                for k in range(5): d.line(sc([(ex + 3 + k * 3, ey + 1), (ex + 3 + k * 3, ey + 7)]), fill=(226, 220, 204, 255), width=max(1, int(0.5 * S)))
    for k in range(rnd.randint(1, 2)):                                 # a flat float
        x, y = main[rnd.randrange(8, len(main) - 8)]
        d.ellipse(sc([(x - 5, y - 4), (x + 5, y + 4)]), fill=(214, 120, 50, 255), outline=OL)
        d.ellipse(sc([(x - 3, y - 3), (x, y - 1)]), fill=(240, 170, 110, 255))
    drop_shadow(im, lay, 70, 1, 1.5, 1.0)
    return im


for i, L in enumerate('ABC'):
    save(stars(5370 + i), 'BrisingidStars', 'BrisingidStars' + L)
    save(chains(5373 + i), 'AnchorChains', 'AnchorChains' + L)
    save(lines(5376 + i), 'DropLines', 'DropLines' + L)
print('ok')
