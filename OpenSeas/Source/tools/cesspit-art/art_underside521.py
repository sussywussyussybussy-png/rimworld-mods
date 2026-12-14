# Round 521 of the perfect cesspit: the underside of the surface (PitPlacesH.cs, the end of UndersideLayout).
#   WindSailors A/B/C   seen from below: a little fleet of by-the-wind sailors, blue oval floats with a ring of short
#                       dark blue tentacles round each and a clear sail standing up from it, catching the light
#   NetFloats A/B/C     glass fishing floats come loose from a net somewhere: green and amber glass balls in their
#                       knotted rope nets, a tail of frayed rope, the light coming through the glass
#   HangingLines A/B/C  a fishing line let down through the surface from somebody's boat: the float's round shadow, the
#                       line, a lead weight, and a hook with the bait still on it
#   128x128 each, drawn at 4x and brought down.
#   python art_underside521.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def sailor(d, lay, x, y, r, a):
    # the tentacle fringe
    for k in range(22):
        t = 2 * math.pi * k / 22
        x0, y0 = x + math.cos(t) * r * 0.9, y + math.sin(t) * r * 0.62
        x1, y1 = x + math.cos(t) * (r + 3.2), y + math.sin(t) * (r * 0.62 + 2.6)
        d.line(sc([(x0, y0), (x1, y1)]), fill=(30, 60, 140, 230), width=int(0.8 * S))
    pts = [(x + math.cos(t) * r, y + math.sin(t) * r * 0.62) for t in [2 * math.pi * i / 40 for i in range(40)]]
    d.polygon(sc(pts), fill=(54, 110, 220, 255), outline=OL)
    for k in range(3):                                                                                      # the float's rings
        rr = r * (0.75 - k * 0.2)
        d.ellipse(sc([(x - rr, y - rr * 0.62), (x + rr, y + rr * 0.62)]), outline=(120, 176, 250, 255), width=int(0.6 * S))
    d.ellipse(sc([(x - r * 0.4, y - r * 0.4), (x - r * 0.05, y - r * 0.15)]), fill=(190, 226, 255, 230))
    ca, sa = math.cos(a), math.sin(a)                                                                        # the sail, clear
    sail = [(x - ca * r * 0.8, y - sa * r * 0.5), (x + ca * r * 0.8, y + sa * r * 0.5), (x + ca * r * 0.2 - 1, y + sa * r * 0.1 - r * 1.1)]
    d.polygon(sc(sail), fill=(220, 240, 255, 150), outline=(170, 210, 240, 255))
    d.line(sc([sail[0], sail[1]]), fill=(40, 80, 170, 255), width=int(1.0 * S))


def sailors(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    pts = []
    for k in range(random.randint(5, 7)):
        for _ in range(30):
            x, y = random.uniform(26, 102), random.uniform(32, 100)
            if all((x - a) ** 2 + (y - b) ** 2 > 18 ** 2 for a, b in pts): pts.append((x, y)); break
    pts.sort(key=lambda q: q[1])
    a = random.uniform(-0.6, 0.6)
    for x, y in pts: sailor(d, lay, x, y, random.uniform(7, 10), a + random.uniform(-0.2, 0.2))
    drop_shadow(im, lay, a=60, dx=0.8, dy=1.2, blur=1.4)
    return im


GREEN, AMBER = ((110, 190, 120), (60, 130, 80)), ((226, 160, 60), (160, 100, 30))


def ball(d, im, x, y, r, col):
    c, e = col
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=c + (225,), outline=OL, width=int(0.8 * S))
    d.ellipse(sc([(x - r * 0.75, y - r * 0.4), (x + r * 0.85, y + r * 0.9)]), fill=e + (160,))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.2)]), fill=(255, 255, 240, 230))
    for k in range(-2, 3):                                                                                  # the knotted net
        xx = x + k * r * 0.42
        h = math.sqrt(max(0.0, r * r - (xx - x) ** 2))
        d.line(sc([(xx, y - h), (xx + r * 0.15, y + h)]), fill=(150, 130, 96, 255), width=int(0.7 * S))
        yy = y + k * r * 0.42
        w = math.sqrt(max(0.0, r * r - (yy - y) ** 2))
        d.line(sc([(x - w, yy), (x + w, yy + r * 0.1)]), fill=(150, 130, 96, 255), width=int(0.7 * S))


def floats(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    n = random.randint(2, 4)
    cx, cy = 64 + random.uniform(-6, 6), 62 + random.uniform(-6, 6)
    bs = []
    for k in range(n):
        a = random.uniform(0, 2 * math.pi) if k else 0
        rr = 0 if k == 0 else random.uniform(16, 22)
        bs.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.8, random.uniform(9, 13) if k == 0 else random.uniform(7, 10)))
    rope = [(bs[0][0] + 10, bs[0][1] + 6)]                                                                   # the frayed rope tail
    x, y = rope[0]; ang = random.uniform(-0.6, 0.6)
    for k in range(6):
        ang += random.uniform(-0.5, 0.5); x += math.cos(ang) * 7; y += math.sin(ang) * 4 + 2; rope.append((x, y))
    rs = spline(rope, 6)
    d.line(sc(rs), fill=OL, width=int(3 * S)); d.line(sc(rs), fill=(176, 150, 104, 255), width=int(1.8 * S))
    for k in range(3):
        ex, ey = rs[-1]
        d.line(sc([(ex, ey), (ex + random.uniform(2, 5), ey + random.uniform(-3, 3))]), fill=(176, 150, 104, 255), width=int(0.6 * S))
    for i in range(1, len(bs)): d.line(sc([bs[0][:2], bs[i][:2]]), fill=(150, 130, 96, 255), width=int(1.0 * S))
    for x, y, r in sorted(bs, key=lambda q: q[1]): ball(d, lay, x, y, r, random.choice((GREEN, GREEN, AMBER)))
    drop_shadow(im, lay, a=70, dx=1.0, dy=1.4, blur=1.4)
    return im


def hook(d, hx, hy, k):
    d.arc(sc([(hx - 6, hy - 3), (hx + 4, hy + 9)]), 0, 220, fill=OL, width=int(2.6 * S))
    d.arc(sc([(hx - 6, hy - 3), (hx + 4, hy + 9)]), 0, 220, fill=(206, 210, 216, 255), width=int(1.3 * S))
    bait = [(hx - 5, hy + 1), (hx - 1, hy - 3), (hx + 3, hy + 4), (hx - 1, hy + 8)]
    d.polygon(sc(bait), fill=((220, 120, 130, 255), (200, 170, 120, 255))[k % 2], outline=OL)


def lines(seed):
    random.seed(seed)
    im = new()
    fx, fy = 44 + random.uniform(-10, 10), 30 + random.uniform(-6, 6)
    blurred(im, lambda d: d.ellipse(sc([(fx - 14, fy - 9), (fx + 14, fy + 9)]), fill=(40, 36, 44, 130)), 2.4)   # the float's shadow on the surface
    lay = new(); d = ImageDraw.Draw(lay)
    ex, ey = fx + random.uniform(20, 36), fy + random.uniform(66, 76)
    ln = spline([(fx, fy), ((fx + ex) / 2 + random.uniform(-5, 5), (fy + ey) / 2), (ex, ey)], 12)
    d.line(sc(ln), fill=OL, width=int(2.2 * S))
    d.line(sc(ln), fill=(236, 240, 244, 255), width=int(1.0 * S))
    for k, f in enumerate((0.4, 0.68)):                                                                   # two droppers off the line, a hook on each
        x, y = ln[int(len(ln) * f)]
        sx = x + (8 if k % 2 == 0 else -8); sy = y + 8
        d.line(sc([(x, y), (sx, sy)]), fill=OL, width=int(1.8 * S)); d.line(sc([(x, y), (sx, sy)]), fill=(236, 240, 244, 255), width=int(0.8 * S))
        hook(d, sx, sy + 2, k)
    d.ellipse(sc([(ex - 3.4, ey - 4.6), (ex + 3.4, ey + 4.6)]), fill=(96, 100, 110, 255), outline=OL, width=int(0.8 * S))   # the lead weight at the end
    d.ellipse(sc([(ex - 1.6, ey - 3), (ex - 0.2, ey - 1)]), fill=(170, 176, 186, 255))
    d.ellipse(sc([(fx - 6, fy - 6), (fx + 6, fy + 6)]), fill=(220, 60, 50, 255), outline=OL, width=int(1.0 * S))   # the float's underside, red
    d.line(sc([(fx - 6, fy), (fx + 6, fy)]), fill=(250, 250, 250, 255), width=int(1.4 * S))
    d.ellipse(sc([(fx - 3, fy - 3.6), (fx - 0.6, fy - 1.4)]), fill=(255, 200, 190, 255))
    drop_shadow(im, lay, a=70, dx=1.6, dy=2.2, blur=1.0)
    return im


for n, sd in zip('ABC', (5211, 5212, 5213)):
    for fo in ('WindSailors', 'NetFloats', 'HangingLines'): os.makedirs(os.path.join(ROOT, fo), exist_ok=True)
    save(sailors(sd), 'WindSailors', 'WindSailors' + n)
    save(floats(sd + 10), 'NetFloats', 'NetFloats' + n)
    save(lines(sd + 20), 'HangingLines', 'HangingLines' + n)
print('ok')
