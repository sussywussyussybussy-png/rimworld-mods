# Round 523 of the perfect cesspit: the picture studio (PitPlacesB.cs, StudioLayout).
#   PortraitProps A/B/C   the sitters' props left on the set: a dapple rocking horse; a lace parasol and a hoop and stick;
#                         a stuffed gull on a stand and a book
#   GlassNegatives A/B/C  glass plate negatives dropped and broken, each with a white ghost of somebody on black, a plate
#                         box tipped over
#   CabinetCards A/B/C    cabinet portraits fallen in a drift: cream cards with a sepia oval and the studio's name in
#                         gold along the foot, overlapping, a few stacked
#   128x128 each, drawn at 4x and brought down.
#   python art_studio523.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def rocking_horse(im, x, y, k=1.0):
    lay = new(); d = ImageDraw.Draw(lay)
    # rockers
    d.arc(sc([(x - 26 * k, y - 10 * k), (x + 26 * k, y + 10 * k)]), 20, 160, fill=(96, 60, 34, 255), width=int(3 * S))
    for lx in (-12, -5, 6, 13):                                                                   # legs
        d.line(sc([(x + lx * k, y - 14 * k), (x + lx * 1.15 * k, y + 6 * k)]), fill=(70, 44, 26, 255), width=int(4.2 * S))
        d.line(sc([(x + lx * k, y - 14 * k), (x + lx * 1.15 * k, y + 6 * k)]), fill=(232, 226, 214, 255), width=int(2.6 * S))
    body = [(x - 16 * k, y - 22 * k), (x + 12 * k, y - 22 * k), (x + 16 * k, y - 14 * k), (x - 16 * k, y - 12 * k)]
    d.polygon(sc(body), fill=(236, 230, 218, 255), outline=OL)
    for (dx, dy) in ((-10, -17), (-3, -19), (5, -16), (10, -19), (-6, -14)):                    # dapples
        d.ellipse(sc([(x + (dx - 2) * k, y + (dy - 1.5) * k), (x + (dx + 2) * k, y + (dy + 1.5) * k)]), fill=(150, 146, 140, 255))
    neck = [(x + 8 * k, y - 22 * k), (x + 14 * k, y - 36 * k), (x + 24 * k, y - 34 * k), (x + 26 * k, y - 28 * k), (x + 18 * k, y - 27 * k), (x + 15 * k, y - 18 * k)]
    d.polygon(sc(neck), fill=(236, 230, 218, 255), outline=OL)
    d.line(sc([(x + 10 * k, y - 24 * k), (x + 14 * k, y - 37 * k)]), fill=(40, 30, 26, 255), width=int(2.4 * S))   # mane
    d.ellipse(sc([(x + 19 * k, y - 33 * k), (x + 21 * k, y - 31 * k)]), fill=OL)
    d.polygon(sc([(x - 6 * k, y - 23 * k), (x + 4 * k, y - 23 * k), (x + 3 * k, y - 15 * k), (x - 5 * k, y - 15 * k)]), fill=(176, 30, 40, 255), outline=OL)   # saddle
    d.line(sc([(x - 16 * k, y - 20 * k), (x - 24 * k, y - 10 * k)]), fill=(40, 30, 26, 255), width=int(2.4 * S))  # tail
    drop_shadow(im, lay, a=100, dx=1.5, dy=2, blur=1.2)


def parasol(im, x, y, a):
    lay = new(); d = ImageDraw.Draw(lay)
    R = 28
    canopy = [(x, y)]
    for i in range(13):
        t = -0.9 + 1.8 * i / 12
        canopy.append((x + math.cos(t) * R, y + math.sin(t) * R))
    d.polygon(sc(rot(canopy, x, y, a)), fill=(240, 232, 226, 255), outline=OL)
    for i in range(1, 12, 2):
        t = -0.9 + 1.8 * i / 12
        d.line(sc(rot([(x, y), (x + math.cos(t) * R, y + math.sin(t) * R)], x, y, a)), fill=(200, 180, 180, 255), width=int(0.6 * S))
    for i in range(12):                                                                                # the lace edge
        t = -0.9 + 1.8 * (i + 0.5) / 12
        px, py = x + math.cos(t) * (R + 1.2), y + math.sin(t) * (R + 1.2)
        q = rot([(px, py)], x, y, a)[0]
        d.ellipse(sc([(q[0] - 1.4, q[1] - 1.4), (q[0] + 1.4, q[1] + 1.4)]), outline=(250, 246, 240, 255), width=int(0.5 * S))
    h = rot([(x, y), (x - 22, y)], x, y, a)
    d.line(sc(h), fill=(80, 50, 30, 255), width=int(1.8 * S))
    d.arc(sc([(h[1][0] - 4, h[1][1] - 2), (h[1][0] + 2, h[1][1] + 4)]), 90, 270, fill=(80, 50, 30, 255), width=int(1.6 * S))
    drop_shadow(im, lay, a=90, dx=1, dy=1.5, blur=1)


def hoop(im, x, y):
    lay = new(); d = ImageDraw.Draw(lay)
    d.ellipse(sc([(x - 14, y - 9), (x + 14, y + 9)]), outline=(150, 106, 60, 255), width=int(2.2 * S))
    d.line(sc([(x - 8, y + 14), (x + 16, y + 4)]), fill=(120, 80, 44, 255), width=int(1.6 * S))
    drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=0.8)


def gull(im, x, y):
    lay = new(); d = ImageDraw.Draw(lay)
    d.rectangle(sc([(x - 10, y + 6), (x + 10, y + 10)]), fill=(90, 60, 36, 255), outline=OL)            # the stand
    d.line(sc([(x - 2, y + 6), (x - 2, y)]), fill=(200, 170, 80, 255), width=int(0.9 * S))
    d.line(sc([(x + 3, y + 6), (x + 3, y)]), fill=(200, 170, 80, 255), width=int(0.9 * S))
    d.ellipse(sc([(x - 12, y - 12), (x + 10, y + 2)]), fill=(240, 240, 236, 255), outline=OL)          # body
    d.polygon(sc([(x - 12, y - 8), (x + 6, y - 12), (x + 4, y - 2), (x - 14, y - 2)]), fill=(150, 158, 170, 255), outline=OL)   # wing
    d.polygon(sc([(x - 14, y - 4), (x - 22, y - 8), (x - 20, y - 2)]), fill=(30, 30, 34, 255), outline=OL)   # wingtip
    d.ellipse(sc([(x + 4, y - 20), (x + 16, y - 9)]), fill=(240, 240, 236, 255), outline=OL)           # head
    d.polygon(sc([(x + 15, y - 15), (x + 22, y - 13), (x + 15, y - 12)]), fill=(232, 190, 60, 255), outline=OL)
    d.ellipse(sc([(x + 10, y - 17), (x + 12, y - 15)]), fill=OL)
    drop_shadow(im, lay, a=100, dx=1.5, dy=2, blur=1.1)


def book(im, x, y, a):
    lay = new(); d = ImageDraw.Draw(lay)
    pts = rot([(x - 9, y - 6), (x + 9, y - 6), (x + 9, y + 6), (x - 9, y + 6)], x, y, a)
    d.polygon(sc(pts), fill=(110, 40, 36, 255), outline=OL)
    d.line(sc(rot([(x - 7, y - 4), (x + 7, y - 4)], x, y, a)), fill=(214, 180, 90, 255), width=int(0.7 * S))
    drop_shadow(im, lay, a=80, dx=1, dy=1, blur=0.7)


def props(seed):
    random.seed(seed)
    im = new()
    if seed % 3 == 0:
        rocking_horse(im, 62, 84, 1.25)
        book(im, 98, 96, 0.4)
    elif seed % 3 == 1:
        parasol(im, 72, 58, random.uniform(2.2, 2.6))
        hoop(im, 52, 88)
    else:
        gull(im, 56, 70)
        book(im, 92, 90, -0.5)
        hoop(im, 88, 50)
    return im


def plate(im, x, y, a, rnd, broken):
    lay = new(); d = ImageDraw.Draw(lay)
    w, h = 22, 16
    pts = rot([(x - w / 2, y - h / 2), (x + w / 2, y - h / 2), (x + w / 2, y + h / 2), (x - w / 2, y + h / 2)], x, y, a)
    d.polygon(sc(pts), fill=(46, 44, 40, 235), outline=(190, 196, 196, 255))
    # the ghost: a white head and shoulders, inside out
    g = rot([(x, y - 2)], x, y, a)[0]
    d.ellipse(sc([(g[0] - 3.5, g[1] - 4.5), (g[0] + 3.5, g[1] + 3)]), fill=(232, 230, 220, 230))
    sh = rot([(x - 7, y + 8), (x - 5, y + 3), (x + 5, y + 3), (x + 7, y + 8)], x, y, a)
    d.polygon(sc(sh), fill=(210, 208, 200, 220))
    d.line(sc(rot([(x - w / 2 + 2, y - h / 2 + 2), (x - w / 2 + 8, y - h / 2 + 2)], x, y, a)), fill=(255, 255, 255, 200), width=int(0.8 * S))
    if broken:                                                                                            # cracks, and a shard knocked out
        c0 = rot([(x + rnd.uniform(-4, 4), y + rnd.uniform(-3, 3))], x, y, a)[0]
        for k in range(4):
            aa = rnd.uniform(0, 6.28)
            d.line(sc([c0, (c0[0] + math.cos(aa) * 12, c0[1] + math.sin(aa) * 9)]), fill=(220, 226, 226, 255), width=int(0.6 * S))
        sx, sy = x + rnd.uniform(-16, 16), y + rnd.uniform(10, 16)
        d.polygon(sc([(sx, sy), (sx + 6, sy - 2), (sx + 3, sy + 4)]), fill=(46, 44, 40, 235), outline=(190, 196, 196, 255))
    drop_shadow(im, lay, a=70, dx=0.8, dy=1.2, blur=0.6)


def negatives(seed):
    rnd = random.Random(seed)
    im = new()
    # the box, tipped over
    lay = new(); d = ImageDraw.Draw(lay)
    bx, by = 40 + rnd.uniform(-4, 4), 44 + rnd.uniform(-4, 4)
    ba = rnd.uniform(-0.5, 0.5)
    d.polygon(sc(rot([(bx - 14, by - 9), (bx + 14, by - 9), (bx + 14, by + 9), (bx - 14, by + 9)], bx, by, ba)), fill=(120, 84, 50, 255), outline=OL)
    d.polygon(sc(rot([(bx - 11, by - 6), (bx + 11, by - 6), (bx + 11, by + 6), (bx - 11, by + 6)], bx, by, ba)), fill=(66, 44, 26, 255))
    for k in range(4):
        d.line(sc(rot([(bx - 9 + k * 6, by - 6), (bx - 9 + k * 6, by + 6)], bx, by, ba)), fill=(170, 176, 176, 255), width=int(0.8 * S))
    drop_shadow(im, lay, a=100, dx=1.5, dy=2, blur=1)
    for k in range(4 + seed % 2):
        x, y = 60 + rnd.uniform(-18, 30), 70 + rnd.uniform(-14, 26)
        plate(im, x, y, rnd.uniform(-0.8, 0.8), rnd, rnd.random() < 0.6)
    return im


def card(im, x, y, a, rnd):
    lay = new(); d = ImageDraw.Draw(lay)
    w, h = 18, 26
    pts = rot([(x - w / 2, y - h / 2), (x + w / 2, y - h / 2), (x + w / 2, y + h / 2), (x - w / 2, y + h / 2)], x, y, a)
    d.polygon(sc(pts), fill=(234, 222, 196, 255), outline=(120, 100, 74, 255))
    ov = rot([(x, y - 2)], x, y, a)[0]
    d.ellipse(sc([(ov[0] - 6.5, ov[1] - 8.5), (ov[0] + 6.5, ov[1] + 8.5)]), fill=(170, 130, 88, 255))
    d.ellipse(sc([(ov[0] - 5, ov[1] - 7), (ov[0] + 5, ov[1] + 7)]), fill=(204, 172, 128, 255))
    kind = rnd.randrange(3)
    if kind == 0:                                                                                         # one sitter
        d.ellipse(sc([(ov[0] - 2.2, ov[1] - 5), (ov[0] + 2.2, ov[1] - 0.5)]), fill=(80, 54, 34, 255))
        d.polygon(sc([(ov[0] - 4.5, ov[1] + 6), (ov[0] - 3, ov[1]), (ov[0] + 3, ov[1]), (ov[0] + 4.5, ov[1] + 6)]), fill=(60, 40, 28, 255))
    elif kind == 1:                                                                                       # a couple
        for s in (-1, 1):
            d.ellipse(sc([(ov[0] + s * 2.4 - 1.6, ov[1] - 4), (ov[0] + s * 2.4 + 1.6, ov[1] - 0.6)]), fill=(80, 54, 34, 255))
            d.rectangle(sc([(ov[0] + s * 2.4 - 2, ov[1]), (ov[0] + s * 2.4 + 2, ov[1] + 6)]), fill=(60, 40, 28, 255) if s < 0 else (236, 226, 210, 255))
    else:                                                                                                 # a soldier, a cap
        d.ellipse(sc([(ov[0] - 2.2, ov[1] - 4.5), (ov[0] + 2.2, ov[1] - 0.5)]), fill=(80, 54, 34, 255))
        d.rectangle(sc([(ov[0] - 2.6, ov[1] - 6), (ov[0] + 2.6, ov[1] - 4.4)]), fill=(40, 30, 24, 255))
        d.polygon(sc([(ov[0] - 4.5, ov[1] + 6), (ov[0] - 3, ov[1]), (ov[0] + 3, ov[1]), (ov[0] + 4.5, ov[1] + 6)]), fill=(150, 40, 36, 255))
    gb = rot([(x - w / 2 + 2, y + h / 2 - 3.5), (x + w / 2 - 2, y + h / 2 - 3.5)], x, y, a)
    d.line(sc(gb), fill=(204, 164, 60, 255), width=int(1.4 * S))
    drop_shadow(im, lay, a=60, dx=0.6, dy=1, blur=0.5)


def cards(seed):
    rnd = random.Random(seed)
    im = new()
    ps = []
    for k in range(9 + seed % 3):
        a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, 30) ** 0.9
        ps.append((64 + math.cos(a) * rr * 1.1, 66 + math.sin(a) * rr * 0.8, rnd.uniform(-1.2, 1.2)))
    for x, y, a in ps:
        card(im, x, y, a, rnd)
    sx, sy = 92 + rnd.uniform(-6, 6), 44 + rnd.uniform(-4, 4)                                            # a few stacked neatly
    for k in range(4):
        card(im, sx + k * 0.4, sy - k * 1.4, 0.05, rnd)
    return im


for i, L in enumerate('ABC'):
    save(props(5230 + i), 'PortraitProps', 'PortraitProps' + L)
    save(negatives(5240 + i), 'GlassNegatives', 'GlassNegatives' + L)
    save(cards(5250 + i), 'CabinetCards', 'CabinetCards' + L)
print('ok')
