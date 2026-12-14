# Round 531 of the perfect cesspit: the drowned smithy's commons (PitPlaces24.cs, the end of SmithyLayout).
#   CharcoalClamp A/B/C  a charcoal burner's clamp: a low round turf mound, grass on it in patches, smoke holes round
#                        its sides with a thin blue smoke, a ring of blackened ground, a rake and a sieve by it
#   CowParsley A/B/C     a clump of cow parsley: hollow green stems, feathery leaves, flat white lace umbels
#   128x128 each, drawn at 4x and brought down.
#   python art_smithy531.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




TURF, TURFL, TURFD = (98, 108, 62, 255), (134, 146, 84, 255), (66, 70, 44, 255)
EARTH, EARTHD = (96, 74, 54, 255), (62, 46, 34, 255)


def clamp(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy, R = 62 + rnd.uniform(-4, 4), 62 + rnd.uniform(-4, 4), 30 + rnd.uniform(-2, 3)
    blurred_on(im, lambda d: d.ellipse(sc([(cx - R - 12, cy - R * 0.8 - 10), (cx + R + 12, cy + R * 0.8 + 12)]), fill=(30, 26, 24, 170)), 4, (30, 26, 24))   # the blackened ring
    lay = new(); d = ImageDraw.Draw(lay)
    rim = [(cx + math.cos(t / 36 * 6.283) * R * (1 + 0.04 * math.sin(t * 2.1)), cy + math.sin(t / 36 * 6.283) * R * 0.8 * (1 + 0.04 * math.sin(t * 2.1))) for t in range(36)]
    d.polygon(sc(rim), fill=EARTH, outline=OL)
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - R * 0.75, cy - R * 0.7), (cx + R * 0.45, cy + R * 0.3)]), fill=(140, 112, 84, 200))       # the mound's round top lit
    td.ellipse(sc([(cx - R * 0.2, cy + R * 0.1), (cx + R, cy + R * 0.8)]), fill=EARTHD[:3] + (200,))
    lay.alpha_composite(tone.filter(ImageFilter.GaussianBlur(5 * S)).crop((0, 0, W, W)))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(rim), fill=255)
    gr = new(); gd = ImageDraw.Draw(gr)
    for k in range(22):                                                                                    # turves laid over it
        a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, R * 0.8)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8
        w, h = rnd.uniform(12, 18), rnd.uniform(8, 12)
        gd.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=rnd.choice([TURF, TURFL, TURFD]), outline=TURFD)
        for j in range(6):
            gx, gy = x + rnd.uniform(-w / 2, w / 2), y + rnd.uniform(-h / 2, h / 2)
            gd.line(sc([(gx, gy), (gx + rnd.uniform(-1, 1), gy - 2)]), fill=TURFL, width=max(1, int(0.5 * S)))
    gr.putalpha(ImageChops.multiply(gr.split()[3], m))
    lay.alpha_composite(gr)
    d = ImageDraw.Draw(lay)
    holes = []
    for k in range(6):                                                                                     # smoke holes round its sides
        a = k * 6.283 / 6 + rnd.uniform(-0.2, 0.2)
        x, y = cx + math.cos(a) * R * 0.78, cy + math.sin(a) * R * 0.62
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=(20, 16, 14, 255))
        holes.append((x, y))
    drop_shadow(im, lay, 90, 1.5, 2, 1.2)
    sm = new(); smd = ImageDraw.Draw(sm)
    for x, y in holes[:4]:
        smd.ellipse(sc([(x - 3, y - 7), (x + 4, y + 1)]), fill=(150, 170, 200, 120))
    im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(2 * S)))
    t = new(); tdd = ImageDraw.Draw(t)
    rx = cx + R + 4                                                                                        # the rake, leant on it
    tdd.line(sc([(rx, cy - 20), (rx + 6, cy + 18)]), fill=OL, width=int(2.6 * S))
    tdd.line(sc([(rx, cy - 20), (rx + 6, cy + 18)]), fill=(150, 112, 70, 255), width=int(1.4 * S))
    tdd.line(sc([(rx + 1, cy + 18), (rx + 11, cy + 16)]), fill=OL, width=int(2 * S))
    for k in range(5): tdd.line(sc([(rx + 2 + k * 2.2, cy + 17.5), (rx + 2 + k * 2.2, cy + 21)]), fill=OL, width=int(0.8 * S))
    if seed % 2 == 0:                                                                                      # and a sieve
        sx, sy = cx - R - 2, cy + R * 0.6
        tdd.ellipse(sc([(sx - 8, sy - 5), (sx + 8, sy + 5)]), fill=(120, 92, 60, 255), outline=OL, width=int(1.2 * S))
        tdd.ellipse(sc([(sx - 6, sy - 3.6), (sx + 6, sy + 3.6)]), fill=(52, 44, 38, 255))
        for k in range(-5, 6, 2): tdd.line(sc([(sx + k, sy - 3.4), (sx + k, sy + 3.4)]), fill=(90, 84, 76, 255), width=max(1, int(0.4 * S)))
    drop_shadow(im, t, 80, 1, 1.4, 0.8)
    return im


def parsley(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-5, 5), 80
    blurred_on(im, lambda d: d.ellipse(sc([(cx - 30, cy - 6), (cx + 30, cy + 14)]), fill=(30, 40, 20, 110)), 3, (30, 40, 20))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(18):                                                                                    # the feathery leaves at the foot
        a = rnd.uniform(math.pi * 0.9, math.pi * 2.1); L = rnd.uniform(10, 20)
        x0, y0 = cx + rnd.uniform(-14, 14), cy + rnd.uniform(-2, 6)
        x1, y1 = x0 + math.cos(a) * L, y0 + math.sin(a) * L * 0.5
        d.line(sc([(x0, y0), (x1, y1)]), fill=(70, 110, 50, 255), width=int(0.8 * S))
        for j in range(5):
            t = (j + 1) / 6.0; px, py = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            for s in (-1, 1): d.line(sc([(px, py), (px + s * 2.2, py - 2.2)]), fill=(96, 140, 66, 255), width=max(1, int(0.6 * S)))
    heads = []
    for k in range(5 + seed % 3):                                                                          # the stems
        hx, hy = cx + rnd.uniform(-26, 26), cy - rnd.uniform(34, 58)
        pts = spline([(cx + rnd.uniform(-8, 8), cy + 2), ((cx + hx) / 2 + rnd.uniform(-4, 4), (cy + hy) / 2), (hx, hy)], 8)
        d.line(sc(pts), fill=OL, width=int(2.2 * S), joint='curve')
        d.line(sc(pts), fill=(104, 140, 70, 255), width=int(1.2 * S), joint='curve')
        heads.append((hx, hy))
    drop_shadow(im, lay, 70, 1, 1.4, 0.8)
    hl = new(); hd = ImageDraw.Draw(hl)
    for hx, hy in heads:                                                                                   # the white lace umbels
        r = rnd.uniform(8, 12)
        for j in range(9):
            a = j * 6.283 / 9
            ex, ey = hx + math.cos(a) * r * 0.7, hy + math.sin(a) * r * 0.35
            hd.line(sc([(hx, hy + 2), (ex, ey)]), fill=(90, 126, 60, 255), width=max(1, int(0.5 * S)))
            for q in range(7):
                fx, fy = ex + rnd.uniform(-2.6, 2.6), ey + rnd.uniform(-1.6, 1.2)
                hd.ellipse(sc([(fx - 0.9, fy - 0.9), (fx + 0.9, fy + 0.9)]), fill=(246, 246, 236, 255))
    drop_shadow(im, hl, 60, 0.8, 1.0, 0.6)
    return im


for i, L in enumerate('ABC'):
    save(clamp(5310 + i), 'CharcoalClamp', 'CharcoalClamp' + L)
    save(parsley(5313 + i), 'CowParsley', 'CowParsley' + L)
print('ok')
