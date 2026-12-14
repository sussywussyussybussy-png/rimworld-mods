# The stratum's new life, XIII (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_Pinfish           a pinfish: deep silver body striped lengthwise blue and yellow, a black spot at the shoulder,
#                              a yellow-edged fin along its back; side on
#   Fish_Pit_ThimbleHermit     a hermit crab from above, living in a silver thimble from the lost property shelves: the
#                              dimpled thimble its shell, red-banded legs and one big claw out of the open end
#   Fish_Pit_PerformingWalrus  a walrus calf from the menagerie: plump, pink-brown and wrinkled, little tusks, a moustache
#                              of whiskers, flippers out, and a striped ball balanced on its nose
#   Fish_Pit_WindowLobster     a blue lobster from above, the colour of a shop's best window, posed with its great claws
#                              held out, its feelers sweeping back
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife13.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the pinfish
PS, PSD, PSL = (196, 204, 210, 255), (120, 130, 140, 255), (236, 242, 246, 255)


def pinfish():
    rnd = random.Random(4380)
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(196, 112), (176, 90), (140, 74), (96, 76), (60, 96), (40, 112), (60, 128), (96, 148), (140, 150), (176, 136), (196, 112)], 10)
    d.polygon(sc(spline([(150, 76), (120, 56), (80, 62), (56, 92)], 6) + [(100, 80)]), fill=(210, 200, 150, 255))   # the dorsal
    for k in range(9): d.line(sc([(146 - k * 10, 78), (140 - k * 10, 60 + k * 1.5)]), fill=(150, 140, 100, 255), width=max(1, int(0.9 * S)))
    d.polygon(sc(spline([(120, 148), (100, 164), (76, 156), (66, 128)], 6) + [(96, 140)]), fill=(210, 200, 150, 255))
    d.polygon(sc([(44, 110), (12, 84), (22, 112), (12, 140), (44, 116)]), fill=(200, 196, 170, 255))                 # the forked tail
    d.polygon(sc(body), fill=PS)
    m = new(); md = ImageDraw.Draw(m)
    for k in range(7):                                                          # the stripes, blue and yellow, lengthwise
        y = 86 + k * 9
        col = (90, 140, 210, 255) if k % 2 == 0 else (230, 200, 80, 255)
        md.line(sc(spline([(50, y + 6), (110, y - 2), (190, y + (112 - y) * 0.6)], 8)), fill=col, width=int(2.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3].point(lambda v: v * 0.75), mask_of(body))); im.alpha_composite(m)
    shade(im, mask_of(blob(120, 140, 60, 10)), PSL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(150, 88), (162, 100)]), fill=(20, 20, 24, 255))              # the shoulder spot
    d.line(sc(spline([(166, 92), (172, 110), (166, 128)], 4)), fill=PSD, width=int(1.0 * S))
    d.polygon(sc([(150, 116), (136, 128), (156, 124)]), fill=(230, 220, 170, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 180, 100, 5.4, iris=(180, 150, 40, 255))
    od.ellipse(sc([(178.4, 98.4), (181.6, 101.6)]), fill=(10, 10, 10, 255))
    od.line(sc([(194, 114), (200, 112)]), fill=OL, width=int(1.4 * S))
    return out


# ---------------------------------------------------------------- the thimble hermit, from above
SIL, SILD, SILL = (196, 200, 206, 255), (110, 114, 122, 255), (246, 248, 252, 255)


def thimble():
    rnd = random.Random(4381)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 128
    # the legs and claws out of the open end (the top)
    for s in (-1, 1):
        for k in range(3):
            base = (cx + s * (10 + k * 6), cy - 40 + k * 4)
            knee = (base[0] + s * 20, base[1] - 14 + k * 4)
            foot = (knee[0] + s * 10, knee[1] + 18)
            for p0, p1, w in ((base, knee, 6), (knee, foot, 4.4)):
                d.line(sc([p0, p1]), fill=(150, 40, 40, 255), width=int(w * S)); d.line(sc([p0, p1]), fill=(220, 90, 70, 255), width=int((w - 2) * S))
            mid = ((knee[0] + foot[0]) / 2, (knee[1] + foot[1]) / 2)
            d.ellipse(sc([(mid[0] - 1.8, mid[1] - 1.8), (mid[0] + 1.8, mid[1] + 1.8)]), fill=(250, 240, 230, 255))
    big = blob(cx + 22, cy - 72, 14, 18)                                       # the one big claw, held over the door
    d.line(sc([(cx + 8, cy - 46), (cx + 20, cy - 58)]), fill=(150, 40, 40, 255), width=int(8 * S))
    d.polygon(sc(big), fill=(220, 90, 70, 255), outline=(150, 40, 40, 255))
    d.polygon(sc([(cx + 14, cy - 86), (cx + 16, cy - 100), (cx + 22, cy - 88)]), fill=(240, 200, 180, 255), outline=(150, 40, 40, 255))
    d.polygon(sc([(cx + 26, cy - 86), (cx + 32, cy - 98), (cx + 32, cy - 84)]), fill=(240, 200, 180, 255), outline=(150, 40, 40, 255))
    small = blob(cx - 16, cy - 60, 7, 9)
    d.line(sc([(cx - 6, cy - 44), (cx - 14, cy - 52)]), fill=(150, 40, 40, 255), width=int(5 * S))
    d.polygon(sc(small), fill=(220, 90, 70, 255), outline=(150, 40, 40, 255))
    for s in (-1, 1):                                                          # eyes on stalks, feelers
        d.line(sc([(cx + s * 4, cy - 44), (cx + s * 8, cy - 60)]), fill=(220, 90, 70, 255), width=int(2 * S))
        eye(d, cx + s * 8, cy - 62, 2.6, iris=(20, 20, 30, 255))
        d.line(sc(spline([(cx + s * 2, cy - 46), (cx + s * 10, cy - 80), (cx + s * 4, cy - 104)], 6)), fill=(200, 80, 60, 255), width=max(1, int(0.9 * S)))
    # the thimble: seen from above, tipped over, open end forward; a dimpled dome with a rolled rim
    th = spline([(cx - 34, cy - 40), (cx + 34, cy - 40), (cx + 30, cy + 10), (cx + 20, cy + 46), (cx, cy + 56), (cx - 20, cy + 46), (cx - 30, cy + 10), (cx - 34, cy - 40)], 10)
    d.polygon(sc(th), fill=SIL)
    shade(im, mask_of(blob(cx - 12, cy, 14, 40)), SILL[:3] + (220,), 6)
    shade(im, mask_of(blob(cx + 24, cy + 10, 8, 40)), SILD[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    m = mask_of(th)
    for row in range(10):                                                      # the dimples, in staggered rows
        y = cy - 26 + row * 8
        for k in range(-5, 6):
            x = cx + k * 6.4 + (row % 2) * 3.2
            if m.getpixel((int(x * S), int(y * S))) and m.getpixel((int((x + 2) * S), int((y + 2) * S))):
                d.ellipse(sc([(x - 1.6, y - 1.4), (x + 1.6, y + 1.4)]), fill=SILD)
                d.ellipse(sc([(x - 0.6, y - 0.8), (x + 0.4, y - 0.2)]), fill=SILL)
    d.line(sc([(cx - 34, cy - 40), (cx + 34, cy - 40)]), fill=SILL, width=int(4 * S))     # the rolled rim
    d.line(sc([(cx - 34, cy - 37), (cx + 34, cy - 37)]), fill=SILD, width=int(1.4 * S))
    return outlined(im)


# ---------------------------------------------------------------- the performing walrus
WR, WRD, WRL = (176, 120, 100, 255), (120, 76, 62, 255), (220, 170, 150, 255)


def walrus():
    rnd = random.Random(4382)
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(30, 150), (40, 120), (70, 96), (110, 84), (148, 78), (170, 86), (178, 110), (170, 140), (140, 160), (90, 164), (50, 162), (30, 150)], 10)
    d.polygon(sc([(36, 152), (10, 140), (8, 164), (36, 166)]), fill=WRD)                         # the hind flippers
    d.polygon(sc(body), fill=WR)
    shade(im, mask_of(blob(100, 90, 60, 12)), WRL[:3] + (200,), 6)
    shade(im, mask_of(blob(100, 160, 70, 10)), WRD[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                         # the wrinkles
        x = 60 + k * 12
        d.arc(sc([(x - 6, 100 + k % 2 * 8), (x + 6, 130 + k % 2 * 8)]), 250, 290, fill=WRD, width=max(1, int(0.9 * S)))
    d.polygon(sc([(140, 140), (160, 170), (136, 176), (126, 150)]), fill=WRD)                 # the fore flipper
    # the head, raised, nose up
    head = spline([(150, 84), (160, 60), (180, 50), (198, 56), (204, 72), (196, 88), (176, 96), (156, 96), (150, 84)], 8)
    d.polygon(sc(head), fill=WR)
    d.polygon(sc(blob(196, 72, 12, 11)), fill=WRL)                                              # the whiskered muzzle
    for k in range(14):
        x, y = 190 + rnd.uniform(-6, 8), 68 + rnd.uniform(-4, 8)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=WRD)
    for s in (-1, 1): d.line(sc([(194 + s * 3, 82), (192 + s * 4, 100)]), fill=(250, 244, 226, 255), width=int(2.6 * S))   # the little tusks
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 180, 60, 3.4, iris=(30, 20, 20, 255))
    for k in range(5): od.line(sc([(204, 68 + k * 3), (216, 64 + k * 5)]), fill=(240, 230, 210, 220), width=max(1, int(0.5 * S)))
    # the ball, striped, balanced on the nose
    bx, by, br = 197, 39, 13
    od.ellipse(sc([(bx - br - 1.5, by - br - 1.5), (bx + br + 1.5, by + br + 1.5)]), fill=OL)
    for k, col in enumerate([(220, 50, 50, 255), (250, 246, 236, 255), (50, 110, 210, 255), (250, 246, 236, 255), (240, 200, 40, 255), (250, 246, 236, 255)]):
        od.pieslice(sc([(bx - br, by - br), (bx + br, by + br)]), k * 60 + 20, (k + 1) * 60 + 20, fill=col)
    od.ellipse(sc([(bx - br * 0.6, by - br * 0.7), (bx - br * 0.1, by - br * 0.3)]), fill=(255, 255, 255, 160))
    return out


# ---------------------------------------------------------------- the window lobster, from above
LB, LBD, LBL = (40, 90, 190, 255), (20, 46, 110, 255), (110, 160, 240, 255)


def lobster():
    rnd = random.Random(4383)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):                                                          # the walking legs
        for k in range(4):
            y = 100 + k * 10
            d.line(sc([(cx + s * 12, y), (cx + s * 30, y - 4), (cx + s * 38, y + 8)]), fill=LBD, width=int(3 * S))
    for s in (-1, 1):                                                          # the great claws held out
        d.line(sc([(cx + s * 12, 84), (cx + s * 30, 70), (cx + s * 40, 54)]), fill=LBD, width=int(9 * S))
        d.line(sc([(cx + s * 12, 84), (cx + s * 30, 70), (cx + s * 40, 54)]), fill=LB, width=int(6 * S))
        claw = spline([(cx + s * 34, 56), (cx + s * 56, 46), (cx + s * 60, 24), (cx + s * 48, 12), (cx + s * 38, 30), (cx + s * 30, 44), (cx + s * 34, 56)], 6)
        d.polygon(sc(claw), fill=LB, outline=LBD)
        d.polygon(sc([(cx + s * 38, 30), (cx + s * 32, 10), (cx + s * 42, 22)]), fill=LB, outline=LBD)   # the moving finger
        for k in range(6):
            x, y = cx + s * (42 + rnd.uniform(-4, 10)), 30 + rnd.uniform(0, 18)
            d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=LBL)
    for s in (-1, 1):                                                          # the feelers sweeping back
        d.line(sc(spline([(cx + s * 4, 60), (cx + s * 20, 40), (cx + s * 60, 30), (cx + s * 96, 60)], 8)), fill=(200, 60, 50, 255), width=max(1, int(1.2 * S)))
    cara = spline([(cx, 50), (cx + 16, 62), (cx + 18, 100), (cx + 14, 130), (cx, 136), (cx - 14, 130), (cx - 18, 100), (cx - 16, 62), (cx, 50)], 8)
    d.polygon(sc(cara), fill=LB)
    shade(im, mask_of(blob(cx - 4, 90, 7, 34)), LBL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    for k in range(6):                                                         # the tail, in segments, the fan at the end
        y = 136 + k * 10
        w = 15 - k * 1.3
        d.rounded_rectangle(sc([(cx - w, y), (cx + w, y + 11)]), radius=3 * S, fill=LB, outline=LBD)
    for a in (-0.7, -0.3, 0, 0.3, 0.7):
        d.polygon(sc([(cx, 198), (cx + math.sin(a) * 20 - 5, 198 + math.cos(a) * 20), (cx + math.sin(a) * 20 + 5, 198 + math.cos(a) * 20)]), fill=LB, outline=LBD)
    d.line(sc([(cx, 56), (cx, 128)]), fill=LBD, width=max(1, int(0.9 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 6, 52, 2.6, iris=(20, 20, 30, 255))
    return out


e = pinfish(); save_all('Fish_Pit_Pinfish', e, rot90(e))
k = thimble(); save_all('Fish_Pit_ThimbleHermit', rot90(rot90(rot90(k))), k)
e = walrus(); save_all('Fish_Pit_PerformingWalrus', e, rot90(e))
k = lobster(); save_all('Fish_Pit_WindowLobster', rot90(rot90(rot90(k))), k)
print('ok')
