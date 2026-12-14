# Round 510 of the perfect cesspit: the drowned garden's quarters (PitPlacesF.cs, the end of GardenLayout).
#   DrownedRoses A/B/C  the parterre's roses gone to sea: black woody stems furred with weed, long pale thorns, and a
#                       rose-red anemone opened at the end of each stem where the rose was; a little label on a stake
#   SeaCabbages A/B/C   the kitchen garden's cabbages grown on into great frilled rosettes of sea lettuce, see-through
#                       green, the old cabbage-heart a fist in the middle, a snail asleep in a fold
#   WildTussocks A/B/C  the wilderness let grow: a hummock of long fine blades all leaning one way, gold at the tips,
#                       little starry white and blue flowers down among them
#   128x128 each, drawn at 4x and brought down.
#   python art_garden510.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def roses(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    bx, by = 64 + random.uniform(-6, 6), 70 + random.uniform(-6, 6)
    n = random.randint(5, 7)
    tips = []
    for k in range(n):
        a = -math.pi / 2 + (k - (n - 1) / 2.0) * 0.55 + random.uniform(-0.15, 0.15)
        L = random.uniform(30, 44)
        pts = [(bx, by)]
        x, y = bx, by
        for i in range(5):
            a += random.uniform(-0.25, 0.25)
            x += math.cos(a) * L / 5; y += math.sin(a) * L / 5 * 0.9
            pts.append((x, y))
        sp = spline(pts, 6)
        d.line(sc(sp), fill=OL, width=int(3.6 * S)); d.line(sc(sp), fill=(52, 44, 40, 255), width=int(2.2 * S))
        d.line(sc(sp), fill=(70, 96, 60, 140), width=int(0.8 * S))                                              # the weed fur
        for i in range(3, len(sp) - 3, 4):                                                                       # the thorns, long and pale
            x0, y0 = sp[i]; x1, y1 = sp[i + 1]
            ta = math.atan2(y1 - y0, x1 - x0) + random.choice((1, -1)) * 1.1
            d.line(sc([(x0, y0), (x0 + math.cos(ta) * 3.5, y0 + math.sin(ta) * 3.5)]), fill=(230, 222, 200, 255), width=int(0.9 * S))
        tips.append(sp[-1])
    for x, y in tips:                                                                                            # the anemones where the roses were
        r = random.uniform(5.5, 7.5)
        for j in range(16):
            ang = j * 6.283 / 16 + random.uniform(-0.1, 0.1)
            d.line(sc([(x, y), (x + math.cos(ang) * r, y + math.sin(ang) * r * 0.85)]), fill=OL, width=int(2.6 * S))
        for j in range(16):
            ang = j * 6.283 / 16 + random.uniform(-0.1, 0.1)
            d.line(sc([(x, y), (x + math.cos(ang) * (r - 0.6), y + math.sin(ang) * (r - 0.6) * 0.85)]), fill=(214, 56, 72, 255), width=int(1.5 * S))
            d.ellipse(sc([(x + math.cos(ang) * (r - 0.6) - 0.7, y + math.sin(ang) * (r - 0.6) * 0.85 - 0.7), (x + math.cos(ang) * (r - 0.6) + 0.7, y + math.sin(ang) * (r - 0.6) * 0.85 + 0.7)]), fill=(250, 150, 160, 255))
        d.ellipse(sc([(x - r * 0.42, y - r * 0.36), (x + r * 0.42, y + r * 0.36)]), fill=(150, 30, 46, 255), outline=OL, width=int(0.7 * S))
        d.ellipse(sc([(x - r * 0.18, y - r * 0.15), (x + r * 0.18, y + r * 0.15)]), fill=(60, 14, 24, 255))
    # the label on its stake
    lx, ly = bx + random.choice((-14, 14)), by + 6
    d.line(sc([(lx, ly), (lx, ly + 8)]), fill=OL, width=int(2.2 * S)); d.line(sc([(lx, ly), (lx, ly + 8)]), fill=(150, 120, 80, 255), width=int(1.1 * S))
    d.rectangle(sc([(lx - 5, ly - 4), (lx + 5, ly + 1)]), fill=(210, 200, 176, 255), outline=OL, width=int(0.8 * S))
    d.line(sc([(lx - 3, ly - 1.5), (lx + 2, ly - 1.5)]), fill=(150, 140, 120, 255), width=int(0.6 * S))
    d.ellipse(sc([(bx - 4, by - 2), (bx + 4, by + 3)]), fill=(52, 44, 40, 255), outline=OL, width=int(0.8 * S))   # the crown
    drop_shadow(im, lay, a=80, dx=1.4, dy=1.6, blur=1.3)
    return im


def cabbages(seed):
    random.seed(seed)
    im = new(); lay = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    R = random.uniform(36, 44)
    rings = 4
    for ring in range(rings, 0, -1):                                                                             # outer leaves first
        rr = R * ring / rings
        nleaf = 5 + ring * 2
        a0 = random.uniform(0, 6.28)
        for k in range(nleaf):
            a = a0 + k * 6.283 / nleaf
            lx, ly = cx + math.cos(a) * rr * 0.55, cy + math.sin(a) * rr * 0.5
            pts = []
            for j in range(36):
                u = j / 35.0 * 6.283
                frill = 1 + 0.09 * math.sin(u * 9 + k)
                px = math.cos(u) * rr * 0.5 * frill; py = math.sin(u) * rr * 0.32 * frill
                pts.append((lx + px * math.cos(a) - py * math.sin(a), ly + (px * math.sin(a) + py * math.cos(a)) * 0.9))
            g = new(); gd = ImageDraw.Draw(g)
            col = lerp((96, 160, 80), (150, 200, 110), ring / float(rings))
            gd.polygon(sc(pts), fill=col + (190,), outline=(40, 70, 34, 255))
            gd.line(sc([(lx, ly), (cx + (lx - cx) * 1.7, cy + (ly - cy) * 1.7)]), fill=(200, 230, 170, 150), width=int(0.8 * S))   # the midrib
            lay.alpha_composite(g)
    d = ImageDraw.Draw(lay)
    d.ellipse(sc([(cx - 8, cy - 7), (cx + 8, cy + 7)]), fill=(170, 210, 130, 255), outline=(40, 70, 34, 255), width=int(0.9 * S))   # the old heart
    d.arc(sc([(cx - 6, cy - 5), (cx + 4, cy + 5)]), 200, 340, fill=(110, 160, 90, 255), width=int(0.9 * S))
    d.arc(sc([(cx - 3, cy - 6), (cx + 7, cy + 4)]), 20, 160, fill=(110, 160, 90, 255), width=int(0.9 * S))
    # a snail asleep in a fold
    a = random.uniform(0, 6.28); sx, sy = cx + math.cos(a) * R * 0.45, cy + math.sin(a) * R * 0.4
    d.ellipse(sc([(sx - 2.5, sy - 1), (sx + 5, sy + 2)]), fill=(190, 170, 140, 255), outline=OL, width=int(0.6 * S))
    d.ellipse(sc([(sx - 3, sy - 3.5), (sx + 2, sy + 1.5)]), fill=(170, 110, 60, 255), outline=OL, width=int(0.7 * S))
    d.arc(sc([(sx - 2, sy - 2.5), (sx + 1, sy + 0.5)]), 0, 270, fill=(110, 66, 34, 255), width=int(0.5 * S))
    drop_shadow(im, lay, a=70, dx=1.2, dy=1.4, blur=1.4)
    return im


def tussocks(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    lean = random.uniform(-0.5, 0.5)
    bases = [(64 + random.uniform(-16, 16), 72 + random.uniform(-10, 10)) for _ in range(random.randint(2, 3))]
    blades = []
    for bx, by in bases:
        for k in range(60):
            a = -math.pi / 2 + lean + random.gauss(0, 0.45)
            L = random.uniform(20, 36)
            x0, y0 = bx + random.uniform(-6, 6), by + random.uniform(-3, 3)
            mid = (x0 + math.cos(a) * L * 0.5, y0 + math.sin(a) * L * 0.5)
            tip = (x0 + math.cos(a + lean * 0.6) * L + lean * 6, y0 + math.sin(a + lean * 0.6) * L * 0.8)
            blades.append((x0, y0, mid, tip))
    blades.sort(key=lambda b: b[1])
    for x0, y0, mid, tip in blades:
        sp = spline([(x0, y0), mid, tip], 6)
        d.line(sc(sp), fill=(40, 50, 26, 255), width=int(1.8 * S))
        d.line(sc(sp[:-4]), fill=lerp((84, 120, 52), (130, 160, 70), random.random()) + (255,), width=int(1.0 * S))
        d.line(sc(sp[-5:]), fill=(220, 190, 90, 255), width=int(0.9 * S))                                       # gold at the tips
    for bx, by in bases:                                                                                          # the little starry flowers
        for k in range(random.randint(3, 6)):
            x, y = bx + random.uniform(-9, 9), by + random.uniform(-6, 4)
            col = random.choice(((250, 250, 245), (130, 160, 240)))
            for j in range(5):
                ang = j * 1.2566
                d.ellipse(sc([(x + math.cos(ang) * 1.3 - 0.9, y + math.sin(ang) * 1.3 - 0.9), (x + math.cos(ang) * 1.3 + 0.9, y + math.sin(ang) * 1.3 + 0.9)]), fill=col + (255,))
            d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(240, 200, 70, 255))
    drop_shadow(im, lay, a=75, dx=1.3, dy=1.5, blur=1.3)
    return im


for n, sd in zip('ABC', (5101, 5102, 5103)):
    save(roses(sd), 'DrownedRoses', 'DrownedRoses' + n)
    save(cabbages(sd + 10), 'SeaCabbages', 'SeaCabbages' + n)
    save(tussocks(sd + 20), 'WildTussocks', 'WildTussocks' + n)
print('ok')
