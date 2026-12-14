# Round 529 of the perfect cesspit: the jellyfish bloom's last bare patches (PitPlacesG.cs, the end of BloomLayout).
#   ButterflyOoze A/B/C  a drift of sea butterflies' shells on the arms' pale silt: glassy milky spirals no bigger than
#                        rice, heaped soft, a few whole ones bigger and clear
#   JellyFall A/B/C      a great jelly bell sunk whole on the pink silt, going cloudy, its canals and four rings still
#                        showing, and brittle stars heaped on it and coming in to it
#   128x128 each, drawn at 4x and brought down.
#   python art_bloom529.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def shell(d, x, y, r, a, col):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col, outline=(110, 106, 130, 230))
    pts = [(x + math.cos(a + t * 0.5) * r * (1 - t / 14) * 0.8, y + math.sin(a + t * 0.5) * r * (1 - t / 14) * 0.65) for t in range(13)]
    d.line(sc(pts), fill=(130, 126, 156, 230), width=max(1, int(0.5 * S)))


def ooze(seed):
    rnd = random.Random(seed)
    im = new()
    blobs = [(rnd.uniform(36, 92), rnd.uniform(36, 92), rnd.uniform(14, 24), rnd.uniform(10, 18)) for k in range(3 + seed % 2)]
    blurred_on(im, lambda d: [d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=(252, 252, 255, 250)) for x, y, rx, ry in blobs], 2, (252, 252, 255))
    blurred_on(im, lambda d: [d.ellipse(sc([(x - rx * 0.6 + 2, y - ry * 0.5 + 3), (x + rx * 0.6 + 2, y + ry * 0.6 + 3)]), fill=(150, 140, 160, 90)) for x, y, rx, ry in blobs], 2, (150, 140, 160))
    d = ImageDraw.Draw(im)
    for k in range(220):
        x, y, rx, ry = rnd.choice(blobs)
        a = rnd.uniform(0, 6.28); rr = math.sqrt(rnd.uniform(0, 1))
        px, py = x + math.cos(a) * rx * rr, y + math.sin(a) * ry * rr
        d.ellipse(sc([(px - 0.9, py - 0.6), (px + 0.9, py + 0.6)]), fill=(214, 216, 232, 255) if rnd.random() < 0.6 else (180, 176, 200, 255))
    for k in range(9):
        x, y, rx, ry = rnd.choice(blobs)
        shell(d, x + rnd.uniform(-rx * 0.7, rx * 0.7), y + rnd.uniform(-ry * 0.6, ry * 0.6), rnd.uniform(3.0, 4.4), rnd.uniform(0, 6.28), (226, 232, 250, 240))
    return im


def brittle(d, x, y, r, a0, col, rnd):
    for k in range(5):
        a = a0 + k * 2 * math.pi / 5
        pts = [(x, y)]
        for t in range(1, 7):
            aa = a + math.sin(t * 0.9 + k) * 0.35
            pts.append((x + math.cos(aa) * r * t / 6, y + math.sin(aa) * r * t / 6))
        d.line(sc(pts), fill=OL, width=int(1.6 * S)); d.line(sc(pts), fill=col, width=int(0.9 * S))
    d.ellipse(sc([(x - r * 0.22, y - r * 0.22), (x + r * 0.22, y + r * 0.22)]), fill=col, outline=OL)
    d.ellipse(sc([(x - r * 0.08, y - r * 0.08), (x + r * 0.08, y + r * 0.08)]), fill=tuple(max(0, v - 50) for v in col[:3]) + (255,))


def jellyfall(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy, R = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6), 34
    blurred_on(im, lambda d: d.ellipse(sc([(cx - R + 3, cy - R * 0.85 + 4), (cx + R + 3, cy + R * 0.85 + 4)]), fill=(120, 80, 90, 90)), 2, (120, 80, 90))
    lay = new(); ld = ImageDraw.Draw(lay)
    rim = [(cx + math.cos(t / 40 * 6.283) * R * (1 + 0.05 * math.sin(t * 1.7)), cy + math.sin(t / 40 * 6.283) * R * 0.85 * (1 + 0.05 * math.sin(t * 1.7))) for t in range(40)]
    ld.polygon(sc(rim), fill=(236, 220, 232, 170))
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - R * 0.8, cy - R * 0.7), (cx + R * 0.5, cy + R * 0.4)]), fill=(255, 250, 255, 120))
    lay.alpha_composite(tone.filter(ImageFilter.GaussianBlur(5 * S)))
    ld = ImageDraw.Draw(lay)
    for k in range(16):                                                                                     # radial canals
        a = k * 2 * math.pi / 16
        ld.line(sc([(cx + math.cos(a) * R * 0.3, cy + math.sin(a) * R * 0.26), (cx + math.cos(a) * R * 0.95, cy + math.sin(a) * R * 0.8)]), fill=(200, 160, 190, 150), width=int(0.6 * S))
    for k in range(4):                                                                                      # the four rings
        a = k * math.pi / 2 + 0.3
        x, y = cx + math.cos(a) * R * 0.22, cy + math.sin(a) * R * 0.2
        ld.ellipse(sc([(x - 6, y - 5), (x + 6, y + 5)]), outline=(210, 140, 190, 210), width=int(1.6 * S))
    ld.line(sc(rim + [rim[0]]), fill=(190, 150, 176, 200), width=int(0.8 * S))
    im.alpha_composite(lay)
    st = new(); sd = ImageDraw.Draw(st)
    cols = [(230, 130, 70, 255), (170, 160, 170, 255), (140, 100, 170, 255), (220, 190, 120, 255)]
    for k in range(10 + seed % 3):                                                                         # heaped on it
        a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, R * 0.8)
        brittle(sd, cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.85, rnd.uniform(7, 10), rnd.uniform(0, 6.28), rnd.choice(cols), rnd)
    for k in range(4):                                                                                      # and coming in to it
        a = rnd.uniform(0, 6.28)
        brittle(sd, cx + math.cos(a) * (R + 10), cy + math.sin(a) * (R * 0.85 + 8), rnd.uniform(6, 8), a + math.pi, rnd.choice(cols), rnd)
    drop_shadow(im, st, 90, 0.8, 1.2, 0.6)
    return im


for i, L in enumerate('ABC'):
    save(ooze(5290 + i), 'ButterflyOoze', 'ButterflyOoze' + L)
    save(jellyfall(5293 + i), 'JellyFall', 'JellyFall' + L)
print('ok')
