# Layer eight's new life (PitLayerEightLife.cs): four creatures, one for each of the eighth layer's seasons.
#   Fish_Pit_Snailfish      a snailfish of the unbottom: pink, soft and half see-through, a big tadpole head, a body
#                           trailing into a fringe of fin, the spine and heart showing through
#   Fish_Pit_BaskingShark   a basking shark: grey-brown and mottled, its mouth hanging open as wide as a door and white
#                           inside, ribbed with rakers, the gill slits almost all the way round the throat
#   Fish_Pit_CirclePuffer   a circle puffer: a small brown pufferfish spotted all over with white, with a parrot's beak
#   Fish_Pit_Mouthbrooder   a mouthbrooder: a little ember-red cardinalfish with a big gold eye, its throat bulging
#                           with the gold eggs it keeps there
#   python art_layereightlife.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the snailfish (the unbottom, by day)
SN, SND, SNL = (236, 176, 190, 200), (196, 120, 146, 220), (255, 226, 232, 230)


def see_through(im, body, rnd):
    # the spine, the heart and the gut showing through the soft pink
    m = new(); md = ImageDraw.Draw(m)
    md.line(sc(spline([(70, 106), (110, 108), (150, 112), (196, 118)], 10)), fill=(150, 80, 110, 150), width=int(2.4 * S))
    for k in range(16):
        x = 76 + k * 7.4
        y = 106 + (x - 70) * 0.09
        md.line(sc([(x, y - 6), (x + 2, y + 6)]), fill=(150, 80, 110, 90), width=int(0.9 * S))
    md.ellipse(sc([(52, 116), (66, 128)]), fill=(200, 60, 80, 170))
    md.ellipse(sc([(62, 108), (92, 126)]), fill=(170, 120, 90, 120))
    m = m.filter(ImageFilter.GaussianBlur(1.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def snail_side():
    rnd = random.Random(81)
    im = new(); d = ImageDraw.Draw(im)
    # the long fringe of fin above and below, running back into the tail
    fin = smooth([(60, 84), (110, 86), (170, 98), (214, 116), (170, 128), (110, 136), (70, 136)], 8)
    d.polygon(sc(fin), fill=(240, 196, 206, 130))
    fm = new(); fd = ImageDraw.Draw(fm)
    for k in range(26):
        x = 66 + k * 5.6
        fd.line(sc([(x, 90 + k * 0.6), (x + 3, 102 + k * 0.4)]), fill=(200, 130, 150, 120), width=int(0.6 * S))
        fd.line(sc([(x, 132 - k * 0.2), (x + 3, 122 - k * 0.1)]), fill=(200, 130, 150, 120), width=int(0.6 * S))
    fm.putalpha(ImageChops.multiply(fm.split()[3], mask_of(fin)))
    im.alpha_composite(fm)
    d = ImageDraw.Draw(im)
    # the big round tadpole head and the body trailing away
    spine = spline([(20, 108), (44, 108), (80, 108), (130, 110), (180, 114), (210, 116)], 10)
    top, bot = tubei(spine, [30, 52, 40, 24, 10, 2])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=SN)
    see_through(im, body, rnd)
    shade(im, mask_of(blob(60, 92, 36, 10)), SNL[:3] + (200,), 6)
    shade(im, mask_of(blob(100, 126, 60, 6)), SND[:3] + (140,), 5)
    mottle(im, body, rnd, 22, [(255, 240, 244, 90), (200, 130, 150, 70)], 1.2, 2.6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=(120, 60, 80, 255), width=int(1 * S))
    # the little sucker disc under the throat, the pectoral fan, the gill slit
    d.ellipse(sc([(36, 128), (52, 136)]), fill=(250, 210, 220, 220), outline=(120, 60, 80, 255))
    d.polygon(sc([(58, 114), (84, 100), (92, 124), (70, 134)]), fill=(246, 206, 216, 170), outline=(140, 80, 100, 200))
    d.arc(sc([(44, 92), (64, 128)]), 300, 60, fill=(140, 70, 90, 220), width=int(1 * S))
    d.arc(sc([(14, 104), (32, 118)]), 20, 120, fill=(110, 50, 70, 255), width=int(1 * S))
    # the tiny dark eye
    d.ellipse(sc([(26, 96), (33, 103)]), fill=(20, 14, 20, 255))
    d.ellipse(sc([(27, 97), (29, 99)]), fill=(255, 255, 255, 220))
    return outlined(im, 1.2)


def snail_top():
    rnd = random.Random(82)
    im = new(); d = ImageDraw.Draw(im)
    fin = smooth([(112, 70), (122, 120), (118, 200), (112, 214), (106, 200), (102, 120), (112, 70)], 6)
    d.polygon(sc(fin), fill=(240, 196, 206, 120))
    spine = spline([(112, 20), (112, 50), (112, 100), (112, 160), (112, 208)], 10)
    top, bot = tubei(spine, [30, 56, 34, 16, 2])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=SN)
    m = new(); md = ImageDraw.Draw(m)
    md.line(sc([(112, 60), (112, 200)]), fill=(150, 80, 110, 150), width=int(2.4 * S))
    md.ellipse(sc([(102, 56), (122, 80)]), fill=(170, 120, 90, 110))
    m = m.filter(ImageFilter.GaussianBlur(1.4 * S)); m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    shade(im, mask_of(blob(112, 44, 16, 14)), SNL[:3] + (200,), 6)
    mottle(im, body, rnd, 14, [(255, 240, 244, 90)], 1.2, 2.6)
    d = ImageDraw.Draw(im)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 20, 56), (112 + s * 44, 68), (112 + s * 22, 80)]), fill=(246, 206, 216, 170), outline=(140, 80, 100, 200))
    d.polygon(sc(body), outline=(120, 60, 80, 255), width=int(1 * S))
    for s in (1, -1):
        d.ellipse(sc([(112 + s * 10 - 3, 30), (112 + s * 10 + 3, 36)]), fill=(20, 14, 20, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the basking shark (the leviathan's road, at night)
BS, BSD, BSL, BSM = (124, 116, 104, 255), (78, 72, 66, 255), (176, 168, 156, 255), (240, 236, 228, 255)


def basker_side():
    rnd = random.Random(83)
    im = new(); d = ImageDraw.Draw(im)
    # the crescent tail, tall; the great triangle of the first back fin
    d.polygon(sc(smooth([(186, 106), (206, 70), (218, 54), (214, 84), (210, 112), (216, 146), (204, 136), (186, 118)], 6)), fill=BSD)
    d.polygon(sc(smooth([(92, 80), (110, 40), (118, 34), (132, 78)], 5)), fill=BSD)
    d.polygon(sc([(160, 92), (166, 82), (172, 96)]), fill=BSD)
    d.polygon(sc([(84, 126), (100, 150), (114, 152), (106, 126)]), fill=BSD)
    # the long body, the snout pointed, the mouth hanging wide open
    spine = spline([(12, 96), (40, 98), (90, 100), (150, 104), (192, 110)], 10)
    top, bot = tubei(spine, [12, 46, 52, 32, 10])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BS)
    # the lower jaw hanging down, open as wide as a door
    jaw = smooth([(12, 100), (40, 108), (58, 118), (54, 152), (40, 160), (20, 150), (10, 126)], 6)
    d.polygon(sc(jaw), fill=BS)
    shade(im, mask_of(blob(100, 82, 80, 12)), BSD[:3] + (220,), 8)
    shade(im, mask_of(blob(110, 120, 70, 8)), BSL[:3] + (200,), 6)
    mottle(im, body, rnd, 40, [(96, 90, 82, 120), (168, 160, 148, 90)], 1.6, 4)
    d = ImageDraw.Draw(im)
    # the open mouth: a great white cavern ribbed with gill rakers
    mouth = smooth([(14, 102), (32, 104), (48, 112), (50, 140), (40, 152), (22, 144), (14, 124)], 6)
    d.polygon(sc(mouth), fill=BSM)
    shade(im, mask_of(blob(44, 128, 8, 18)), (60, 40, 50, 255), 5)
    d = ImageDraw.Draw(im)
    for k in range(7):
        y = 110 + k * 5.4
        d.arc(sc([(24 + k * 0.6, y - 4), (50, y + 4)]), 160, 260, fill=(170, 130, 130, 230), width=int(1 * S))
    d.polygon(sc(mouth), outline=OL, width=int(1.1 * S))
    d.polygon(sc(jaw), outline=OL, width=int(1.1 * S))
    # the gill slits, almost all the way round the throat
    for k in range(5):
        x = 52 + k * 7
        d.line(sc(smooth([(x - 2, 80), (x + 2, 100), (x, 124)], 4)), fill=(40, 36, 32, 255), width=int(1.4 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(24, 90), (29, 95)]), fill=(20, 18, 16, 255))
    return outlined(im, 1.3)


def basker_top():
    rnd = random.Random(84)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(112, 180), (84, 212), (112, 200), (140, 212)], 5)), fill=BSD)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 18, 90), (112 + s * 58, 128), (112 + s * 50, 136), (112 + s * 16, 116)]), fill=BSD)
    spine = spline([(112, 12), (112, 50), (112, 110), (112, 160), (112, 192)], 10)
    top, bot = tubei(spine, [14, 40, 34, 18, 6])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BS)
    shade(im, mask_of(blob(112, 100, 8, 80)), BSD[:3] + (220,), 6)
    mottle(im, body, rnd, 30, [(96, 90, 82, 120), (168, 160, 148, 90)], 1.6, 3.5)
    d = ImageDraw.Draw(im)
    # the open mouth's white rim, seen from above across the snout's front
    d.line(sc(smooth([(94, 22), (112, 16), (130, 22)], 5)), fill=BSM, width=int(3 * S))
    for k in range(5):
        y = 40 + k * 6
        for s in (1, -1):
            d.line(sc([(112 + s * 14, y), (112 + s * 19, y + 3)]), fill=(40, 36, 32, 255), width=int(1.2 * S))
    d.line(sc([(112, 70), (112, 100)]), fill=OL, width=int(4 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        d.ellipse(sc([(112 + s * 13 - 2, 26), (112 + s * 13 + 2, 30)]), fill=(20, 18, 16, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the circle puffer (the hollow moon, by day)
CP, CPD, CPB = (150, 118, 80, 255), (96, 72, 48, 255), (236, 222, 196, 255)


def puffer_spots(im, body, rnd, n, rmax=3.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(1.2, rmax)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 248, 240, 235))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def puffer_side():
    rnd = random.Random(85)
    im = new(); d = ImageDraw.Draw(im)
    # the fan tail and the small whirring fins
    d.polygon(sc(smooth([(176, 110), (206, 86), (214, 110), (206, 136)], 5)), fill=CPD)
    d.polygon(sc([(146, 80), (164, 62), (172, 84)]), fill=CPD)
    d.polygon(sc([(146, 140), (164, 158), (172, 136)]), fill=CPD)
    body = smooth([(26, 104), (40, 80), (80, 66), (130, 70), (170, 96), (180, 112), (170, 126), (130, 150), (80, 154), (40, 138), (26, 116), (26, 104)], 8)
    d.polygon(sc(body), fill=CP)
    belly = smooth([(40, 124), (80, 136), (130, 134), (168, 120), (130, 152), (80, 154), (44, 140)], 6)
    bm = new(); ImageDraw.Draw(bm).polygon(sc(belly), fill=CPB)
    bm = bm.filter(ImageFilter.GaussianBlur(3 * S)); bm.putalpha(ImageChops.multiply(bm.split()[3], mask_of(body))); im.alpha_composite(bm)
    shade(im, mask_of(blob(100, 76, 60, 10)), CPD[:3] + (200,), 7)
    puffer_spots(im, smooth([(30, 104), (40, 80), (80, 66), (130, 70), (170, 96), (172, 112), (130, 124), (80, 126), (36, 118)], 6), rnd, 70)
    d = ImageDraw.Draw(im)
    # the small spines, laid flat
    for _ in range(30):
        x, y = rnd.uniform(50, 160), rnd.uniform(80, 146)
        if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
            d.line(sc([(x, y), (x + 3, y - 1)]), fill=(70, 50, 34, 150), width=int(0.6 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the parrot beak, the pectoral fan whirring
    d.polygon(sc([(20, 104), (30, 100), (32, 112), (22, 114)]), fill=(230, 220, 200, 255), outline=OL)
    d.line(sc([(20, 108), (31, 107)]), fill=OL, width=int(0.8 * S))
    d.polygon(sc(smooth([(82, 106), (96, 90), (106, 96), (106, 112), (96, 120), (82, 108)], 5)), fill=(200, 170, 120, 170), outline=CPD)
    for k in range(4):
        d.line(sc([(84, 104), (100, 92 + k * 8)]), fill=(120, 90, 60, 160), width=int(0.6 * S))
    eye(d, 50, 90, 7, iris=(30, 70, 60, 255))
    return outlined(im, 1.3)


def puffer_top():
    rnd = random.Random(86)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(112, 170), (92, 206), (112, 198), (132, 206)], 5)), fill=CPD)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 30, 96), (112 + s * 48, 86), (112 + s * 46, 110)]), fill=(200, 170, 120, 190), outline=CPD)
    body = smooth([(112, 30), (140, 40), (150, 90), (140, 150), (112, 176), (84, 150), (74, 90), (84, 40), (112, 30)], 8)
    d.polygon(sc(body), fill=CP)
    shade(im, mask_of(blob(112, 100, 14, 60)), CPD[:3] + (200,), 6)
    puffer_spots(im, body, rnd, 60)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(104, 30), (112, 22), (120, 30)]), fill=(230, 220, 200, 255), outline=OL)
    eye(d, 92, 54, 6, iris=(30, 70, 60, 255)); eye(d, 132, 54, 6, iris=(30, 70, 60, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the mouthbrooder (the black maw, by day)
MB, MBD, MBL, MBE = (222, 66, 54, 255), (150, 34, 34, 255), (255, 150, 120, 255), (250, 200, 90, 255)


def brooder_side():
    rnd = random.Random(87)
    im = new(); d = ImageDraw.Draw(im)
    FIN = (234, 90, 74, 200)
    # two back fins, the anal fin, the forked tail with its pale bar
    d.polygon(sc(smooth([(70, 78), (86, 46), (100, 50), (106, 80)], 5)), fill=FIN)
    d.polygon(sc(smooth([(118, 80), (132, 54), (146, 60), (150, 86)], 5)), fill=FIN)
    d.polygon(sc(smooth([(118, 134), (132, 160), (146, 156), (150, 128)], 5)), fill=FIN)
    d.polygon(sc([(168, 104), (204, 76), (196, 106), (204, 136), (168, 116)]), fill=FIN)
    # the body, deep, and the throat bulging with eggs
    body = smooth([(24, 100), (40, 78), (80, 70), (130, 76), (172, 98), (172, 118), (130, 136), (84, 140), (56, 150), (36, 138), (24, 116), (24, 100)], 8)
    d.polygon(sc(body), fill=MB)
    shade(im, mask_of(blob(100, 78, 60, 10)), MBD[:3] + (220,), 7)
    shade(im, mask_of(blob(100, 126, 50, 8)), MBL[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    for k in range(10):
        for j in range(5):
            x = 64 + k * 10 + (j % 2) * 5; y = 84 + j * 9
            if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
                d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=(130, 30, 30, 110), width=int(0.6 * S))
    # the pale bar at the root of the tail
    bar = new(); ImageDraw.Draw(bar).rectangle(sc([(158, 80), (166, 140)]), fill=(255, 226, 210, 200))
    bar = bar.filter(ImageFilter.GaussianBlur(1.2 * S)); bar.putalpha(ImageChops.multiply(bar.split()[3], mask_of(body))); im.alpha_composite(bar)
    # the eggs in the throat, seen through the thin skin, gold
    eggs = new(); ed = ImageDraw.Draw(eggs)
    for _ in range(26):
        x, y = rnd.uniform(36, 66), rnd.uniform(122, 146)
        ed.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=(255, 210, 110, 210), outline=(200, 120, 40, 200))
    eggs.putalpha(ImageChops.multiply(eggs.split()[3], mask_of(body)))
    im.alpha_composite(eggs)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.line(sc([(24, 106), (36, 110)]), fill=OL, width=int(1.1 * S))
    d.arc(sc([(52, 82), (76, 130)]), 290, 70, fill=OL, width=int(1 * S))
    d.polygon(sc(smooth([(82, 110), (98, 96), (108, 102), (108, 116), (98, 122), (82, 112)], 5)), fill=FIN, outline=MBD)
    # the big gold eye
    eye(d, 40, 94, 9, iris=(20, 16, 14, 255))
    d.ellipse(sc([(31, 85), (49, 103)]), outline=MBE, width=int(1.6 * S))
    return outlined(im, 1.3)


def brooder_top():
    rnd = random.Random(88)
    im = new(); d = ImageDraw.Draw(im)
    FIN = (234, 90, 74, 200)
    d.polygon(sc([(112, 168), (90, 206), (112, 194), (134, 206)]), fill=FIN)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 14, 84), (112 + s * 34, 98), (112 + s * 14, 104)]), fill=FIN, outline=MBD)
    spine = spline([(112, 26), (112, 70), (112, 130), (112, 176)], 10)
    top, bot = tubei(spine, [16, 30, 22, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=MB)
    shade(im, mask_of(blob(112, 100, 4, 70)), MBD[:3] + (220,), 4)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 60), (112, 150)]), fill=(250, 120, 100, 220), width=int(2 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        eye(d, 112 + s * 11, 42, 6.5, iris=(20, 16, 14, 255))
    return outlined(im, 1.2)


save_all('Fish_Pit_Snailfish', snail_side(), snail_top(), flip=True)
save_all('Fish_Pit_BaskingShark', basker_side(), basker_top(), flip=True)
save_all('Fish_Pit_CirclePuffer', puffer_side(), puffer_top(), flip=True)
save_all('Fish_Pit_Mouthbrooder', brooder_side(), brooder_top(), flip=True)
print('ok')
