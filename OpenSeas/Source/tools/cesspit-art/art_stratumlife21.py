# The stratum's new life, XXI (13 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_SandDollar    a sand dollar of the bone choir: a flat round urchin furred purple-brown, a flower of five
#                          petals printed on its back; from above, and side on, stood on edge in the sand
#   Fish_Pit_Cutlassfish   a cutlassfish of the mirror floor: a ribbon of a fish the colour of a new knife, fangs, a long
#                          low dorsal, no tail fin, tapering to a whip; side on, and from above
#   Fish_Pit_Bristlemouth  a bristlemouth of the glowing curtain: a little dark fish with a wide mouth of fine bristles and
#                          a row of small lights down its belly; side on, and from above
#   Fish_Pit_FrilledShark  a frilled shark of the fossil bed: brown, eel-long, six frilled gill slits like a ruff, the
#                          mouth at the very front full of little trident teeth; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife21.py "<mod>/Textures/OpenSeas"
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




PU, PUD, PUL = (130, 96, 120, 255), (90, 62, 84, 255), (176, 144, 166, 255)


def petals(d, cx, cy, R, sx=1.0, sy=1.0, col=PUL):
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        ca, sa = math.cos(a), math.sin(a)
        pts = []
        for i in range(17):
            t = i / 16.0
            u = R * (0.18 + 0.62 * t); v = R * 0.13 * math.sin(math.pi * t)
            pts.append((u, v))
        pts += [(u, -v) for (u, v) in pts[::-1]]
        d.polygon(sc([(cx + (ca * u - sa * v) * sx, cy + (sa * u + ca * v) * sy) for u, v in pts]), outline=col, fill=None, width=max(1, int(1.6 * S)))
        for i in range(1, 8):
            t = i / 8.0
            u = R * (0.18 + 0.62 * t)
            for sg in (-1, 1):
                v = sg * R * 0.13 * math.sin(math.pi * t)
                d.ellipse(sc([(cx + (ca * u - sa * v) * sx - 0.7, cy + (sa * u + ca * v) * sy - 0.7), (cx + (ca * u - sa * v) * sx + 0.7, cy + (sa * u + ca * v) * sy + 0.7)]), fill=col)


def dollar_top():
    rnd = random.Random(4561)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 84
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=PU)
    mottle(im, blob(cx, cy, R, R), rnd, 600, [(150, 116, 140, 200), (104, 74, 96, 200)], 0.5, 1.2, 0.1)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                                            # the slots, the lunules
        a = -math.pi / 2 + (k + 0.5) * 2 * math.pi / 5
        x, y = cx + math.cos(a) * R * 0.62, cy + math.sin(a) * R * 0.62
        d.polygon(sc(blob(x, y, 3.2, 7.5)), fill=(40, 30, 36, 255))
    petals(d, cx, cy, R)
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=PUD)
    shade(im, mask_of(blob(cx - 20, cy - 20, R * 0.7, R * 0.7)), (210, 180, 200, 80), 16)
    out = outlined(im, 1.4)
    return out


def dollar_side():
    rnd = random.Random(4562)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 84
    # stood on edge in the sand, leaning: an ellipse seen nearly side on, the petals foreshortened
    d.ellipse(sc([(cx - R, cy - R * 0.36 + 6), (cx + R, cy + R * 0.36 + 6)]), fill=PUD)
    d.ellipse(sc([(cx - R, cy - R * 0.36), (cx + R, cy + R * 0.36)]), fill=PU)
    mottle(im, blob(cx, cy, R, R * 0.36), rnd, 300, [(150, 116, 140, 200), (104, 74, 96, 200)], 0.5, 1.2, 0.1)
    d = ImageDraw.Draw(im)
    petals(d, cx, cy, R, 1.0, 0.36)
    out = outlined(im, 1.4)
    return out


SV, SVD, SVL = (178, 186, 196, 255), (120, 128, 140, 255), (232, 238, 246, 255)


def cutlass_side():
    rnd = random.Random(4563)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(206, 108), (180, 110), (130, 112), (80, 116), (40, 122), (14, 132)], 30)
    ws = [16, 16, 14, 11, 7, 3, 1.2]
    top, bot = tubei(spine, ws)
    d.polygon(sc([top[0]] + [(x, y - 4) for (x, y) in top[2:-3]] + [top[-1]]), fill=SVD)              # the long low dorsal, the whole length
    d.polygon(sc(poly(top, bot)), fill=SV)
    shade(im, mask_of(poly(top, bot)), (255, 255, 255, 140), 3)
    d = ImageDraw.Draw(im)
    d.line(sc([(x, y) for (x, y) in spine[:-4]]), fill=SVD, width=max(1, int(0.8 * S)))
    # the head: pointed, the lower jaw longer, fangs
    d.polygon(sc([(206, 100), (222, 106), (206, 112)]), fill=SV)
    d.polygon(sc([(204, 112), (224, 110), (206, 118)]), fill=SVL)
    for x in (210, 214, 218):
        d.polygon(sc([(x, 109), (x + 1.4, 109), (x + 0.6, 113)]), fill=(250, 250, 250, 255))
    d.polygon(sc([(212, 104), (214, 104), (213, 109)]), fill=(250, 250, 250, 255))
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    eye(od, 198, 105, 3.4, iris=(230, 200, 60, 255))
    return out


def cutlass_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 6), (112, 40), (113, 90), (111, 140), (114, 190), (112, 220)], 30)
    ws = [10, 10, 8, 6, 3, 1]
    top, bot = tubei(spine, ws)
    d.polygon(sc(poly(top, bot)), fill=SV)
    d.line(sc(spine[2:-3]), fill=SVD, width=int(1.4 * S))
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, 112 + s * 4, 16, 2.0, iris=(230, 200, 60, 255))
    return out


BK, BKD = (52, 46, 58, 255), (30, 26, 34, 255)


def bristle_side():
    rnd = random.Random(4564)
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(178, 108), (160, 94), (110, 92), (60, 100), (36, 108), (60, 118), (110, 126), (160, 124), (178, 116)], 10)
    d.polygon(sc([(40, 108), (16, 90), (22, 108), (16, 126)]), fill=BKD)                              # the forked tail
    d.polygon(sc([(110, 93), (122, 82), (132, 94)]), fill=BKD)                                         # the dorsal
    d.polygon(sc([(92, 124), (104, 134), (114, 125)]), fill=BKD)
    d.polygon(sc(body), fill=BK)
    # the mouth: wide, back past the eye, a fringe of fine bristles
    d.polygon(sc([(178, 110), (178, 114), (148, 117), (150, 114)]), fill=(20, 16, 22, 255))      # the gape, wide, back past the eye
    for k in range(8):
        x = 152 + k * 3.4
        y = 116 - k * 0.6
        d.line(sc([(x, y - 2), (x + 0.4, y + 1)]), fill=(210, 206, 196, 255), width=max(1, int(0.5 * S)))
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for k in range(11):                                                                              # the lights down the belly
        x = 60 + k * 10
        y = 117 + 6 * math.sin(math.pi * (k + 1) / 12)
        od.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=(160, 120, 255, 255), outline=(30, 20, 40, 255))
    eye(od, 168, 104, 2.6, iris=(20, 20, 30, 255))
    res = Image.new('RGBA', out.size, (0, 0, 0, 0))
    gl = new(); gd = ImageDraw.Draw(gl)
    for k in range(11):
        x = 60 + k * 10; y = 117 + 6 * math.sin(math.pi * (k + 1) / 12)
        gd.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=(160, 120, 255, 140))
    res.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S))); res.alpha_composite(out)
    return res


def bristle_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 180), (cx - 18, 210), (cx, 200), (cx + 18, 210)]), fill=BKD)
    body = spline([(cx, 34), (cx + 12, 50), (cx + 12, 110), (cx + 6, 170), (cx, 186), (cx - 6, 170), (cx - 12, 110), (cx - 12, 50), (cx, 34)], 10)
    d.polygon(sc(body), fill=BK)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 8, 52, 2.2, iris=(20, 20, 30, 255))
    return out


FS, FSD, FSL = (112, 88, 70, 255), (76, 58, 46, 255), (150, 124, 100, 255)


def frill_side():
    rnd = random.Random(4565)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(204, 110), (170, 112), (120, 116), (70, 118), (30, 120), (8, 124)], 30)
    ws = [26, 28, 27, 24, 18, 11, 5]
    top, bot = tubei(spine, ws)
    for (x0, y0, x1, y1, x2, y2) in ((62, 118, 76, 136, 50, 132), (98, 116, 104, 130, 90, 128), (40, 112, 26, 102, 20, 112)):
        d.polygon(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=FSD)                                         # the low fins, far back
    d.polygon(sc([(28, 120), (4, 108), (10, 126), (2, 136)]), fill=FSD)                                 # the long low tail
    d.polygon(sc([(150, 122), (164, 140), (140, 132)]), fill=FSD)                                       # the pectoral
    d.polygon(sc(poly(top, bot)), fill=FS)
    mottle(im, poly(top, bot), rnd, 200, [(140, 112, 90, 160), (80, 62, 50, 160)], 0.8, 1.8, 0.4)
    d = ImageDraw.Draw(im)
    # the six frilled gill slits, a ruff at the throat, the first right round the throat
    for k in range(6):
        x = 182 - k * 6
        g = spline([(x, 100), (x - 2, 108), (x + 1, 116), (x - 2, 124)], 6)
        d.line(sc(g), fill=(170, 80, 80, 255), width=int(2.6 * S), joint='curve')
        d.line(sc(g), fill=FSD, width=int(1.0 * S), joint='curve')
    # the mouth at the very front, open, full of little tridents
    d.polygon(sc([(200, 106), (212, 98), (214, 118), (200, 116)]), fill=(70, 30, 30, 255))
    for k in range(5):
        y = 100 + k * 3.6
        x = 208 + (k % 2)
        d.line(sc([(x - 1.5, y), (x + 1.5, y)]), fill=(250, 248, 236, 255), width=max(1, int(0.6 * S)))
        for t in (-1.2, 0, 1.2): d.line(sc([(x + t, y), (x + t, y - 1.4)]), fill=(250, 248, 236, 255), width=max(1, int(0.5 * S)))
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    eye(od, 194, 104, 3.2, iris=(60, 80, 50, 255))
    return out


def frill_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 14), (116, 50), (108, 100), (116, 150), (110, 196), (114, 222)], 30)
    ws = [18, 20, 17, 13, 8, 4]
    top, bot = tubei(spine, ws)
    for s in (-1, 1): d.polygon(sc([(114 + s * 8, 52), (114 + s * 24, 66), (114 + s * 8, 64)]), fill=FSD)
    d.polygon(sc(poly(top, bot)), fill=FS)
    for k in range(6):
        y = 36 + k * 4
        for s in (-1, 1): d.line(sc([(113 + s * 7, y), (113 + s * 10, y + 2)]), fill=(170, 80, 80, 255), width=int(1.4 * S))
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, 112 + s * 6, 20, 2.2, iris=(60, 80, 50, 255))
    return out


save_all('Fish_Pit_SandDollar', dollar_side(), dollar_top())
save_all('Fish_Pit_Cutlassfish', cutlass_side(), cutlass_top())
save_all('Fish_Pit_Bristlemouth', bristle_side(), bristle_top())
save_all('Fish_Pit_FrilledShark', frill_side(), frill_top())
print('ok')
