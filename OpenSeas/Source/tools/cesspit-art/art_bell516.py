# Round 516 of the perfect cesspit: the field of bells (PitPlacesE.cs, the end of BellFieldLayout).
#   DiverHelmets A/B/C   a brass diving helmet lying on its side in the silt where its diver left it: the round
#                        copper-brass head, the faceplate glass dark and cracked, the corselet flange and its bolts
#   LifelineCoils A/B/C  a diver's lifeline lying in a loose flat coil on the silt, hemp gone dark, the free end with
#                        its brass snap hook trailing off
#   FallenChain A/B/C    a length of a bell's chain, parted far up and come down in a heavy S on the silt, the links
#                        iron and rusted orange at the joins
#   128x128 each, drawn at 4x and brought down.
#   python art_bell516.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def blob(cx, cy, rx, ry, n=90):
    return [(cx + rx * math.cos(2 * math.pi * i / n), cy + ry * math.sin(2 * math.pi * i / n)) for i in range(n)]


BR, BRD, BRL = (180, 128, 62, 255), (110, 72, 32, 255), (236, 196, 120, 255)


def helmet(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 62 + random.uniform(-5, 5), 60 + random.uniform(-4, 4)
    tilt = random.uniform(-0.5, 0.5)
    fx, fy = cx - 30 * math.cos(tilt), cy - 30 * math.sin(tilt)            # the corselet, toward the back
    fl = [(fx + 22 * math.sin(tilt), fy - 22 * math.cos(tilt)), (fx - 22 * math.sin(tilt), fy + 22 * math.cos(tilt))]
    d.line(sc(fl), fill=OL, width=int(14 * S))
    d.line(sc(fl), fill=BRD, width=int(11 * S))
    for k in range(5):
        t = (k + 0.5) / 5
        bx, by = fl[0][0] + (fl[1][0] - fl[0][0]) * t, fl[0][1] + (fl[1][1] - fl[0][1]) * t
        d.ellipse(sc([(bx - 1.8, by - 1.8), (bx + 1.8, by + 1.8)]), fill=BRL, outline=OL)
    d.ellipse(sc([(cx - 30, cy - 28), (cx + 28, cy + 28)]), fill=BR, outline=OL, width=int(1.2 * S))   # the head
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 22, cy - 24), (cx + 4, cy - 2)]), fill=BRL)
    gd.ellipse(sc([(cx - 10, cy + 6), (cx + 30, cy + 34)]), fill=BRD)
    lay.alpha_composite(Image.composite(g.filter(ImageFilter.GaussianBlur(5 * S)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), lay.split()[3]))
    d = ImageDraw.Draw(lay)
    px, py = cx + 12 * math.cos(tilt), cy + 12 * math.sin(tilt)               # the faceplate, forward
    d.ellipse(sc([(px - 14, py - 14), (px + 14, py + 14)]), fill=BRD, outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(px - 10.5, py - 10.5), (px + 10.5, py + 10.5)]), fill=(28, 38, 44, 255), outline=OL)
    d.arc(sc([(px - 8, py - 8), (px + 8, py + 8)]), 200, 260, fill=(170, 200, 210, 255), width=int(1.4 * S))
    cr = [(px - 6, py - 7)]
    for k in range(4): cr.append((cr[-1][0] + random.uniform(2, 4), cr[-1][1] + random.uniform(2, 4)))
    d.line(sc(cr), fill=(200, 220, 226, 255), width=int(0.6 * S))
    for a in (0, 90, 180, 270):
        r = math.radians(a)
        d.ellipse(sc([(px + 12.2 * math.cos(r) - 1.5, py + 12.2 * math.sin(r) - 1.5), (px + 12.2 * math.cos(r) + 1.5, py + 12.2 * math.sin(r) + 1.5)]), fill=BRL, outline=OL)
    for k in range(9):                                                                                  # green verdigris
        x, y = cx + random.uniform(-24, 22), cy + random.uniform(-22, 22)
        d.ellipse(sc([(x - 2, y - 1.5), (x + 2, y + 1.5)]), fill=(96, 150, 120, 200))
    drop_shadow(im, lay, a=100, dx=1.6, dy=2.0, blur=1.5)
    silt = new(); sd = ImageDraw.Draw(silt)
    sd.polygon(sc(spline([(20, 92), (50, 80), (80, 88), (106, 80), (110, 100), (20, 100)], 6)), fill=(120, 112, 100, 220))
    im.alpha_composite(Image.composite(silt.filter(ImageFilter.GaussianBlur(3 * S)), Image.new('RGBA', (W, W), (0, 0, 0, 0)), im.split()[3]))
    return im


HEMP, HEMPD, HEMPL = (132, 108, 70, 255), (78, 62, 38, 255), (178, 152, 106, 255)


def coil(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 58 + random.uniform(-5, 5), 62 + random.uniform(-5, 5)
    pts = []
    turns = random.uniform(2.6, 3.4)
    for k in range(260):
        t = k / 259.0
        a = t * turns * 2 * math.pi + random.uniform(-0.02, 0.02)
        r = 10 + t * 26
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a) * 0.72))
    a0 = turns * 2 * math.pi
    end = [pts[-1]]
    for k in range(6):
        a0 += random.uniform(-0.3, 0.3)
        end.append((end[-1][0] + 6 * math.cos(a0 + 1.2), end[-1][1] + 6 * math.sin(a0 + 1.2)))
    rope = pts + end[1:]
    d.line(sc(rope), fill=OL, width=int(6.4 * S), joint='curve')
    d.line(sc(rope), fill=HEMP, width=int(4.6 * S), joint='curve')
    for i in range(0, len(rope) - 1, 3):                                                          # the lay of the strands
        x0, y0 = rope[i]; x1, y1 = rope[i + 1]
        a = math.atan2(y1 - y0, x1 - x0)
        ox, oy = math.cos(a + 0.9) * 2.0, math.sin(a + 0.9) * 2.0
        d.line(sc([(x0 - ox, y0 - oy), (x0 + ox, y0 + oy)]), fill=HEMPD, width=int(0.7 * S))
        d.line(sc([(x0 - ox * 0.5 + 0.4, y0 - oy * 0.5), (x0 + ox * 0.5 + 0.4, y0 + oy * 0.5)]), fill=HEMPL, width=int(0.5 * S))
    hx, hy = end[-1]
    d.ellipse(sc([(hx - 4, hy - 4), (hx + 4, hy + 4)]), outline=OL, width=int(2.4 * S))
    d.ellipse(sc([(hx - 4, hy - 4), (hx + 4, hy + 4)]), outline=BR, width=int(1.4 * S))
    d.polygon(sc([(hx + 3, hy - 2), (hx + 12, hy - 4), (hx + 14, hy + 2), (hx + 4, hy + 3)]), fill=BR, outline=OL)
    d.line(sc([(hx + 6, hy - 2), (hx + 12, hy - 1)]), fill=BRL, width=int(0.7 * S))
    drop_shadow(im, lay, a=95, dx=1.2, dy=1.6, blur=1.2)
    return im


IRON, IROND, RUST = (98, 96, 94, 255), (52, 50, 50, 255), (150, 82, 40, 255)


def chain(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    amp = random.uniform(14, 22); ph = random.uniform(0, 6.28)
    path = [(10 + t * 1.08, 64 + math.sin(t * 0.055 + ph) * amp) for t in range(101)]
    links = []
    acc, last = 0.0, path[0]
    for p in path[1:]:
        acc += math.hypot(p[0] - last[0], p[1] - last[1]); last = p
        if acc >= 7.6: links.append(p); acc = 0.0
    for i, (x, y) in enumerate(links):
        j = min(len(links) - 1, i + 1); k = max(0, i - 1)
        a = math.atan2(links[j][1] - links[k][1], links[j][0] - links[k][0])
        if i % 2 == 0:                                                                            # a link flat
            pts = blob(x, y, 7.5, 4.6, 40)
            pts = [(x + (px - x) * math.cos(a) - (py - y) * math.sin(a), y + (px - x) * math.sin(a) + (py - y) * math.cos(a)) for px, py in pts]
            d.polygon(sc(pts), fill=IRON, outline=OL)
            inner = [(x + (px - x) * 0.5, y + (py - y) * 0.4) for px, py in pts]
            d.polygon(sc(inner), fill=(0, 0, 0, 0), outline=OL)
            d.polygon(sc(inner), fill=(60, 56, 50, 255))
            d.arc(sc([(x - 6, y - 3.6), (x + 6, y + 3.6)]), 200, 300, fill=(160, 158, 150, 255), width=int(0.8 * S))
        else:                                                                                     # a link on edge
            ex, ey = math.cos(a) * 7.5, math.sin(a) * 7.5
            d.line(sc([(x - ex, y - ey), (x + ex, y + ey)]), fill=OL, width=int(4.6 * S))
            d.line(sc([(x - ex, y - ey), (x + ex, y + ey)]), fill=IROND, width=int(3.0 * S))
            d.line(sc([(x - ex * 0.7, y - ey * 0.7 - 0.6), (x + ex * 0.7, y + ey * 0.7 - 0.6)]), fill=IRON, width=int(1.0 * S))
        if random.random() < 0.6:
            d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=RUST)
    drop_shadow(im, lay, a=105, dx=1.4, dy=1.8, blur=1.3)
    return im


for n, sd in zip('ABC', (5161, 5162, 5163)):
    for fo in ('DiverHelmets', 'LifelineCoils', 'FallenChain'): os.makedirs(os.path.join(ROOT, fo), exist_ok=True)
    save(helmet(sd), 'DiverHelmets', 'DiverHelmets' + n)
    save(coil(sd + 10), 'LifelineCoils', 'LifelineCoils' + n)
    save(chain(sd + 20), 'FallenChain', 'FallenChain' + n)
print('ok')
