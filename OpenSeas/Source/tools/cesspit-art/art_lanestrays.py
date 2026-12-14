# Round 388 of the perfect cesspit: strays on the drowned bowling alley's lanes (Graphic_Random, 128x128).
#   LaneStrays/LaneStrays{A,B,C}.png  what was left lying on the long maple when the water came:
#     A  a house ball stopped dead halfway down the lane, a pale scuffed track behind it where it slid
#     B  pins knocked clean off the deck and rolled back up the lane, one snapped at the neck
#     C  a ball sunk into the boards where they swelled and buckled round it, splinters lifted
#   python art_lanestrays.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S


def save(im, name):
    folder = os.path.join(ROOT, 'LaneStrays')
    os.makedirs(folder, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(folder, 'LaneStrays' + name + '.png'))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    fn(ImageDraw.Draw(lay))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse([(cx - rx + 2) * S, (cy - ry + 3) * S, (cx + rx + 3) * S, (cy + ry + 4) * S], fill=(30, 22, 14, a)), 2)


def ball(im, cx, cy, r, col, seed, swirl=True, holes=True, sunk=0.0):
    rnd = random.Random(seed)
    px = im.load()
    hi = lerp(col, (255, 255, 255), 0.55)
    lo = lerp(col, (0, 0, 0), 0.6)
    sw = lerp(col, (255, 255, 255), 0.25)
    ph = rnd.uniform(0, 6.28)
    for y in range(int((cy - r) * S), int((cy + r) * S) + 1):
        for x in range(int((cx - r) * S), int((cx + r) * S) + 1):
            dx = (x / S - cx) / r
            dy = (y / S - cy) / r
            q = dx * dx + dy * dy
            if q > 1: continue
            if sunk > 0 and dy > 1 - sunk * 2: continue        # the lower part lost in the boards
            z = math.sqrt(1 - q)
            lit = -dx * 0.45 - dy * 0.55 + z * 0.7
            c = lerp(lo, col, lit + 0.35)
            if swirl:
                s = math.sin(dx * 5.2 + math.sin(dy * 4.1 + ph) * 2.2 + ph)
                if s > 0.55: c = lerp(c, sw, (s - 0.55) * 1.6 * (0.4 + lit))
            c = lerp(c, hi, (lit - 0.82) * 4)
            a = 255 if q < 0.92 else int(255 * (1 - q) / 0.08)
            px[x, y] = c + (a,)
    d = ImageDraw.Draw(im)
    if holes:
        ang = rnd.uniform(-0.6, 0.2)
        hx, hy = cx - r * 0.18, cy - r * 0.22
        for k, (ox, oy, hr) in enumerate([(-0.22, 0.0, 0.11), (0.22, 0.0, 0.11), (0.0, 0.42, 0.13)]):
            rx = ox * math.cos(ang) - oy * math.sin(ang)
            ry = ox * math.sin(ang) + oy * math.cos(ang)
            x0, y0, rr = hx + rx * r, hy + ry * r, hr * r
            d.ellipse([(x0 - rr) * S, (y0 - rr * 0.85) * S, (x0 + rr) * S, (y0 + rr * 0.85) * S], fill=lerp(lo, (0, 0, 0), 0.5) + (255,))
            d.ellipse([(x0 - rr) * S, (y0 - rr * 0.85 + rr * 0.5) * S, (x0 + rr) * S, (y0 + rr * 0.85) * S], fill=lerp(col, (0, 0, 0), 0.25) + (255,))
    # a speck of silt settled on the top of it
    for k in range(int(r * 0.4)):
        a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, r * 0.8)
        x0, y0 = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.7 - r * 0.25
        d.ellipse([(x0 - 0.5) * S, (y0 - 0.5) * S, (x0 + 0.5) * S, (y0 + 0.5) * S], fill=(196, 180, 150, 120))


def pin(im, cx, cy, length, ang, seed, broken=False, tmin=0.0):
    # a pin lying on its side: a profile along its axis, drawn as stacked discs
    rnd = random.Random(seed)
    px = im.load()
    ca, sa = math.cos(ang), math.sin(ang)

    def prof(t):          # t 0 = base, 1 = head
        if t < 0.08: return 0.22 + t * 1.3
        if t < 0.38: return 0.32 + math.sin((t - 0.08) / 0.3 * math.pi / 2) * 0.03
        if t < 0.62: return 0.35 - (t - 0.38) / 0.24 * 0.2
        if t < 0.70: return 0.15
        if t < 0.95: return 0.15 + math.sin((t - 0.70) / 0.25 * math.pi) * 0.09
        return 0.2 * max(0.0, 1 - (t - 0.95) / 0.05)

    tmax = 0.66 if broken else 1.0
    span = length
    rad = span * 0.32
    for y in range(int((cy - span) * S), int((cy + span) * S) + 1):
        for x in range(int((cx - span) * S), int((cx + span) * S) + 1):
            ux, uy = x / S - cx, y / S - cy
            along = ux * ca + uy * sa
            across = -ux * sa + uy * ca
            t = along / span + 0.5
            if t < tmin or t > tmax: continue
            w = prof(t) * span * 0.62
            if w <= 0 or abs(across) > w: continue
            v = across / w
            z = math.sqrt(max(0.0, 1 - v * v))
            lit = -v * 0.5 + z * 0.6
            c = lerp((150, 140, 124), (238, 232, 214), lit + 0.2)
            if 0.555 < t < 0.585 or 0.605 < t < 0.635: c = lerp(c, (180, 40, 36), 0.85)        # the two red neck stripes
            if (broken and t > tmax - 0.03) or (tmin > 0 and t < tmin + 0.03): c = lerp(c, (214, 190, 150), 0.7)   # the raw wood of the snap
            px[x, y] = c + (255,)
    # a few scuffs
    d = ImageDraw.Draw(im)
    for k in range(4):
        t = rnd.uniform(0.15, min(tmax, 0.9)) - 0.5
        x0, y0 = cx + ca * t * span, cy + sa * t * span
        d.line([(x0 - 1) * S, y0 * S, (x0 + 1.4) * S, (y0 + 0.4) * S], fill=(120, 110, 96, 150), width=S)


def snapped_head(im, cx, cy, s, ang, seed):
    pin(im, cx, cy, s, ang, seed)


def track(im, x, y0, y1, w):
    # the pale scuff the ball left sliding, and a few drag lines
    def f(d):
        d.rectangle([(x - w) * S, y0 * S, (x + w) * S, y1 * S], fill=(236, 220, 186, 70))
    blurred(im, f, 1.5)
    d = ImageDraw.Draw(im)
    rnd = random.Random(int(x * 10 + y0))
    for k in range(5):
        xx = x + rnd.uniform(-w * 0.8, w * 0.8)
        d.line([xx * S, (y0 + rnd.uniform(0, 6)) * S, xx * S, (y1 - rnd.uniform(0, 4)) * S], fill=(250, 238, 210, 60), width=S)


def silt(im, cx, cy, r, n, seed):
    rnd = random.Random(seed)
    d = ImageDraw.Draw(im)
    for k in range(n):
        a = rnd.uniform(0, 6.28); rr = r * math.sqrt(rnd.random())
        x0, y0 = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        s = rnd.uniform(0.4, 1.1)
        d.ellipse([(x0 - s) * S, (y0 - s) * S, (x0 + s) * S, (y0 + s) * S], fill=(120, 104, 80, rnd.randint(60, 130)))


def bubbles(im, cx, cy, n, seed):
    rnd = random.Random(seed)
    d = ImageDraw.Draw(im)
    for k in range(n):
        x0, y0 = cx + rnd.uniform(-6, 6), cy - rnd.uniform(4, 26)
        r = rnd.uniform(0.8, 2.2)
        d.ellipse([(x0 - r) * S, (y0 - r) * S, (x0 + r) * S, (y0 + r) * S], outline=(220, 240, 245, 150), width=S)
        d.ellipse([(x0 - r * 0.4) * S, (y0 - r * 0.6) * S, (x0 - r * 0.05) * S, (y0 - r * 0.25) * S], fill=(255, 255, 255, 170))


def boards_buckled(im, cx, cy, r, seed):
    # the swollen boards bowed apart round the sunk ball: the seams bending out round it, gaps opened dark
    # between them, the board edges lifted and catching the light, a few splinters standing up
    rnd = random.Random(seed)
    blurred(im, lambda d: d.ellipse([(cx - r * 2.2) * S, (cy - r * 2.0) * S, (cx + r * 2.2) * S, (cy + r * 2.2) * S], fill=(60, 42, 22, 70)), 5)
    d = ImageDraw.Draw(im)
    bw = 7.0
    for k in range(-4, 5):
        if k == 0: continue
        pts = []
        for yi in range(0, 129, 2):
            dy = (yi - cy) / (r * 1.5)
            push = math.exp(-dy * dy) * (r * 1.05) * max(0.0, 1 - abs(k) * bw / (r * 3.6))
            x = cx + k * bw - 3.5 * (1 if k > 0 else -1) + (push if k > 0 else -push)
            pts.append((x, yi, math.exp(-dy * dy)))
        for (x0, y0, w0), (x1, y1, w1) in zip(pts, pts[1:]):
            gap = 0.5 + w0 * 2.4 * max(0.0, 1 - abs(k) * bw / (r * 3.6))
            a = int(40 + w0 * 200)
            if a < 50: continue
            d.line([x0 * S, y0 * S, x1 * S, y1 * S], fill=(34, 22, 12, a), width=max(1, int(gap * S)))
            side = 1 if k > 0 else -1
            d.line([(x0 + side * (gap * 0.5 + 0.6)) * S, y0 * S, (x1 + side * (gap * 0.5 + 0.6)) * S, y1 * S],
                   fill=(246, 222, 172, int(a * 0.8)), width=S)
    for k in range(6):
        a = rnd.uniform(0, 6.28); rr = rnd.uniform(r * 1.05, r * 1.7)
        x0, y0 = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        l = rnd.uniform(3, 6); b = -math.pi / 2 + rnd.uniform(-0.6, 0.6)
        d.line([x0 * S, y0 * S, (x0 + math.cos(b) * l * 0.4) * S, (y0 + math.sin(b) * l) * S], fill=(232, 200, 150, 235), width=S)
        d.line([(x0 + 0.6) * S, y0 * S, (x0 + 0.6 + math.cos(b) * l * 0.4) * S, (y0 + math.sin(b) * l) * S], fill=(120, 84, 44, 200), width=max(1, S // 2))


def var_a():
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    cx, cy, r = 64, 74, 15
    track(im, cx, 4, cy, r * 0.75)
    silt(im, cx, cy + 8, 22, 40, 1)
    shadow(im, cx, cy + 4, r, r * 0.5, 130)
    ball(im, cx, cy, r, (38, 64, 150), 11)
    bubbles(im, cx + 4, cy - r, 4, 2)
    return im


def var_b():
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    silt(im, 64, 64, 40, 50, 3)
    for (x, y, l, a, br, s) in [(46, 42, 46, 1.05, False, 4), (80, 76, 46, 2.5, True, 5), (60, 96, 40, -0.25, False, 6)]:
        shadow(im, x, y + 2, l * 0.42, 6, 100)
    pin(im, 46, 42, 46, 1.05, 4)
    pin(im, 80, 76, 46, 2.5, 5, broken=True)
    pin(im, 60, 96, 40, -0.25, 6)
    # the snapped-off head lying further on
    pin(im, 92, 40, 46, 0.6 + math.pi, 7, tmin=0.64)
    shadow(im, 88, 38, 6, 4, 60)
    return im


def var_c():
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    cx, cy, r = 64, 64, 16
    boards_buckled(im, cx, cy, r, 8)
    # the hollow it has sunk into
    blurred(im, lambda d: d.ellipse([(cx - r * 1.12) * S, (cy - r * 0.9) * S, (cx + r * 1.12) * S, (cy + r * 1.05) * S], fill=(26, 18, 10, 230)), 1.5)
    ball(im, cx, cy - 2, r, (120, 30, 36), 21, sunk=0.32)
    # silt drifted in against the sunk side
    def f(d):
        d.ellipse([(cx - r * 1.0) * S, (cy + r * 0.3) * S, (cx + r * 1.0) * S, (cy + r * 0.85) * S], fill=(150, 128, 92, 170))
    blurred(im, f, 1)
    silt(im, cx, cy + r * 0.6, r, 30, 9)
    return im


save(var_a(), 'A')
save(var_b(), 'B')
save(var_c(), 'C')
