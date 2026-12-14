# The stratum's new life, I (PitStratumLife.cs): four creatures for four places of the ninth layer.
#   Fish_Pit_TorchUsher     the drowned cinema's usher: a black splitfin flashlight fish, a torch of pale green light under
#                           each eye
#   Fish_Pit_Weatherfish    the drowned watermill's loach: long and brown with a dark side stripe, barbels round its mouth,
#                           meal dusted on its back
#   Fish_Pit_Ponyfish       the drowned lighthouse's ponyfish: a deep silver body with the lamp's light showing through a
#                           window in its side, a little tube mouth
#   Fish_Pit_GlassCatfish   the glass garden's glass catfish: a shoal of four, clear as glass, only the spine, the ribs and
#                           the little silver gut sac showing
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife1.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the usher: a splitfin flashlight fish (the drowned cinema)
UB, UBD, UBL = (34, 34, 42, 255), (14, 14, 20, 255), (80, 82, 96, 255)
TORCH = (190, 255, 230)


def torch_glow(im, x, y, r, a=200):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 2.6, y - r * 2.2), (x + r * 2.6, y + r * 2.2)]), fill=TORCH + (a // 2,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 1.2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(230, 255, 245, 255), outline=(90, 160, 140, 255))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.4), (x + r * 0.1, y)]), fill=(255, 255, 255, 255))


def usher_side():
    rnd = random.Random(111)
    im = new(); d = ImageDraw.Draw(im)
    FIN = (24, 24, 32, 230)
    d.polygon(sc([(170, 108), (206, 80), (198, 110), (206, 140), (170, 118)]), fill=FIN)
    d.polygon(sc(smooth([(70, 82), (90, 60), (104, 64), (110, 84)], 5)), fill=FIN)
    d.polygon(sc(smooth([(120, 84), (140, 64), (156, 70), (160, 92)], 5)), fill=FIN)
    d.polygon(sc(smooth([(124, 132), (144, 152), (158, 146), (160, 124)], 5)), fill=FIN)
    body = smooth([(24, 104), (40, 82), (80, 74), (130, 78), (172, 100), (172, 118), (130, 140), (80, 144), (40, 136), (24, 116)], 8)
    d.polygon(sc(body), fill=UB)
    shade(im, mask_of(blob(100, 84, 60, 8)), UBL[:3] + (120,), 6)
    d = ImageDraw.Draw(im)
    for k in range(11):
        for j in range(5):
            x = 62 + k * 10 + (j % 2) * 5; y = 86 + j * 10
            if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
                d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=(70, 72, 90, 160), width=int(0.6 * S))
    # the lateral line, pale, like the edge of a seat row in the dark
    d.line(sc(spline([(52, 96), (100, 92), (160, 104)], 8)), fill=(110, 116, 140, 200), width=int(0.9 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    eye(d, 44, 96, 6, iris=(20, 20, 24, 255))
    # the torch under the eye, bean-shaped, shining
    torch_glow(im, 42, 112, 6.5)
    d = ImageDraw.Draw(im)
    d.line(sc([(22, 108), (32, 112)]), fill=OL, width=int(1.1 * S))
    return outlined(im, 1.3)


def usher_top():
    im = new(); d = ImageDraw.Draw(im)
    FIN = (24, 24, 32, 230)
    d.polygon(sc([(112, 168), (92, 204), (112, 194), (132, 204)]), fill=FIN)
    spine = spline([(112, 24), (112, 70), (112, 130), (112, 176)], 10)
    top, bot = tubei(spine, [20, 34, 24, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=UB)
    shade(im, mask_of(blob(112, 100, 4, 70)), UBL[:3] + (120,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        eye(d, 112 + s * 12, 38, 5, iris=(20, 20, 24, 255))
        torch_glow(im, 112 + s * 15, 50, 4.6)
        d = ImageDraw.Draw(im)
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the weatherfish: a loach (the drowned watermill)
WL, WLD, WLB, WLS = (150, 116, 70, 255), (92, 66, 38, 255), (226, 204, 160, 255), (60, 42, 26, 255)


def loach_side():
    rnd = random.Random(112)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(188, 108), (214, 96), (216, 112), (214, 126), (188, 116)], 4)), fill=WLD)
    d.polygon(sc(smooth([(120, 96), (140, 90), (176, 98), (176, 104)], 4) + [(120, 104)]), fill=(140, 106, 64, 220))
    spine = spline([(20, 110), (60, 108), (120, 108), (190, 112)], 12)
    top, bot = tubei(spine, [18, 26, 24, 12])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=WL)
    shade(im, mask_of(blob(110, 120, 80, 5)), WLB[:3] + (220,), 4)
    mottle(im, body, rnd, 80, [WLS[:3] + (170,), (110, 80, 46, 150)], 1.2, 3)
    d = ImageDraw.Draw(im)
    # the dark stripe down its side, and the meal dusted on its back
    d.line(sc(spline([(34, 108), (100, 106), (186, 112)], 10)), fill=(70, 48, 28, 200), width=int(2.4 * S))
    for _ in range(40):
        x, y = rnd.uniform(40, 180), rnd.uniform(97, 104)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(250, 244, 226, 230))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(58, 116), (76, 112), (72, 126)]), fill=(140, 106, 64, 220), outline=OL)
    # the barbels round its mouth
    for (dx, dy) in ((-10, 4), (-12, 8), (-8, 10), (-6, 12), (-12, 0)):
        d.line(sc([(22, 112), (22 + dx, 112 + dy)]), fill=OL, width=int(1.6 * S))
        d.line(sc([(22, 112), (22 + dx, 112 + dy)]), fill=(200, 170, 120, 255), width=int(0.8 * S))
    eye(d, 32, 104, 3, iris=(30, 20, 10, 255))
    return outlined(im, 1.3)


def loach_top():
    rnd = random.Random(113)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(112, 186), (100, 214), (112, 208), (124, 214)], 4)), fill=WLD)
    spine = spline([(112, 16), (112, 60), (114, 120), (110, 190)], 12)
    top, bot = tubei(spine, [12, 20, 18, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=WL)
    mottle(im, body, rnd, 60, [WLS[:3] + (170,)], 1.2, 2.8)
    d = ImageDraw.Draw(im)
    for _ in range(30):
        x, y = rnd.uniform(106, 118), rnd.uniform(30, 180)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(250, 244, 226, 230))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        for k in range(3):
            d.line(sc([(112 + s * 3, 18), (112 + s * (8 + k * 3), 8 + k * 4)]), fill=OL, width=int(1.4 * S))
        eye(d, 112 + s * 6, 26, 2.2, iris=(30, 20, 10, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the ponyfish (the drowned lighthouse)
PS, PSD, PSL = (206, 212, 220, 255), (120, 128, 140, 255), (246, 250, 255, 255)
LAMP = (255, 236, 160)


def pony_side():
    rnd = random.Random(114)
    im = new(); d = ImageDraw.Draw(im)
    FIN = (200, 206, 214, 200)
    d.polygon(sc([(164, 106), (200, 80), (192, 108), (200, 136), (164, 116)]), fill=FIN)
    d.polygon(sc(smooth([(80, 70), (104, 48), (120, 54), (140, 80)], 5)), fill=FIN)
    d.polygon(sc(smooth([(100, 140), (124, 160), (140, 152), (148, 130)], 5)), fill=FIN)
    # a deep, compressed silver body; a little tube mouth that can shoot out
    body = smooth([(26, 104), (44, 78), (90, 64), (140, 78), (168, 104), (168, 116), (140, 140), (90, 152), (44, 136), (26, 114)], 8)
    d.polygon(sc(body), fill=PS)
    shade(im, mask_of(blob(96, 74, 60, 8)), PSD[:3] + (180,), 6)
    # the window in its side, and the light inside it
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(70, 104), (130, 140)]), fill=LAMP + (200,))
    g = g.filter(ImageFilter.GaussianBlur(6 * S)); g.putalpha(ImageChops.multiply(g.split()[3], mask_of(body))); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for k in range(10):
        for j in range(6):
            x = 50 + k * 11 + (j % 2) * 5; y = 76 + j * 11
            if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
                d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=(140, 150, 166, 120), width=int(0.6 * S))
    # the lamp's beam, faint, out across the fish
    beam = new(); ImageDraw.Draw(beam).polygon(sc([(100, 122), (168, 100), (168, 140)]), fill=LAMP + (90,))
    beam = beam.filter(ImageFilter.GaussianBlur(3 * S)); beam.putalpha(ImageChops.multiply(beam.split()[3], mask_of(body))); im.alpha_composite(beam)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc(smooth([(28, 102), (18, 104), (16, 110), (20, 114), (28, 114)], 3)), fill=PSD, outline=OL)
    d.line(sc([(17, 109), (24, 109)]), fill=OL, width=int(0.9 * S))
    eye(d, 46, 96, 7, iris=(20, 22, 30, 255))
    return outlined(im, 1.3)


def pony_top():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 170), (92, 204), (112, 194), (132, 204)]), fill=(200, 206, 214, 200))
    spine = spline([(112, 20), (112, 70), (112, 130), (112, 176)], 10)
    top, bot = tubei(spine, [8, 18, 14, 6])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=PS)
    g = new(); ImageDraw.Draw(g).ellipse(sc([(100, 90), (124, 140)]), fill=LAMP + (190,))
    g = g.filter(ImageFilter.GaussianBlur(4 * S)); g.putalpha(ImageChops.multiply(g.split()[3], mask_of(body))); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1): eye(d, 112 + s * 7, 38, 4.4, iris=(20, 22, 30, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the glass catfish (the glass garden)
def glass_one(im, ox, oy, sc_, rnd):
    T_ = lambda pts: [(ox + x * sc_, oy + y * sc_) for x, y in pts]
    d = ImageDraw.Draw(im)
    body = T_(smooth([(0, 0), (10, -6), (40, -6), (74, -2), (80, 0), (74, 3), (40, 8), (10, 7)], 5))
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(body), fill=(214, 236, 240, 90), outline=(120, 170, 180, 220))
    # the long anal fin, clear, the forked tail
    ld.polygon(sc(T_([(20, 7), (74, 3), (70, 10), (24, 12)])), fill=(214, 236, 240, 60), outline=(140, 190, 200, 160))
    ld.polygon(sc(T_([(76, 0), (90, -6), (86, 0), (90, 6)])), fill=(214, 236, 240, 80), outline=(120, 170, 180, 200))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the spine and ribs showing, and the little silver gut sac behind the head
    d.line(sc(T_([(8, 0), (78, 0)])), fill=(160, 170, 180, 230), width=max(1, int(0.9 * S * sc_)))
    for k in range(14):
        x = 14 + k * 4.4
        d.line(sc(T_([(x, -4), (x + 1.5, 0), (x, 4)])), fill=(170, 180, 190, 160), width=max(1, int(0.5 * S)))
    d.ellipse(sc(T_([(6, -2), (16, 5)])), fill=(226, 230, 238, 240), outline=(120, 130, 140, 255))
    d.ellipse(sc(T_([(1, -3), (6, 1)])), fill=(20, 22, 26, 255))
    d.line(sc(T_([(0, 1), (-6, -4)])), fill=(140, 180, 190, 220), width=max(1, int(0.6 * S)))
    d.line(sc(T_([(0, 1), (-6, 4)])), fill=(140, 180, 190, 220), width=max(1, int(0.6 * S)))


def glass_side():
    rnd = random.Random(115)
    im = new()
    for (x, y, s) in ((30, 60, 1.6), (54, 104, 1.8), (28, 148, 1.5), (90, 136, 1.2)):
        glass_one(im, x, y, s, rnd)
    return outlined(im, 0.6)


def glass_top():
    rnd = random.Random(116)
    im = new(); d = ImageDraw.Draw(im)
    for (x, y) in ((80, 40), (130, 70), (90, 110), (140, 140)):
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.polygon(sc(smooth([(x, y), (x + 5, y + 14), (x + 3, y + 60), (x, y + 66), (x - 3, y + 60), (x - 5, y + 14)], 4)), fill=(214, 236, 240, 90), outline=(120, 170, 180, 220))
        im.alpha_composite(lay)
        d = ImageDraw.Draw(im)
        d.line(sc([(x, y + 6), (x, y + 62)]), fill=(160, 170, 180, 230), width=int(0.9 * S))
        d.ellipse(sc([(x - 4, y + 6), (x + 4, y + 16)]), fill=(226, 230, 238, 240), outline=(120, 130, 140, 255))
        for s in (1, -1): d.ellipse(sc([(x + s * 4 - 1.6, y + 2), (x + s * 4 + 1.6, y + 5)]), fill=(20, 22, 26, 255))
    return outlined(im, 0.6)


save_all('Fish_Pit_TorchUsher', usher_side(), usher_top(), flip=True)
save_all('Fish_Pit_Weatherfish', loach_side(), loach_top(), flip=True)
save_all('Fish_Pit_Ponyfish', pony_side(), pony_top(), flip=True)
save_all('Fish_Pit_GlassCatfish', glass_side(), glass_top(), flip=True)
print('ok')
