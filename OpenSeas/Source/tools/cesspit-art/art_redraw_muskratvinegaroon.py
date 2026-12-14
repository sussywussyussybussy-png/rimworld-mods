# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_Tuskwhale   the frost muskrat: a stocky brown water rat, its thick fur frosted at the tips, small round
#                        ears, black eyes, whiskers, webbed hind feet, and the flat black scaly tail it sculls with;
#                        side on, swimming low, and from above
#   Fish_Pit_PotHermit   the pot vinegaroon: a flat, dark, glossy whip scorpion, the thick pincer-arms held up in
#                        front, the long thin feeler legs, the segmented body and the whip of a tail; from above, and
#                        side on, low to the pan
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_muskratvinegaroon.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops
T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






def poly(top, bot): return top + bot[::-1]




def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)

MB, MBD, MBL, FROST = (112, 80, 54, 255), (74, 52, 36, 255), (156, 120, 86, 255), (226, 222, 214, 255)


def fur(im, body, rnd, n, a0):
    # short strokes of fur along the body, tipped with frost
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = a0 + rnd.uniform(-0.4, 0.4); L = rnd.uniform(3, 6)
        col = rnd.choice([MBD, MBL, (96, 68, 46, 255)])
        md.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=col, width=max(1, int(1.0 * S)))
        if rnd.random() < 0.25:
            md.line(sc([(x + math.cos(a) * L * 0.7, y + math.sin(a) * L * 0.7), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=FROST, width=max(1, int(0.8 * S)))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def muskrat_side():
    rnd = random.Random(4571)
    im = new(); d = ImageDraw.Draw(im)
    # the tail: long, flat, black and scaly, sculling behind
    tail = spline([(70, 122), (46, 126), (24, 120), (6, 128)], 8)
    top, bot = tubei(tail, [10, 9, 7, 4])
    d.polygon(sc(poly(top, bot)), fill=(40, 36, 36, 255))
    for i in range(2, len(tail) - 2, 2):
        x, y = tail[i]
        d.line(sc([(x, y - 3), (x + 1, y + 3)]), fill=(70, 64, 62, 255), width=max(1, int(0.6 * S)))
    # the far hind foot, the near hind foot webbed and big
    d.polygon(sc([(96, 140), (84, 158), (70, 162), (76, 152), (88, 140)]), fill=(60, 50, 44, 255))
    body = spline([(76, 120), (90, 96), (128, 86), (168, 92), (190, 106), (200, 118), (186, 132), (150, 144), (104, 146), (78, 136), (76, 120)], 10)
    d.polygon(sc(body), fill=MB)
    fur(im, body, rnd, 900, math.pi)
    shade(im, mask_of(blob(130, 90, 60, 10)), (190, 186, 176, 120), 6)                               # frost along the back
    d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 142), (104, 164), (86, 170), (90, 160), (100, 150)]), fill=(66, 56, 48, 255))   # the near hind foot
    for k in range(4): d.line(sc([(86 + k * 3, 170 - k * 1.5), (84 + k * 3, 174 - k * 1.5)]), fill=(200, 190, 176, 255), width=max(1, int(0.6 * S)))
    d.line(sc([(166, 140), (172, 156), (178, 158)]), fill=(66, 56, 48, 255), width=int(3.0 * S), joint='curve')   # a forepaw, tucked
    d.ellipse(sc([(166, 88), (176, 98)]), fill=MBD)                                                     # the small round ear
    d.polygon(sc([(198, 114), (206, 116), (200, 122)]), fill=(70, 50, 46, 255))                         # the nose
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(181, 101), (187, 107)]), fill=(12, 10, 10, 255)); od.ellipse(sc([(182.5, 102), (184, 103.5)]), fill=(230, 230, 230, 255))   # a black bead of an eye
    for k in range(4):                                                                                  # whiskers
        od.line(sc([(198, 116), (222, 106 + k * 5)]), fill=(220, 214, 200, 200), width=max(1, int(0.5 * S)))
    return out


def muskrat_top():
    rnd = random.Random(4572)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 150), (cx + 4, 176), (cx - 4, 200), (cx + 2, 222)], 8)
    top, bot = tubei(tail, [6, 6, 5, 3])
    d.polygon(sc(poly(top, bot)), fill=(40, 36, 36, 255))
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 22, 136), (cx + s * 40, 152), (cx + s * 36, 160), (cx + s * 20, 148)]), fill=(66, 56, 48, 255))   # the hind feet, webbed, spread
        d.ellipse(sc([(cx + s * 26 - 4, 74), (cx + s * 26 + 4, 82)]), fill=(66, 56, 48, 255))                                    # the forepaws
    body = spline([(cx, 40), (cx + 14, 54), (cx + 28, 90), (cx + 30, 124), (cx + 18, 150), (cx, 156), (cx - 18, 150), (cx - 30, 124), (cx - 28, 90), (cx - 14, 54), (cx, 40)], 10)
    d.polygon(sc(body), fill=MB)
    fur(im, body, rnd, 900, math.pi / 2)
    shade(im, mask_of(blob(cx, 100, 10, 50)), (190, 186, 176, 120), 6)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 13 - 4, 54), (cx + s * 13 + 4, 62)]), fill=MBD)
    d.polygon(sc([(cx - 3, 40), (cx + 3, 40), (cx, 35)]), fill=(70, 50, 46, 255))
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 8 - 2, 46), (cx + s * 8 + 2, 50)]), fill=(12, 10, 10, 255))
        for k in range(3): od.line(sc([(cx + s * 3, 40), (cx + s * 22, 34 + k * 5)]), fill=(220, 214, 200, 200), width=max(1, int(0.5 * S)))
    return out


VB, VBD, VBL = (40, 30, 28, 255), (22, 16, 16, 255), (110, 80, 64, 255)


def vinegaroon_top():
    rnd = random.Random(4573)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the whip, long and thin, out behind
    whip = spline([(cx, 160), (cx + 6, 186), (cx - 4, 206), (cx + 8, 222)], 10)
    d.line(sc(whip), fill=VBD, width=int(1.6 * S), joint='curve')
    # the three pairs of walking legs, jointed, splayed
    for s in (-1, 1):
        for k, (a, L) in enumerate(((-0.25, 52), (0.25, 56), (0.7, 60))):
            hx, hy = cx + s * 10, 78 + k * 10
            kx, ky = hx + s * math.cos(a) * L * 0.5, hy + math.sin(a) * L * 0.5 - 8
            fx, fy = hx + s * math.cos(a) * L, hy + math.sin(a) * L + 6
            d.line(sc([(hx, hy), (kx, ky), (fx, fy)]), fill=VB, width=int(3.0 * S), joint='curve')
        # the first legs, long and thin, feeling ahead like antennae
        feeler(d, spline([(cx + s * 8, 66), (cx + s * 30, 44), (cx + s * 46, 20), (cx + s * 52, 2)], 6), VB, 1.2)
        # the pincer-arms: thick, held up and in, spined, a claw at the end
        arm = [(cx + s * 6, 60), (cx + s * 22, 46), (cx + s * 16, 28)]
        d.line(sc(arm), fill=VB, width=int(7 * S), joint='curve')
        d.polygon(sc([(cx + s * 16, 30), (cx + s * 6, 20), (cx + s * 4, 26), (cx + s * 12, 32)]), fill=VB)
        for t in (0.3, 0.6):
            x, y = arm[0][0] + (arm[1][0] - arm[0][0]) * t, arm[0][1] + (arm[1][1] - arm[0][1]) * t
            d.line(sc([(x, y), (x - s * 2, y - 4)]), fill=VBL, width=max(1, int(0.8 * S)))
    head = spline([(cx, 54), (cx + 14, 60), (cx + 16, 86), (cx, 92), (cx - 16, 86), (cx - 14, 60), (cx, 54)], 6)
    d.polygon(sc(head), fill=VB)
    abd = spline([(cx, 90), (cx + 18, 100), (cx + 18, 136), (cx + 8, 158), (cx, 162), (cx - 8, 158), (cx - 18, 136), (cx - 18, 100), (cx, 90)], 8)
    d.polygon(sc(abd), fill=VB)
    for k in range(8):
        y = 100 + k * 7.4
        d.arc(sc([(cx - 18, y - 4), (cx + 18, y + 4)]), 10, 170, fill=VBD, width=max(1, int(1.0 * S)))
    shade(im, mask_of(blob(cx - 4, 110, 8, 44)), (180, 150, 130, 150), 4)                              # the gloss
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 2, 58), (cx + 2, 62)]), fill=(150, 120, 100, 255))
    return out


def vinegaroon_side():
    im = new(); d = ImageDraw.Draw(im)
    feeler(d, spline([(60, 122), (40, 118), (22, 128), (4, 120)], 8), VBD, 1.4)                         # the whip
    for k in range(3):
        hx = 112 + k * 12
        d.line(sc([(hx, 126), (hx - 10 + k * 8, 112), (hx - 18 + k * 16, 146)]), fill=VB, width=int(2.6 * S), joint='curve')
    body = spline([(60, 124), (80, 112), (130, 110), (164, 112), (176, 120), (164, 132), (120, 136), (76, 134), (60, 124)], 8)
    d.polygon(sc(body), fill=VB)
    for k in range(8):
        x = 72 + k * 7.5
        d.line(sc([(x, 114), (x, 134)]), fill=VBD, width=max(1, int(0.9 * S)))
    d.line(sc([(166, 118), (190, 106), (204, 112)]), fill=VB, width=int(6 * S), joint='curve')         # the pincer-arm, raised
    d.polygon(sc([(202, 108), (214, 104), (210, 116), (200, 116)]), fill=VB)
    feeler(d, spline([(170, 116), (190, 96), (214, 84), (222, 80)], 6), VB, 1.0)
    shade(im, mask_of(blob(120, 114, 50, 4)), (180, 150, 130, 150), 3)
    out = outlined(im, 1.2)
    return out


save_all('Fish_Pit_Tuskwhale', muskrat_side(), muskrat_top())
save_all('Fish_Pit_PotHermit', vinegaroon_side(), vinegaroon_top())
print('ok')
