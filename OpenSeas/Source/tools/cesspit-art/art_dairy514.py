# Round 514 of the perfect cesspit: the drowned dairy's pasture (PitPlaces10.cs, the end of DairyLayout).
#   Thistles A/B/C       a clump of spear thistles: a rosette of grey-green prickled leaves, three to five stems standing
#                        up with purple brush heads on green bracts, a tuft of down caught on one
#   HoofPrints A/B/C     cloven hoofprints trodden deep in wet grass in a lane, dark mud, a skin of water in each
#   MilkingStools A/B/C  a three-legged milking stool, its seat worn hollow, and a tin pail on its side beside it
#   128x128 each, drawn at 4x and brought down.
#   python art_dairy514.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def thistles(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + random.uniform(-4, 4), 74 + random.uniform(-3, 3)
    for k in range(9):                                                                          # the rosette of leaves
        a = k * 6.283 / 9 + random.uniform(-0.2, 0.2)
        L = random.uniform(22, 32)
        pts = []
        for j in range(13):
            t = j / 12.0
            w = math.sin(t * math.pi) * 6.5 * (1 + 0.45 * math.sin(t * 22))                     # the lobes, prickled
            pts.append((t * L, w))
        pts = pts + [(x, -y) for x, y in pts[::-1]]
        poly_ = [(cx + x * math.cos(a) - y * math.sin(a), cy + (x * math.sin(a) + y * math.cos(a)) * 0.6) for x, y in pts]
        d.polygon(sc(poly_), fill=(104, 130, 104, 255), outline=OL)
        d.line(sc([(cx, cy), (cx + math.cos(a) * L * 0.9, cy + math.sin(a) * L * 0.54)]), fill=(176, 196, 170, 255), width=int(0.8 * S))
        for j in range(1, 12, 2):
            t = j / 12.0; x, y = t * L, math.sin(t * math.pi) * 6.5 * 1.4
            for sg in (-1, 1):
                px, py = cx + x * math.cos(a) - sg * y * math.sin(a), cy + (x * math.sin(a) + sg * y * math.cos(a)) * 0.6
                d.line(sc([(px, py), (px + math.cos(a + sg * 1.2) * 2.2, py + math.sin(a + sg * 1.2) * 1.4)]), fill=(232, 236, 210, 255), width=int(0.5 * S))
    heads = []
    for k in range(random.randint(3, 5)):                                                       # the stems and the purple heads
        hx, hy = cx + random.uniform(-16, 16), cy - random.uniform(26, 44)
        x0 = cx + random.uniform(-3, 3); d.line(sc([(x0, cy), (hx, hy)]), fill=OL, width=int(2.2 * S)); d.line(sc([(x0, cy), (hx, hy)]), fill=(110, 140, 100, 255), width=int(1.3 * S))
        heads.append((hx, hy))
    for hx, hy in heads:
        d.ellipse(sc([(hx - 5, hy - 1), (hx + 5, hy + 7)]), fill=(96, 130, 88, 255), outline=OL, width=int(0.8 * S))   # the bract, spined
        for j in range(7):
            ty = hy + 1 + j * 0.9
            d.line(sc([(hx - 4.5 + j * 0.3, ty), (hx - 6.5, ty - 1)]), fill=(200, 210, 170, 255), width=int(0.5 * S))
            d.line(sc([(hx + 4.5 - j * 0.3, ty), (hx + 6.5, ty - 1)]), fill=(200, 210, 170, 255), width=int(0.5 * S))
        for j in range(22):                                                                     # the brush of florets
            a = math.radians(200 + j * 140 / 21.0)
            L = random.uniform(5.5, 8)
            d.line(sc([(hx, hy + 1), (hx + math.cos(a) * L * 0.8, hy + 1 + math.sin(a) * L)]), fill=lerp((150, 60, 170), (210, 120, 220), random.random()) + (255,), width=int(1.0 * S))
    hx, hy = heads[0]                                                                           # a tuft of down caught on one
    for j in range(10):
        a = random.uniform(0, 6.28)
        d.line(sc([(hx + 5, hy - 4), (hx + 5 + math.cos(a) * 4, hy - 4 + math.sin(a) * 4)]), fill=(250, 250, 246, 230), width=int(0.5 * S))
    drop_shadow(im, lay, a=70, dx=1.2, dy=1.4, blur=1.2)
    return im


def hoofprints(seed):
    random.seed(seed)
    im = new()
    a = random.uniform(-0.5, 0.5) - math.pi / 2
    ca, sa = math.cos(a), math.sin(a)
    for k in range(7):
        t = (k - 3) * 15 + random.uniform(-2, 2)
        side = 1 if k % 2 else -1
        x = 64 + ca * t - sa * side * 7 + random.uniform(-2, 2)
        y = 64 + sa * t + ca * side * 7 + random.uniform(-2, 2)
        pr = new(); pd = ImageDraw.Draw(pr)
        for cl in (-1, 1):                                                                        # the two halves of the cloven hoof
            ox, oy = -sa * cl * 2.6, ca * cl * 2.6
            pts = []
            for j in range(24):
                u = j / 23.0 * 6.283
                px, py = math.cos(u) * 2.4, math.sin(u) * 5.4
                if py < 0: px *= 0.75 + 0.25 * (1 + py / 5.4)
                pts.append((x + ox + px * (-sa) * 1 + py * ca * 0.0 + px * 0 + py * ca, y + oy + px * ca + py * sa))
            pd.polygon(sc(pts), fill=(70, 54, 40, 255))
            pd.line(sc(pts[16:23]), fill=(40, 30, 22, 255), width=int(0.8 * S))
            inner = [(x + ox + (px - x - ox) * 0.6, y + oy + (py - y - oy) * 0.6) for px, py in pts]
            pd.polygon(sc(inner), fill=(110, 130, 140, 200))                                    # the skin of water in it
            pd.line(sc(inner[2:7]), fill=(220, 236, 240, 200), width=int(0.5 * S))
        im.alpha_composite(pr.filter(ImageFilter.GaussianBlur(0.25 * S)))
        rim = new(); ImageDraw.Draw(rim).ellipse(sc([(x - 9, y - 9), (x + 9, y + 9)]), fill=(150, 120, 80, 70))   # the mud squeezed up round it
        im.alpha_composite(rim.filter(ImageFilter.GaussianBlur(2.5 * S)))
    return im


def stool(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    sx, sy = 52 + random.uniform(-5, 5), 60 + random.uniform(-4, 4)
    for (ox, oy, lx, ly) in ((-8, 3, -17, 22), (8, 3, 17, 22), (1, 6, 2, 27)):                    # the three legs, splayed
        d.line(sc([(sx + ox, sy + oy), (sx + lx, sy + ly)]), fill=OL, width=int(4.2 * S))
        d.line(sc([(sx + ox, sy + oy), (sx + lx, sy + ly)]), fill=(140, 96, 56, 255), width=int(2.6 * S))
    d.ellipse(sc([(sx - 17, sy - 11), (sx + 17, sy + 11)]), fill=(150, 104, 62, 255), outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(sx - 12, sy - 7.5), (sx + 12, sy + 7.5)]), fill=(178, 128, 80, 255))         # worn hollow and shiny
    d.arc(sc([(sx - 13, sy - 8.5), (sx + 13, sy + 8.5)]), 200, 300, fill=(222, 182, 130, 255), width=int(1.4 * S))
    for k in range(3):
        d.arc(sc([(sx - 15 + k * 3, sy - 9 + k * 2), (sx + 15 - k * 3, sy + 9 - k * 2)]), 20, 150, fill=(120, 80, 46, 255), width=int(0.5 * S))
    # the pail on its side
    px, py = sx + 36, sy + 22
    ang = random.uniform(-0.3, 0.3)
    body = [(px - 15, py - 9), (px + 10, py - 11), (px + 10, py + 11), (px - 15, py + 9)]
    body = [(px + (x - px) * math.cos(ang) - (y - py) * math.sin(ang), py + (x - px) * math.sin(ang) + (y - py) * math.cos(ang)) for x, y in body]
    d.polygon(sc(body), fill=(170, 176, 182, 255), outline=OL)
    mx, my = (body[1][0] + body[2][0]) / 2, (body[1][1] + body[2][1]) / 2
    d.ellipse(sc([(mx - 4, my - 11.5), (mx + 4, my + 11.5)]), fill=(70, 74, 80, 255), outline=OL, width=int(0.9 * S))   # its open mouth
    d.line(sc([body[0], body[1]]), fill=(226, 230, 234, 255), width=int(1.2 * S))
    for t in (0.3, 0.65):
        a0 = (body[0][0] + (body[1][0] - body[0][0]) * t, body[0][1] + (body[1][1] - body[0][1]) * t)
        b0 = (body[3][0] + (body[2][0] - body[3][0]) * t, body[3][1] + (body[2][1] - body[3][1]) * t)
        d.line(sc([a0, b0]), fill=(130, 136, 142, 255), width=int(0.8 * S))                       # the hoops
    d.arc(sc([(px - 10, py - 22), (px + 8, py - 4)]), 190, 350, fill=OL, width=int(1.4 * S))      # the handle, fallen over
    drop_shadow(im, lay, a=85, dx=1.6, dy=1.8, blur=1.3)
    return im


for n, sd in zip('ABC', (5141, 5142, 5143)):
    save(thistles(sd), 'Thistles', 'Thistles' + n)
    save(hoofprints(sd + 10), 'HoofPrints', 'HoofPrints' + n)
    save(stool(sd + 20), 'MilkingStools', 'MilkingStools' + n)
print('ok')
