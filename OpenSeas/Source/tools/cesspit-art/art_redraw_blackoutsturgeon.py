# Redraw of two of the plainest creatures (fish visual overhaul, 13 Dec):
#   Fish_Pit_BlackoutShark      the blackout jaguar: black, swimming low with its legs paddling; a band of starlight across
#                               its flank shows its rosettes in faint blue and nowhere else; stars caught on its coat;
#                               eyes pale as the rim of an eclipse
#   Fish_Pit_AsphaltSturgeon    the asphalt sturgeon: a long tapering body coated in tar, glossy, with five rows of bony
#                               plates showing pale where the pitch has worn off, a shovel snout with four barbels, a
#                               shark's tail, and tar dripping from its belly
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_blackoutsturgeon.py "<mod>/Textures/OpenSeas"
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layersixlife.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the blackout jaguar (the drowned planetarium, at night)
JB, JB2, JR, JS = (22, 22, 30, 255), (40, 42, 58, 255), (70, 78, 110, 255), (150, 170, 230, 255)


def starlight(im, body_pts, rnd, band, n_stars, rosettes):
    # a band of starlight across the black: inside it the rosettes show, faint blue, and outside it nothing does
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(band), fill=(90, 110, 170, 120))
    lay = lay.filter(ImageFilter.GaussianBlur(6 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body_pts)))
    im.alpha_composite(lay)
    ros = new(); rd = ImageDraw.Draw(ros)
    for (x, y, r) in rosettes:
        for k in range(5):
            a = 2 * math.pi * k / 5 + rnd.uniform(-0.2, 0.2)
            px, py = x + math.cos(a) * r, y + math.sin(a) * r * 0.8
            rd.ellipse(sc([(px - r * 0.45, py - r * 0.35), (px + r * 0.45, py + r * 0.35)]), fill=JR)
        rd.ellipse(sc([(x - r * 0.35, y - r * 0.3), (x + r * 0.35, y + r * 0.3)]), fill=(56, 60, 86, 255))
    bm = Image.new('L', (W * S, W * S), 0); ImageDraw.Draw(bm).polygon(sc(band), fill=255)
    bm = bm.filter(ImageFilter.GaussianBlur(5 * S))
    ros.putalpha(ImageChops.multiply(ImageChops.multiply(ros.split()[3], bm), mask_of(body_pts)))
    im.alpha_composite(ros)
    # the stars it covers, caught on its wet coat
    st = new(); sd = ImageDraw.Draw(st)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n_stars):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.choice([0.6, 0.6, 0.9, 1.3])
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(230, 236, 255, 255))
        if r > 1: sd.line(sc([(x - r * 2.5, y), (x + r * 2.5, y)]), fill=(200, 214, 255, 200), width=max(1, int(0.4 * S))); sd.line(sc([(x, y - r * 2.5), (x, y + r * 2.5)]), fill=(200, 214, 255, 200), width=max(1, int(0.4 * S)))
    st.putalpha(ImageChops.multiply(st.split()[3], mask_of(body_pts)))
    im.alpha_composite(glow_of(st, (150, 170, 255), 1.2, 1.2))
    im.alpha_composite(st)


def eclipse_eye(d, im, x, y, r):
    # pale as the rim of an eclipse: a dark pupil disc with a white-gold corona round it
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r * 1.8, y - r * 1.8), (x + r * 1.8, y + r * 1.8)]), fill=(255, 236, 190, 200))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.4 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 244, 220, 255), outline=OL)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), fill=(8, 8, 14, 255))
    return d


def jaguar_side():
    rnd = random.Random(81)
    im = new(); d = ImageDraw.Draw(im)
    # the far legs paddling, the long tail trailing and curling up at its end
    for (x0, y0, x1, y1) in ((70, 118, 56, 150), (150, 118, 172, 148)):
        feeler(d, [(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2 + 4), (x1, y1)], JB2, 9)
    tail = spline([(176, 104), (196, 108), (212, 116), (220, 104), (214, 92)], 10)
    feeler(d, tail, JB, 7)
    # the body, long and low as it swims, and the heavy head
    spine = spline([(40, 98), (70, 92), (110, 94), (150, 96), (182, 102)], 10)
    top, bot = tubei(spine, [34, 40, 38, 36, 22])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=JB)
    head = blob(34, 96, 22, 18)
    d.polygon(sc(head), fill=JB)
    snout = blob(16, 104, 12, 9)
    d.polygon(sc(snout), fill=JB)
    allb = body + head
    shade(im, mask_of(blob(110, 112, 70, 10)), JB2[:3] + (200,), 6)
    # the band of starlight falling across its shoulders and flank
    band = [(92, 60), (108, 60), (130, 140), (114, 140)]
    ros = [(x, y, rnd.uniform(3.2, 4.4)) for x in range(56, 176, 11) for y in (86, 98, 110) if rnd.random() < 0.9]
    starlight(im, body, rnd, band, 40, ros)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc(head), outline=OL, width=int(1.1 * S)); d.polygon(sc(snout), outline=OL, width=int(1.1 * S))
    d.polygon(sc(blob(34, 96, 21, 17)), fill=JB); d.polygon(sc(blob(16, 104, 11, 8)), fill=JB)
    starlight(im, blob(28, 98, 26, 16), rnd, [(-10, 200), (-9, 200), (-8, 201), (-9, 201)], 6, [])
    d = ImageDraw.Draw(im)
    # the ears, flat back as it swims
    for (x, y) in ((44, 80), (36, 78)):
        d.polygon(sc([(x - 5, y + 3), (x + 2, y - 7), (x + 7, y + 4)]), fill=JB, outline=OL)
    # the near legs, paddling
    for (x0, y0, x1, y1) in ((80, 112, 70, 142), (160, 112, 182, 136)):
        feeler(d, [(x0, y0), ((x0 + x1) / 2 + 3, (y0 + y1) / 2), (x1, y1)], JB, 10)
        d.ellipse(sc([(x1 - 6, y1 - 4), (x1 + 6, y1 + 4)]), fill=JB, outline=OL)
    # nose, mouth, whiskers catching the light
    d.ellipse(sc([(4, 98), (10, 103)]), fill=(60, 50, 60, 255))
    d.line(sc([(8, 110), (22, 112)]), fill=OL, width=int(1 * S))
    for k in range(4):
        d.line(sc([(12, 106 + k * 1.5), (-4, 100 + k * 4)]), fill=(200, 210, 240, 200), width=max(1, int(0.5 * S)))
    d = eclipse_eye(d, im, 26, 92, 3.6)
    return outlined(im, 1.3)


def jaguar_top():
    rnd = random.Random(82)
    im = new(); d = ImageDraw.Draw(im)
    tail = spline([(112, 180), (106, 198), (116, 212), (128, 214)], 10)
    feeler(d, tail, JB, 7)
    for s in (1, -1):
        for (y0, y1) in ((70, 76), (150, 160)):
            feeler(d, [(112 + s * 14, y0), (112 + s * 30, y1), (112 + s * 38, y1 + 10)], JB, 9)
            d.ellipse(sc([(112 + s * 38 - 6, y1 + 6), (112 + s * 38 + 6, y1 + 16)]), fill=JB, outline=OL)
    spine = spline([(112, 56), (112, 90), (112, 130), (112, 178)], 10)
    top, bot = tubei(spine, [30, 36, 34, 18])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=JB)
    head = blob(112, 42, 18, 20)
    d.polygon(sc(head), fill=JB)
    ros = [(x, y, rnd.uniform(3, 4)) for x in (100, 112, 124) for y in range(66, 176, 11) if rnd.random() < 0.9]
    starlight(im, body, rnd, [(80, 104), (144, 92), (144, 106), (80, 118)], 30, ros)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S)); d.polygon(sc(head), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 8, 30), (112 + s * 16, 18), (112 + s * 18, 32)]), fill=JB, outline=OL)
    d.ellipse(sc([(108, 22), (116, 27)]), fill=(60, 50, 60, 255))
    for s in (1, -1):
        for k in range(3):
            d.line(sc([(112 + s * 5, 28 + k * 1.5), (112 + s * 22, 22 + k * 5)]), fill=(200, 210, 240, 200), width=max(1, int(0.5 * S)))
    d = eclipse_eye(d, im, 104, 38, 3.4); d = eclipse_eye(d, im, 120, 38, 3.4)
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the asphalt sturgeon (the tar pits)
TAR, TAR2, PLATE = (26, 24, 22, 255), (48, 44, 40, 255), (176, 164, 140, 255)


def tar_gloss(im, body_pts, rnd, n, horizontal=True):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), min(ys) + (max(ys) - min(ys)) * 0.45)
        l = rnd.uniform(6, 16)
        if horizontal: md.ellipse(sc([(x - l, y - 1.3), (x + l, y + 1.3)]), fill=(200, 196, 220, 150))
        else: md.ellipse(sc([(x - 1.3, y - l), (x + 1.3, y + l)]), fill=(200, 196, 220, 150))
    m = m.filter(ImageFilter.GaussianBlur(1.0 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def scute(d, x, y, r, a=0.0, col=PLATE):
    pts = [(x + math.cos(a + k * math.pi / 2) * r * (1.0 if k % 2 == 0 else 0.6), y + math.sin(a + k * math.pi / 2) * r * (1.0 if k % 2 == 0 else 0.6)) for k in range(4)]
    d.polygon(sc(pts), fill=col, outline=OL)
    d.line(sc([pts[0], pts[2]]), fill=(110, 100, 84, 255), width=max(1, int(0.6 * S)))


def sturgeon_side():
    rnd = random.Random(83)
    im = new(); d = ImageDraw.Draw(im)
    # the shark-like tail, the upper lobe long; the dorsal and anal fins far back; the pectoral and pelvic fins
    d.polygon(sc([(184, 104), (212, 74), (222, 72), (206, 104), (200, 118), (186, 114)]), fill=TAR2)
    d.polygon(sc([(160, 96), (172, 82), (180, 98)]), fill=TAR2)
    d.polygon(sc([(162, 114), (174, 126), (180, 112)]), fill=TAR2)
    # the long body, tapering, and the shovel snout
    spine = spline([(14, 112), (40, 108), (90, 102), (140, 104), (190, 106)], 10)
    top, bot = tubei(spine, [6, 26, 30, 22, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=TAR)
    shade(im, mask_of(blob(110, 120, 70, 6)), (70, 64, 56, 200), 5)
    tar_gloss(im, body, rnd, 14)
    d = ImageDraw.Draw(im)
    # the five rows of bony plates, pale where the tar has worn off them
    for k in range(13):
        x = 50 + k * 10.5
        y = spine[min(len(spine) - 1, int((x - 14) / 176 * len(spine)))][1]
        w = [w for w in [26, 30, 22]][0]
        scute(d, x, y - 12 + k * 0.4, 3.4, 0.0, PLATE if rnd.random() < 0.7 else (90, 84, 74, 255))
        scute(d, x + 4, y + 1, 2.4, 0.0, (150, 140, 120, 255) if rnd.random() < 0.6 else (80, 76, 66, 255))
        if k < 11: scute(d, x + 2, y + 10, 2.0, 0.0, (120, 110, 96, 255))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(56, 114), (78, 118), (70, 130)]), fill=TAR2, outline=OL)
    d.polygon(sc([(120, 116), (132, 124), (136, 114)]), fill=TAR2, outline=OL)
    # the gill cover, and the barbels hanging under the snout, the mouth behind them
    d.arc(sc([(38, 98), (58, 124)]), 290, 70, fill=OL, width=int(1 * S))
    for k in range(4):
        feeler(d, [(22 + k * 2.2, 114), (21 + k * 2.2, 120), (20 + k * 2.4, 124)], (150, 140, 120, 255), 0.8)
    d.line(sc([(30, 118), (36, 119)]), fill=OL, width=int(1.2 * S))
    eye(d, 34, 106, 2.6, iris=(70, 50, 20, 255))
    # tar running off it, drips hanging from its belly
    dr = new(); dd = ImageDraw.Draw(dr)
    for x in (96, 150):
        l = rnd.uniform(3, 5)
        yb = spine[min(len(spine) - 1, int((x - 14) / 176 * len(spine)))][1] + 12
        dd.polygon(sc([(x - 1.2, yb - 3), (x + 1.2, yb - 3), (x + 0.6, yb + l), (x - 0.6, yb + l)]), fill=TAR)
        dd.ellipse(sc([(x - 1.5, yb + l - 1.2), (x + 1.5, yb + l + 1.6)]), fill=TAR)
        dd.ellipse(sc([(x - 1.3, yb + l - 1), (x - 0.2, yb + l + 0.4)]), fill=(200, 196, 220, 200))
    im.alpha_composite(dr)
    return outlined(im, 1.3)


def sturgeon_top():
    rnd = random.Random(84)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 186), (98, 214), (112, 204), (120, 220)]), fill=TAR2)
    spine = spline([(112, 12), (112, 50), (112, 110), (112, 160), (112, 190)], 10)
    top, bot = tubei(spine, [6, 22, 26, 16, 6])
    body = top + bot[::-1]
    for s in (1, -1):
        d.polygon(sc([(112 + s * 10, 60), (112 + s * 30, 74), (112 + s * 12, 76)]), fill=TAR2, outline=OL)
        d.polygon(sc([(112 + s * 8, 130), (112 + s * 20, 142), (112 + s * 9, 144)]), fill=TAR2, outline=OL)
    d.polygon(sc(body), fill=TAR)
    tar_gloss(im, body, rnd, 12, horizontal=False)
    d = ImageDraw.Draw(im)
    for k in range(14):
        y = 44 + k * 10.5
        scute(d, 112, y, 3.6, math.pi / 2, PLATE if rnd.random() < 0.7 else (90, 84, 74, 255))
        w = 10 - abs(k - 5) * 0.5
        if k < 12:
            for s in (1, -1): scute(d, 112 + s * w, y + 4, 2.2, math.pi / 2, (130, 120, 104, 255) if rnd.random() < 0.6 else (80, 76, 66, 255))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    eye(d, 106, 36, 2.4, iris=(70, 50, 20, 255)); eye(d, 118, 36, 2.4, iris=(70, 50, 20, 255))
    return outlined(im, 1.2)


save_all('Fish_Pit_BlackoutShark', jaguar_side(), jaguar_top(), flip=True)
# redrawn in art_redraw592.py: save_all('Fish_Pit_AsphaltSturgeon', sturgeon_side(), sturgeon_top(), flip=True)
print('ok')
