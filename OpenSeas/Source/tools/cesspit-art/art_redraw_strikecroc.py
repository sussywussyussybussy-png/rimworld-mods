# Fish redraws (13 Dec, cloud): two of the dullest dark creatures, drawn again with something to look at.
#   Fish_Pit_StrikeShark   the strike Cape buffalo of the drowned bowling alley: a black buffalo round and glossy as a
#                          bowling ball, the shine of the lane lights on its flank, its horns meeting in a boss across its
#                          brow drilled with three finger holes, a ridge of wet hair along the hump, legs paddling
#   Fish_Pit_TarCroc       the tar crocodile: a sea crocodile from before people, long toothed jaws, paddles for legs
#                          and a crescent fin at the end of a down-turned tail, black-brown under a skin of wet tar that
#                          shines and runs off it in drips and strings, only its amber eyes clean
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128 (east faces right)
#   python art_redraw_strikecroc.py "<mod>/Textures/OpenSeas"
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






def gloss(im, mask_pts, cx, cy, rx, ry, a=200):
    # a hard shine, like the lane lights on a bowling ball
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(255, 255, 255, a))
    lay = lay.filter(ImageFilter.GaussianBlur(1.2 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(mask_pts)))
    im.alpha_composite(lay)


# ---------------------------------------------------------------- the strike Cape buffalo
BF, BF2, BFL, HORN, HORN2 = (40, 38, 44, 255), (18, 16, 22, 255), (96, 96, 116, 255), (120, 104, 84, 255), (70, 58, 46, 255)


def buffalo_side():
    rnd = random.Random(81)
    im = new(); d = ImageDraw.Draw(im)
    # the far legs, darker, paddling
    for (x, a) in ((70, 0.5), (142, -0.4)):
        leg = spline([(x, 128), (x + 6 * math.sin(a), 152), (x - 4 + 10 * math.sin(a), 176)], 8)
        top, bot = tubei(leg, [16, 12, 10])
        d.polygon(sc(top + bot[::-1]), fill=BF2)
        d.ellipse(sc([(x - 10 + 10 * math.sin(a), 170), (x + 4 + 10 * math.sin(a), 182)]), fill=(30, 30, 34, 255))
    # the round body with the hump, the tail
    body = blob(110, 112, 70, 40, 120, lambda t: 1.0 + 0.12 * max(0.0, math.sin(t + 1.9)) ** 3)
    d.line(sc(spline([(40, 100), (24, 118), (22, 140)], 8)), fill=OL, width=int(4 * S))
    d.line(sc(spline([(40, 100), (24, 118), (22, 140)], 8)), fill=BF, width=int(2.4 * S))
    d.ellipse(sc([(16, 136), (28, 152)]), fill=BF2, outline=OL)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(110, 140, 64, 14)), BF2[:3] + (230,), 8)
    shade(im, mask_of(blob(100, 90, 50, 14)), BFL[:3] + (150,), 10)
    gloss(im, body, 90, 88, 12, 4, 120)
    gloss(im, body, 80, 90, 3, 2, 230)
    # a lane light's reflection running along the flank, as down a polished ball
    lay = new(); ldd = ImageDraw.Draw(lay)
    ldd.arc(sc([(52, 82), (168, 146)]), 200, 260, fill=(200, 210, 255, 150), width=int(2 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the ridge of wet hair along the hump
    for k in range(14):
        x = 70 + k * 5.5
        yb = 112 - 40 * math.sqrt(max(0.0, 1 - ((x - 110) / 72.0) ** 2)) - 3
        d.line(sc([(x, yb + 4), (x - 2, yb - 1 - rnd.uniform(0, 2))]), fill=BF2, width=int(2.0 * S))
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the near legs
    for (x, a) in ((84, -0.3), (154, 0.5)):
        leg = spline([(x, 130), (x + 6 * math.sin(a), 154), (x + 10 * math.sin(a), 178)], 8)
        top, bot = tubei(leg, [20, 14, 12])
        d.polygon(sc(top + bot[::-1]), fill=BF, outline=OL)
        hx = x + 10 * math.sin(a)
        d.polygon(sc([(hx - 8, 176), (hx + 8, 176), (hx + 9, 186), (hx - 9, 186)]), fill=(30, 30, 34, 255), outline=OL)
        d.line(sc([(hx, 178), (hx, 186)]), fill=OL, width=int(1 * S))
    # the head, low and forward, to the right
    head = blob(184, 126, 24, 20, 60, lambda t: 1.0 + 0.18 * max(0.0, math.cos(t)) ** 2)
    d.polygon(sc(head), fill=BF, outline=OL)
    gloss(im, head, 178, 116, 8, 4, 170)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(198, 128), (214, 146)]), fill=(56, 50, 56, 255), outline=OL)             # the muzzle
    d.ellipse(sc([(206, 132), (210, 136)]), fill=OL)
    # the ear, drooping, fringed
    d.polygon(sc([(168, 118), (146, 126), (150, 134), (170, 128)]), fill=BF2, outline=OL)
    # the horns: a great boss across the brow drilled with three finger holes, sweeping down and out, then up
    d.polygon(sc(spline([(160, 98), (180, 92), (196, 98), (192, 108), (176, 108), (160, 108)], 6)), fill=HORN, outline=OL)
    horn = spline([(160, 104), (140, 112), (128, 132), (136, 150), (152, 152)], 10)
    top, bot = tubei(horn, [14, 12, 9, 6, 2])
    d.polygon(sc(top + bot[::-1]), fill=HORN, outline=OL)
    shade(im, mask_of(top + bot[::-1]), HORN2[:3] + (200,), 3)
    d = ImageDraw.Draw(im)
    for k in range(5):
        x = 164 + k * 6
        d.arc(sc([(x - 4, 94), (x + 4, 108)]), 100, 260, fill=HORN2, width=int(0.8 * S))
    for (hx, hy, r) in ((176, 99, 2.4), (184, 99, 2.4), (180, 104.5, 2.8)):
        d.ellipse(sc([(hx - r, hy - r * 0.8), (hx + r, hy + r * 0.8)]), fill=(26, 20, 16, 255))
    eye(d, 186, 118, 3.4, iris=(140, 30, 20, 255))
    return outlined(im, 1.3)


def buffalo_top():
    rnd = random.Random(82)
    im = new(); d = ImageDraw.Draw(im)
    for (x, y, s) in ((78, 96, -1), (146, 96, 1), (80, 160, -1), (144, 160, 1)):
        leg = spline([(x, y), (x + s * 20, y + 6), (x + s * 34, y + 2)], 8)
        top, bot = tubei(leg, [18, 14, 11])
        d.polygon(sc(top + bot[::-1]), fill=BF, outline=OL)
    d.line(sc(spline([(112, 186), (108, 202), (112, 214)], 8)), fill=OL, width=int(4 * S))
    d.line(sc(spline([(112, 186), (108, 202), (112, 214)], 8)), fill=BF, width=int(2.4 * S))
    body = blob(112, 128, 46, 62)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(112, 128, 10, 56)), BF2[:3] + (200,), 6)
    gloss(im, body, 96, 106, 4, 12, 120)
    d = ImageDraw.Draw(im)
    for k in range(12):
        y = 80 + k * 7
        d.line(sc([(112 + rnd.uniform(-2, 2), y), (112 + rnd.uniform(-4, 4), y - 6)]), fill=BF2, width=int(2.2 * S))
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    head = blob(112, 54, 22, 24)
    d.polygon(sc(head), fill=BF, outline=OL)
    d.ellipse(sc([(100, 24), (124, 42)]), fill=(56, 50, 56, 255), outline=OL)
    # the horns from above: the boss, the sweep down and out and the points turned up and back
    d.polygon(sc(spline([(92, 58), (112, 52), (132, 58), (128, 68), (112, 66), (96, 68)], 6)), fill=HORN, outline=OL)
    for s in (1, -1):
        horn = spline([(112 + s * 18, 62), (112 + s * 40, 66), (112 + s * 54, 56), (112 + s * 52, 40)], 10)
        top, bot = tubei(horn, [12, 10, 6, 2])
        d.polygon(sc(top + bot[::-1]), fill=HORN, outline=OL)
    for (hx, hy, r) in ((106, 58, 2.4), (118, 58, 2.4), (112, 63, 2.8)):
        d.ellipse(sc([(hx - r, hy - r * 0.8), (hx + r, hy + r * 0.8)]), fill=(26, 20, 16, 255))
    eye(d, 98, 46, 2.8, iris=(140, 30, 20, 255)); eye(d, 126, 46, 2.8, iris=(140, 30, 20, 255))
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the tar crocodile
TC, TC2, TCL, TAR = (58, 46, 36, 255), (24, 18, 14, 255), (118, 96, 72, 255), (14, 10, 8, 255)
AMBER = (236, 164, 40, 255)


def tar_drips(im, edge_pts, rnd, n, lo=4, hi=14):
    d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y = edge_pts[rnd.randint(0, len(edge_pts) - 1)]
        l = rnd.uniform(lo, hi); w = rnd.uniform(1.6, 3.2)
        d.polygon(sc([(x - w, y - 1), (x + w, y - 1), (x + w * 0.5, y + l * 0.7), (x, y + l), (x - w * 0.5, y + l * 0.7)]), fill=TAR)
        d.ellipse(sc([(x - w * 0.9, y + l - w * 0.9), (x + w * 0.9, y + l + w * 0.9)]), fill=TAR)
        d.line(sc([(x - w * 0.3, y + 1), (x - w * 0.2, y + l * 0.6)]), fill=(150, 130, 110, 200), width=max(1, int(0.6 * S)))


def tar_sheen(im, pts, rnd, n):
    lay = new(); ld = ImageDraw.Draw(lay)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        l = rnd.uniform(4, 12)
        ld.line(sc([(x, y), (x + l, y - rnd.uniform(-1, 2))]), fill=(240, 226, 200, 220), width=int(1.3 * S))
    lay = lay.filter(ImageFilter.GaussianBlur(0.5 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(pts)))
    im.alpha_composite(lay)


def croc_side():
    rnd = random.Random(83)
    im = new(); d = ImageDraw.Draw(im)
    # the far paddles
    d.polygon(sc(spline([(140, 114), (120, 126), (104, 132), (116, 134), (146, 120)], 6)), fill=TC2)
    d.polygon(sc(spline([(84, 112), (64, 124), (50, 130), (62, 132), (90, 118)], 6)), fill=TC2)
    # the long body: tail to the left, ending in a down-turned crescent fin; head and long jaws to the right
    spine = spline([(14, 112), (40, 104), (80, 100), (120, 102), (150, 104), (176, 104), (214, 106)], 10)
    top, bot = tubei(spine, [6, 16, 30, 34, 24, 16, 8])
    body = top + bot[::-1]
    # the tail fin: the spine bends down into the lower lobe, an upper lobe of skin above
    d.polygon(sc(spline([(36, 108), (14, 70), (20, 98), (16, 108), (4, 148), (36, 116)], 6)), fill=TC, outline=OL)
    d.polygon(sc(body), fill=TC)
    shade(im, mask_of(blob(100, 90, 90, 8)), TC2[:3] + (230,), 6)
    shade(im, mask_of(blob(100, 116, 70, 6)), TCL[:3] + (150,), 5)
    mottle(im, body, rnd, 50, [TAR[:3] + (170,), (90, 70, 52, 140)], 2, 6)
    tar_sheen(im, body, rnd, 26)
    d = ImageDraw.Draw(im)
    # the scutes along the back
    for k in range(12):
        x = 54 + k * 9
        y = 100 - 17 + abs(k - 6) * 0.6
        d.polygon(sc([(x - 3, y + 3), (x, y - 2), (x + 3, y + 3)]), fill=TC2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the jaws, long and narrow, a little open, toothed
    d.polygon(sc([(176, 100), (222, 98), (222, 103), (178, 106)]), fill=TC, outline=OL)
    d.polygon(sc([(176, 110), (220, 108), (218, 113), (176, 116)]), fill=TC, outline=OL)
    for k in range(9):
        x = 182 + k * 4.4
        d.polygon(sc([(x, 104), (x + 1.2, 108.5), (x + 2.4, 104)]), fill=(240, 232, 210, 255))
        d.polygon(sc([(x + 2, 109.5), (x + 3.2, 105.5), (x + 4.4, 109.5)]), fill=(240, 232, 210, 255))
    # the near paddles
    d.polygon(sc(spline([(150, 116), (134, 130), (114, 140), (130, 142), (156, 122)], 6)), fill=TC, outline=OL)
    d.polygon(sc(spline([(94, 114), (78, 128), (58, 138), (74, 140), (100, 120)], 6)), fill=TC, outline=OL)
    # tar running off it in drips and strings
    tar_drips(im, bot[8:-8:3], rnd, 9, 3, 7)
    d = ImageDraw.Draw(im)
    # only the eye clean: amber, slit-pupilled, on a raised socket
    d.ellipse(sc([(166, 90), (180, 100)]), fill=TC2, outline=OL)
    d.ellipse(sc([(168, 91), (178, 99)]), fill=AMBER)
    d.line(sc([(173, 91.5), (173, 98.5)]), fill=OL, width=int(1.2 * S))
    d.ellipse(sc([(169, 92), (172, 94.5)]), fill=(255, 255, 230, 230))
    return outlined(im, 1.3)


def croc_top():
    rnd = random.Random(84)
    im = new(); d = ImageDraw.Draw(im)
    for (y, s, l) in ((86, 1, 22), (86, -1, 22), (140, 1, 18), (140, -1, 18)):
        d.polygon(sc(spline([(112 + s * 10, y), (112 + s * (l + 10), y + 6), (112 + s * (l + 18), y + 18), (112 + s * (l + 4), y + 14), (112 + s * 8, y + 10)], 6)), fill=TC, outline=OL)
    spine = spline([(112, 8), (112, 40), (112, 80), (112, 120), (112, 160), (112, 196), (112, 212)], 10)
    top, bot = tubei(spine, [6, 10, 28, 30, 20, 10, 4])
    body = top + bot[::-1]
    d.polygon(sc([(112, 200), (98, 216), (112, 212), (126, 216)]), fill=TC2, outline=OL)
    d.polygon(sc(body), fill=TC)
    shade(im, mask_of(blob(112, 110, 6, 90)), TC2[:3] + (230,), 4)
    mottle(im, body, rnd, 40, [TAR[:3] + (170,), (90, 70, 52, 140)], 2, 5)
    tar_sheen(im, body, rnd, 20)
    d = ImageDraw.Draw(im)
    for k in range(14):
        y = 66 + k * 9
        d.polygon(sc([(109, y), (112, y - 4), (115, y)]), fill=TC2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        d.ellipse(sc([(112 + s * 9 - 5, 46), (112 + s * 9 + 5, 56)]), fill=TC2, outline=OL)
        d.ellipse(sc([(112 + s * 9 - 3.5, 47.5), (112 + s * 9 + 3.5, 54.5)]), fill=AMBER)
        d.line(sc([(112 + s * 9, 47.5), (112 + s * 9, 54.5)]), fill=OL, width=int(1.0 * S))
    # tar pooled and running off its flanks
    edge = [p for p in top[10:-10:4]] + [p for p in bot[10:-10:4]]
    tar_drips(im, edge, rnd, 8, 3, 8)
    return outlined(im, 1.3)


save_all('Fish_Pit_StrikeShark', buffalo_side(), buffalo_top())
# redrawn in art_redraw593.py: save_all('Fish_Pit_TarCroc', croc_side(), croc_top())
print('ok')
