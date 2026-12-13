# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_SixgillShark  the bluntnose sixgill: a big heavy shark, the broad flat blunt head, six long gill slits, the
#                          one low dorsal fin set far back, the long upper lobe of the tail, mottled grey-brown above
#                          and pale below, and the eyes that shine green; side on, and from above
#   Fish_Pit_Cookiecutter  the cookiecutter shark: a small cigar-shaped dark brown shark with a darker collar round the
#                          throat, big green eyes, the round sucking lips and the saw of big triangular lower teeth, and
#                          its whole belly dotted with glowing blue-green lights; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_sixgillcookie.py "<mod>/Textures/OpenSeas"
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




SG, SGD, SGL = (112, 104, 92, 255), (72, 66, 58, 255), (206, 200, 186, 255)


def greeneye(d, x, y, r):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(90, 230, 150, 255))
    d.ellipse(sc([(x - r * 0.45, y - r * 0.8), (x + r * 0.45, y + r * 0.8)]), fill=(10, 20, 14, 255))
    d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x - r * 0.2, y - r * 0.2)]), fill=(220, 255, 230, 230))


def sixgill():
    rnd = random.Random(4481)
    im = new(); d = ImageDraw.Draw(im)
    # the tail: the long upper lobe
    d.polygon(sc(spline([(48, 112), (26, 104), (2, 94), (10, 104), (20, 118), (34, 120), (48, 118)], 5)), fill=SGD)
    body = spline([(46, 114), (70, 104), (110, 94), (150, 92), (182, 98), (208, 108), (214, 116), (204, 124), (176, 130), (140, 134), (100, 132), (70, 126), (46, 118)], 10)
    d.polygon(sc(body), fill=SG)
    mottle(im, body, rnd, 90, [(80, 74, 66, 150), (140, 132, 118, 140)], 2, 5, 1.0)
    shade(im, mask_of(blob(130, 132, 80, 6)), SGL[:3] + (230,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(84, 106), (78, 92), (66, 90), (72, 104)], 4)), fill=SGD)                  # the one dorsal, far back
    d.polygon(sc(spline([(150, 128), (140, 148), (124, 152), (134, 132)], 4)), fill=SGD)            # the pectoral
    d.polygon(sc(spline([(84, 126), (78, 136), (70, 136), (74, 126)], 4)), fill=SGD)                # pelvic and anal
    d.polygon(sc(spline([(62, 124), (56, 132), (50, 130), (54, 122)], 4)), fill=SGD)
    for k in range(6):                                                                              # the six long gill slits
        x = 160 + k * 5
        d.line(sc(spline([(x, 104), (x - 2, 114), (x, 124)], 4)), fill=(50, 44, 38, 255), width=int(1.1 * S))
    d.arc(sc([(196, 112), (216, 126)]), 80, 160, fill=(50, 44, 38, 255), width=int(1.0 * S))      # the mouth
    out = outlined(im)
    od = ImageDraw.Draw(out)
    greeneye(od, 198, 106, 3.6)
    return out


def sixgill_top():
    rnd = random.Random(4482)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx + 3 * math.sin(i * 0.25), 216 - i * 9.6) for i in range(21)]
    top, bot = tubei(spine, [8, 22, 40, 54, 60, 58, 54, 48, 40])
    d.polygon(sc([(cx, 214), (cx + 14, 222), (cx + 6, 196)]), fill=SGD)
    body = poly(top, bot)
    d.polygon(sc(body), fill=SG)
    d.polygon(sc(blob(cx, 26, 20, 12)), fill=SG)                                                     # the broad blunt snout
    mottle(im, body, rnd, 120, [(80, 74, 66, 150), (140, 132, 118, 140)], 2, 5, 1.0)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 22, 70), (cx + s * 64, 94), (cx + s * 56, 104), (cx + s * 22, 92)]), fill=SGD)   # pectorals
        d.polygon(sc([(cx + s * 12, 150), (cx + s * 30, 162), (cx + s * 12, 166)]), fill=SGD)
    d.polygon(sc(blob(cx, 152, 5, 12)), fill=SGD)                                                    # the dorsal from above
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): greeneye(od, cx + s * 18, 34, 3.2)
    return out


CB, CBD, CC = (96, 70, 52, 255), (60, 42, 30, 255), (36, 24, 18, 255)


def cookie():
    rnd = random.Random(4483)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(36, 112), (16, 98), (10, 102), (18, 114), (12, 126), (18, 128), (36, 116)], 4)), fill=CBD)
    body = spline([(34, 114), (60, 104), (110, 98), (160, 98), (190, 104), (204, 114), (192, 124), (160, 130), (110, 130), (60, 124), (34, 114)], 10)
    d.polygon(sc(body), fill=CB)
    shade(im, mask_of(blob(120, 100, 80, 4)), (130, 100, 76, 200), 3)
    d = ImageDraw.Draw(im)
    # the dark collar round the throat
    d.polygon(sc(spline([(160, 98), (172, 100), (176, 114), (172, 128), (160, 130), (156, 114), (160, 98)], 4)), fill=CC)
    d.polygon(sc([(70, 104), (64, 94), (56, 96), (60, 106)]), fill=CBD)                              # small dorsals far back
    d.polygon(sc([(52, 110), (48, 102), (42, 104), (44, 112)]), fill=CBD)
    d.polygon(sc(spline([(150, 126), (140, 138), (132, 136), (140, 126)], 4)), fill=CBD)
    # the sucking lips and the saw of lower teeth
    d.ellipse(sc([(194, 112), (210, 124)]), fill=(140, 100, 90, 255), outline=OL)
    for k in range(4):
        x = 196 + k * 3.4
        d.polygon(sc([(x, 122), (x + 1.7, 127), (x + 3.4, 122)]), fill=(246, 244, 232, 255))
    out = outlined(im)
    # the glowing belly: little blue-green lights all along it
    gl = new(); gd = ImageDraw.Draw(gl)
    for _ in range(110):
        x = rnd.uniform(40, 156); y = rnd.uniform(118, 128) + (x - 100) * -0.02
        if y > 128 - abs(x - 100) * 0.02: y -= 2
        r = rnd.uniform(0.6, 1.1)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(120, 255, 220, 255))
    m = mask_of(body)
    gl.putalpha(ImageChops.multiply(gl.getchannel('A'), m))
    out.alpha_composite(glow_of(gl, (120, 255, 220), 1.6, 1.2))
    out.alpha_composite(gl)
    od = ImageDraw.Draw(out)
    greeneye(od, 186, 108, 5.2)
    return out


def cookie_top():
    rnd = random.Random(4484)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 214 - i * 10) for i in range(20)]
    top, bot = tubei(spine, [6, 14, 24, 30, 32, 30, 26, 18])
    d.polygon(sc([(cx, 212), (cx - 16, 222), (cx - 12, 210), (cx, 200), (cx + 12, 210), (cx + 16, 222)]), fill=CBD)
    body = poly(top, bot)
    d.polygon(sc(body), fill=CB)
    col = new(); ImageDraw.Draw(col).rectangle(sc([(cx - 30, 46), (cx + 30, 60)]), fill=CC)        # the collar, across the body
    col.putalpha(ImageChops.multiply(col.getchannel('A'), mask_of(body))); im.alpha_composite(col); d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 160, 3, 8)), fill=CBD); d.polygon(sc(blob(cx, 180, 2.5, 6)), fill=CBD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 14, 62), (cx + s * 32, 76), (cx + s * 14, 80)]), fill=CBD)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): greeneye(od, cx + s * 10, 28, 4.2)
    return out


save_all('Fish_Pit_SixgillShark', sixgill(), sixgill_top())
save_all('Fish_Pit_Cookiecutter', cookie(), cookie_top())
print('ok')
