# Round 539 (14 Dec): the bone choir's listeners' candles, jawbones and whale skulls (PitPlacesF.cs, BoneLayout).
#   python art_bone539.py <OpenSeas Textures>/Cesspit/Features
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




IVORY = (234, 226, 202, 255)
BONE_D = (184, 170, 138, 255)
SAND = (214, 204, 178, 255)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in pts]


def candles(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rnd.uniform(-4, 4), 64 + rnd.uniform(-4, 4)
    R = rnd.uniform(30, 38)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - R * 0.7, cy - R * 0.55), (cx + R * 0.7, cy + R * 0.55)]), fill=(150, 136, 110, 60)), 5)   # where they sat
    n = rnd.randint(9, 13)
    a0 = rnd.uniform(0, 6.3)
    for k in range(n):
        if rnd.random() < 0.1: continue                                # one fallen over or gone
        a = a0 + k * 2 * math.pi / n + rnd.uniform(-0.08, 0.08)
        x, y = cx + math.cos(a) * R, cy + math.sin(a) * R * 0.8
        r = rnd.uniform(2.6, 3.6)
        d.ellipse(sc([(x - r * 1.9, y - r * 1.5), (x + r * 1.9, y + r * 1.6)]), fill=(240, 236, 222, 200))         # its drip puddle
        d.ellipse(sc([(x - r, y - r * 0.8 - 2.2), (x + r, y + r * 0.8)]), fill=(246, 240, 222, 255), outline=OL)  # the stub
        d.ellipse(sc([(x - r * 0.75, y - r * 0.6 - 2.2), (x + r * 0.75, y + r * 0.45 - 2.2)]), fill=(226, 216, 190, 255))
        d.line(sc([(x, y - 2.4), (x + 0.4, y - 4.0)]), fill=(30, 26, 22, 255), width=max(1, int(0.8 * S)))       # the wick
    for k in range(rnd.randint(2, 4)):                                 # coins pressed into the sand inside the ring
        a = rnd.uniform(0, 2 * math.pi); rr = R * rnd.uniform(0.1, 0.55)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
        col = rnd.choice([(212, 176, 80, 255), (196, 198, 204, 255)])
        d.ellipse(sc([(x - 2.6, y - 2.0), (x + 2.6, y + 2.0)]), fill=col, outline=OL)
        d.arc(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), 200, 320, fill=(255, 250, 230, 255), width=max(1, int(0.5 * S)))
    drop_shadow(im, lay, 60, 0.8, 1.2, 0.8)
    return im


def jaw(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    a = rnd.uniform(0, 2 * math.pi)
    cx, cy = 64, 64
    L, open_ = rnd.uniform(62, 70), rnd.uniform(0.5, 0.62)
    # the two rami joined at the chin, a long narrow U, the joints at the open end turned up
    def ramus(side):
        pts = []
        for i in range(13):
            t = i / 12
            x = -L / 2 + L * t
            y = side * (3 + L * open_ * (1 - t) ** 1.15 * 0.55)
            pts.append((x, y))
        return pts
    shadow(im, cx + 2, cy + 3, 30, 18, 55)
    for side in (-1, 1):
        sp = ramus(side)
        outer = [(x, y + side * (9.0 - 3.0 * (i / 12))) for i, (x, y) in enumerate(sp)]
        inner = [(x, y - side * 1.5) for x, y in sp]
        poly = rot(outer + inner[::-1], cx, cy, a)
        d.polygon(sc(poly), fill=IVORY, outline=OL)
        knob = rot([(-L / 2 - 3, sp[0][1] + side * 6)], cx, cy, a)[0]          # the joint at the back, a rounded knob
        d.ellipse(sc([(knob[0] - 6, knob[1] - 6), (knob[0] + 6, knob[1] + 6)]), fill=IVORY, outline=OL)
        for i in range(2, 12):                                         # the teeth along the inside edge, worn flat
            x, y = sp[i]
            tp = rot([(x, y - side * 1.2)], cx, cy, a)[0]
            r = 2.6 - 0.8 * (i / 12)
            d.ellipse(sc([(tp[0] - r, tp[1] - r), (tp[0] + r, tp[1] + r)]), fill=(250, 246, 230, 255), outline=(120, 108, 84, 255))
        shade = rot([(x, y + side * 5.5) for x, y in sp[1:11]], cx, cy, a)
        d.line(sc(shade), fill=BONE_D, width=max(1, int(1.1 * S)))
    chin = rot([(L / 2 + 1, 0)], cx, cy, a)[0]
    d.ellipse(sc([(chin[0] - 7, chin[1] - 8), (chin[0] + 6, chin[1] + 8)]), fill=IVORY, outline=OL)
    im.alpha_composite(lay)
    # sand drifted over parts of it
    spots = []
    for k in range(rnd.randint(2, 3)):
        t = rnd.uniform(-0.35, 0.35)
        spots.append(rot([(L * t, rnd.choice([-1, 1]) * L * open_ * 0.3)], cx, cy, a)[0])
    blurred_on(im, lambda sd: [sd.ellipse(sc([(p[0] - 8, p[1] - 5), (p[0] + 8, p[1] + 5)]), fill=SAND) for p in spots], 1.4, SAND[:3])
    return im


def skull(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    a = rnd.uniform(0, 2 * math.pi)
    cx, cy = 64, 64
    shadow(im, cx + 6, cy + 3, 38, 26, 60)
    # from above: a round braincase with the eye sockets notched in its sides, and a long tapering rostrum
    shape = []
    for i in range(33):                                                # the braincase: the back two thirds of an ellipse
        t = math.radians(70 + 220 * i / 32)
        shape.append((-6 + 22 * math.cos(t), 24 * math.sin(t)))
    beak = [(-2, 20), (12, 15), (30, 9), (48, 2.5), (52, 0), (48, -2.5), (30, -9), (12, -15), (-2, -20)]
    shape = shape[::-1]
    shape = [(x, -y) for x, y in shape]
    full = beak[:5] + beak[5:]
    d.polygon(sc(rot(shape + beak[::-1][:0] + beak, cx, cy, a)), fill=IVORY, outline=OL)
    for sgn in (-1, 1):                                                # the knobs at the back where it sat on the neck
        k = rot([(-27, sgn * 6)], cx, cy, a)[0]
        d.ellipse(sc([(k[0] - 4, k[1] - 4), (k[0] + 4, k[1] + 4)]), fill=IVORY, outline=OL)
    for s in (-1, 1):                                                  # the orbits and the cheek ridges
        o = rot([(2, s * 19)], cx, cy, a)[0]
        d.ellipse(sc([(o[0] - 5, o[1] - 5), (o[0] + 5, o[1] + 5)]), fill=(70, 62, 52, 255), outline=OL)
        ridge = rot([(-14, s * 12), (4, s * 15), (30, s * 8)], cx, cy, a)
        d.line(sc(ridge), fill=BONE_D, width=int(1.3 * S))
    for s in (-1, 1):                                                  # the blowholes
        b = rot([(-8, s * 3.2)], cx, cy, a)[0]
        d.ellipse(sc([(b[0] - 2.4, b[1] - 3.4), (b[0] + 2.4, b[1] + 3.4)]), fill=(60, 52, 44, 255))
    mid = rot([(-22, 0), (48, 0)], cx, cy, a)
    d.line(sc(mid), fill=BONE_D, width=max(1, int(0.9 * S)))
    for k in range(rnd.randint(5, 8)):                                 # cracks and pits
        p = rot([(rnd.uniform(-20, 36), rnd.uniform(-10, 10))], cx, cy, a)[0]
        d.ellipse(sc([(p[0] - 1, p[1] - 1), (p[0] + 1, p[1] + 1)]), fill=BONE_D)
    im.alpha_composite(lay)
    # half sunk: drifts of sand over its edges
    spots = []
    for k in range(rnd.randint(3, 5)):
        p = rot([(rnd.uniform(-30, 40), rnd.choice([-1, 1]) * rnd.uniform(14, 24))], cx, cy, a)[0]
        spots.append((p, rnd.uniform(7, 11)))
    blurred_on(im, lambda sd: [sd.ellipse(sc([(p[0] - r, p[1] - r * 0.7), (p[0] + r, p[1] + r * 0.7)]), fill=SAND) for p, r in spots], 1.8, SAND[:3])
    return im


for i, L in enumerate('ABC'):
    save(candles(5390 + i), 'ListenersCandles', 'ListenersCandles' + L)
    save(jaw(5393 + i), 'Jawbones', 'Jawbones' + L)
    save(skull(5396 + i), 'WhaleSkulls', 'WhaleSkulls' + L)
print('ok')
