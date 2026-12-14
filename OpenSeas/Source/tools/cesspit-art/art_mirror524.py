# Round 524 of the perfect cesspit: the mirror's ripples (PitPlacesH.cs, the end of MirrorLayout).
#   VigilCandles A/B/C     a cluster of candle stubs burned down to nubs in pools of their own wax, black wicks, drips
#   FacedownMirrors A/B/C  hand mirrors laid face down: silver backs chased with a scroll, tortoiseshell, a bone handle
#   128x128 each, drawn at 4x and brought down.
#   python art_mirror524.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]



def stub(im, x, y, h, r, col, rnd):
    lay = new(); d = ImageDraw.Draw(lay)
    # the pool of wax it stands in, lumpy
    pts = []
    pr = r * rnd.uniform(1.7, 2.3)
    for k in range(14):
        a = k / 14 * 6.283
        rr = pr * rnd.uniform(0.75, 1.15)
        pts.append((x + math.cos(a) * rr, y + 2 + math.sin(a) * rr * 0.6))
    pool = lerp(col, (255, 250, 236), 0.25)
    d.polygon(sc(spline(pts + pts[:1], 4)), fill=pool + (255,), outline=lerp(col, (90, 80, 60), 0.5) + (255,))
    # the body, a short cylinder seen from above and in front
    body = lerp(col, (120, 104, 80), 0.18)
    d.rectangle(sc([(x - r, y - h), (x + r, y)]), fill=body + (255,))
    d.ellipse(sc([(x - r, y - r * 0.5), (x + r, y + r * 0.5)]), fill=body + (255,))
    d.line(sc([(x - r, y - h), (x - r, y)]), fill=OL, width=int(0.7 * S))
    d.line(sc([(x + r, y - h), (x + r, y)]), fill=OL, width=int(0.7 * S))
    d.arc(sc([(x - r, y - r * 0.5), (x + r, y + r * 0.5)]), 0, 180, fill=OL, width=int(0.7 * S))
    # the light side
    d.rectangle(sc([(x - r + 0.8, y - h + 1), (x - r + 2, y - 1)]), fill=lerp(col, (255, 255, 250), 0.5) + (255,))
    # the top, cupped, a rim melted ragged
    top = lerp(col, (255, 252, 240), 0.35)
    d.ellipse(sc([(x - r, y - h - r * 0.5), (x + r, y - h + r * 0.5)]), fill=top + (255,), outline=OL)
    d.ellipse(sc([(x - r * 0.6, y - h - r * 0.28), (x + r * 0.6, y - h + r * 0.28)]), fill=lerp(col, (200, 180, 140), 0.3) + (255,))
    # drips down the front
    for k in range(rnd.randint(1, 3)):
        dx = rnd.uniform(-r * 0.7, r * 0.7); dl = rnd.uniform(h * 0.3, h * 0.9)
        d.line(sc([(x + dx, y - h + r * 0.3), (x + dx, y - h + dl)]), fill=top + (255,), width=int(1.2 * S))
        d.ellipse(sc([(x + dx - 0.8, y - h + dl - 0.8), (x + dx + 0.8, y - h + dl + 0.8)]), fill=top + (255,))
    # the wick, black, bent
    wa = rnd.uniform(-0.6, 0.6)
    d.line(sc([(x, y - h), (x + math.sin(wa) * 2.5, y - h - 3)]), fill=(20, 16, 14, 255), width=int(0.9 * S))
    drop_shadow(im, lay, a=80, dx=1.2, dy=1.4, blur=0.8)


def candles(seed):
    rnd = random.Random(seed)
    im = new()
    cols = [(236, 226, 200), (228, 214, 178), (244, 238, 222), (196, 170, 120)]
    n = 3 + seed % 3
    spots = []
    for k in range(n * 8):
        if len(spots) >= n: break
        x, y = 64 + rnd.uniform(-26, 26), 70 + rnd.uniform(-22, 22)
        if all((x - a) ** 2 + (y - b) ** 2 > 15 ** 2 for a, b in spots): spots.append((x, y))
    spots.sort(key=lambda p: p[1])
    for x, y in spots:
        r = rnd.uniform(4.5, 7)
        stub(im, x, y, rnd.uniform(4, 13), r, rnd.choice(cols), rnd)
    # one knocked over and rolled
    if seed % 2 == 0:
        lay = new(); d = ImageDraw.Draw(lay)
        x, y, a = 64 + rnd.uniform(-30, 30), 104 + rnd.uniform(-4, 6), rnd.uniform(-0.4, 0.4)
        c = (232, 222, 196)
        d.polygon(sc(rot([(x - 9, y - 3), (x + 9, y - 3), (x + 9, y + 3), (x - 9, y + 3)], x, y, a)), fill=c + (255,), outline=OL)
        e = rot([(x + 9, y)], x, y, a)[0]
        d.ellipse(sc([(e[0] - 1.6, e[1] - 3), (e[0] + 1.6, e[1] + 3)]), fill=lerp(c, (255, 255, 245), 0.4) + (255,), outline=OL)
        w = rot([(x - 9, y), (x - 12, y - 1)], x, y, a)
        d.line(sc(w), fill=(20, 16, 14, 255), width=int(0.9 * S))
        drop_shadow(im, lay, a=80, dx=1.2, dy=1.4, blur=0.8)
    return im


def hand_mirror(im, x, y, a, kind, rnd):
    lay = new(); d = ImageDraw.Draw(lay)
    rx, ry = 15, 19
    # the handle, out along the long axis
    hl = 24
    hand = [(x - 3, y + ry - 2), (x + 3, y + ry - 2), (x + 2.2, y + ry + hl), (x - 2.2, y + ry + hl)]
    hc = {0: (196, 198, 204), 1: (122, 70, 34), 2: (226, 214, 186)}[kind]
    d.polygon(sc(rot(hand, x, y, a)), fill=hc + (255,), outline=OL)
    d.ellipse(sc([(p[0] - 3.4, p[1] - 3.4) for p in rot([(x, y + ry + hl)], x, y, a)] + [(p[0] + 3.4, p[1] + 3.4) for p in rot([(x, y + ry + hl)], x, y, a)]), fill=hc + (255,), outline=OL)
    for t in (0.3, 0.55, 0.8):
        q = rot([(x - 2.6, y + ry + hl * t), (x + 2.6, y + ry + hl * t)], x, y, a)
        d.line(sc(q), fill=lerp(hc, (40, 30, 20), 0.35) + (255,), width=int(0.6 * S))
    # the back, an oval
    oval = [(x + math.cos(t / 40 * 6.283) * rx, y + math.sin(t / 40 * 6.283) * ry) for t in range(40)]
    if kind == 0:
        back, rim = (182, 186, 194), (220, 224, 230)
    elif kind == 1:
        back, rim = (142, 80, 32), (88, 50, 22)
    else:
        back, rim = (208, 196, 168), (236, 228, 206)
    d.polygon(sc(rot(oval, x, y, a)), fill=back + (255,), outline=OL)
    inner = [(x + math.cos(t / 40 * 6.283) * (rx - 2.5), y + math.sin(t / 40 * 6.283) * (ry - 2.5)) for t in range(40)]
    d.line(sc(rot(inner + inner[:1], x, y, a)), fill=rim + (255,), width=int(0.9 * S))
    if kind == 0:   # chased silver: a beaded rim and a scroll
        for t in range(0, 40, 2):
            q = rot([(x + math.cos(t / 40 * 6.283) * (rx - 1.2), y + math.sin(t / 40 * 6.283) * (ry - 1.2))], x, y, a)[0]
            d.ellipse(sc([(q[0] - 0.6, q[1] - 0.6), (q[0] + 0.6, q[1] + 0.6)]), fill=(240, 242, 246, 255))
        sc_pts = [(x - 7, y + 4), (x - 4, y - 6), (x, y - 1), (x + 4, y - 7), (x + 7, y + 3), (x + 2, y + 8), (x - 2, y + 5)]
        d.line(sc(rot(spline(sc_pts, 6), x, y, a)), fill=(120, 124, 132, 255), width=int(0.8 * S))
        d.line(sc(rot([(x - rx + 4, y - 6), (x - rx + 6, y - 12)], x, y, a)), fill=(250, 252, 255, 220), width=int(1.2 * S))
    elif kind == 1:  # tortoiseshell, mottled
        for k in range(14):
            px, py = x + rnd.uniform(-rx + 4, rx - 4), y + rnd.uniform(-ry + 4, ry - 4)
            if ((px - x) / rx) ** 2 + ((py - y) / ry) ** 2 > 0.6: continue
            q = rot([(px, py)], x, y, a)[0]; rr = rnd.uniform(1.5, 3.5)
            col = rnd.choice([(196, 128, 50), (58, 30, 14), (170, 100, 40)])
            d.ellipse(sc([(q[0] - rr, q[1] - rr * 0.7), (q[0] + rr, q[1] + rr * 0.7)]), fill=col + (255,))
    else:            # bone, a carved rose in the middle
        c = rot([(x, y)], x, y, a)[0]
        for k in range(5):
            aa = k / 5 * 6.283 + a
            px, py = c[0] + math.cos(aa) * 3.5, c[1] + math.sin(aa) * 3.5
            d.ellipse(sc([(px - 2.6, py - 2.6), (px + 2.6, py + 2.6)]), outline=(150, 136, 108, 255), width=int(0.6 * S))
        d.ellipse(sc([(c[0] - 1.6, c[1] - 1.6), (c[0] + 1.6, c[1] + 1.6)]), fill=(170, 154, 120, 255))
    # the rim of the glass showing as a bright thread at one edge, where it lies face down
    edge = [(x + math.cos(t / 40 * 6.283) * (rx + 0.6), y + math.sin(t / 40 * 6.283) * (ry + 0.6)) for t in range(22, 34)]
    d.line(sc(rot(edge, x, y, a)), fill=(236, 244, 250, 230), width=int(0.8 * S))
    drop_shadow(im, lay, a=90, dx=1.2, dy=1.8, blur=1)


def mirrors(seed):
    rnd = random.Random(seed)
    im = new()
    if seed % 3 == 1:
        hand_mirror(im, 46, 44, rnd.uniform(0.6, 1.1), (seed + 1) % 3, rnd)
        hand_mirror(im, 82, 70, rnd.uniform(-1.3, -0.8), seed % 3, rnd)
    else:
        hand_mirror(im, 62, 54, rnd.uniform(-0.9, 0.9), seed % 3, rnd)
    return im


for i, L in enumerate('ABC'):
    save(candles(5240 + i), 'VigilCandles', 'VigilCandles' + L)
    save(mirrors(5250 + i), 'FacedownMirrors', 'FacedownMirrors' + L)
