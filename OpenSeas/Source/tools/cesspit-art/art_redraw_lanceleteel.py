# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_CradleFry  the drowned nursery's cradle lancelet: was a grey sliver. Now a proper lancelet, glass-clear and
#                       pointed at both ends: the zigzag of its muscle blocks showing through, the rod of the notochord
#                       along it, a pink gut, the fringe of cirri round its mouth like a little cage, and a faint pearly
#                       shine where the light goes through it
#   Fish_Pit_VentEel    the brine vents' vent eel: was a brown stick. Now a moray-ish eel, rust-red saddled with sulphur
#                       yellow, a long fin ribbon down its back, its jaws open on hooked teeth, a pale eye
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_lanceleteel.py "<mod>/Textures/OpenSeas"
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



def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)


# ---------------------------------------------------------------- the lancelet
def lancelet():
    im = new(); d = ImageDraw.Draw(im)
    spine = [(12 + k * 2, 112 + math.sin(k * 0.06) * 3) for k in range(101)]
    ws = [2] + [2 + 30 * math.sin(math.pi * k / 100) ** 0.9 for k in range(1, 100)] + [2]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=(200, 220, 226, 120))
    # the muscle blocks: chevrons all along, pointing to the head
    m = new(); md = ImageDraw.Draw(m)
    for k in range(6, 96, 3):
        x, y = spine[k]; w = ws[k] / 2
        md.line(sc([(x - 3, y - w * 0.9), (x + 1.5, y), (x - 3, y + w * 0.9)]), fill=(150, 180, 196, 160), width=max(1, int(0.8 * S)), joint='curve')
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc([(x, y - 2) for x, y in spine[4:97]]), fill=(236, 240, 236, 220), width=int(1.6 * S))     # the notochord
    d.line(sc([(x, y + 6) for x, y in spine[30:86]]), fill=(236, 150, 150, 200), width=int(3.0 * S))     # the gut
    d.line(sc([(x, y + 6) for x, y in spine[30:86]]), fill=(250, 190, 186, 200), width=int(1.2 * S))
    for k in range(40, 80, 6):                                                                             # gonads, little pale beads
        x, y = spine[k]; d.ellipse(sc([(x - 1.8, y + 9), (x + 1.8, y + 12.5)]), fill=(240, 226, 200, 200))
    # the fin fold along the back and the tail fin
    d.line(sc([(x, y - ws[i] / 2 - 1.5) for i, (x, y) in enumerate(spine) if 20 < i < 98]), fill=(220, 236, 240, 110), width=int(2 * S), joint='curve')
    shade(im, mask_of(poly(top, [(x, y + 6) for x, y in top])), (255, 255, 255, 120), 2.0)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    hx, hy = spine[-1]
    for k in range(-4, 5):                                                                                 # the oral cirri
        a = k * 0.22
        od.line(sc([(hx - 6, hy + 2), (hx - 6 + math.cos(a) * 9, hy + 2 + math.sin(a) * 9 + 2)]), fill=(230, 236, 236, 220), width=max(1, int(0.7 * S)))
    od.ellipse(sc([(hx - 9, hy - 3), (hx - 7, hy - 1)]), fill=(40, 40, 50, 220))                            # the eyespot
    soft_glow(out, [(60 + k * 30, 110, 12) for k in range(4)], (220, 240, 255), 6.0, a=30)
    return out


# ---------------------------------------------------------------- the vent eel
RU, RUD, YEL = (168, 58, 32, 255), (110, 32, 18, 255), (238, 206, 60, 255)


def venteel_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(8, 132), (36, 118), (70, 128), (104, 112), (136, 118), (166, 106), (196, 102)], 10)
    top, bot = tubei(spine, [2, 10, 16, 20, 22, 22, 22])
    body = poly(top, bot)
    # the fin ribbon along the back
    fin = [(x, y - 5 - 2 * math.sin(i * 0.5)) for i, (x, y) in enumerate(top)][4:-8]
    d.polygon(sc(fin + top[4:-8][::-1]), fill=RUD)
    d.polygon(sc(body), fill=RU)
    # the yellow saddles
    m = new(); md = ImageDraw.Draw(m)
    for k in range(8, len(spine) - 6, 7):
        x, y = spine[k]
        md.ellipse(sc([(x - 4, y - 14), (x + 4, y + 14)]), fill=YEL)
    m = m.filter(ImageFilter.GaussianBlur(0.8 * S)); m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    shade(im, mask_of(poly([(x, y - 8) for x, y in bot], bot)), RUD[:3] + (170,), 2.5)
    d = ImageDraw.Draw(im)
    # the head: jaws open on hooked teeth
    hx, hy = spine[-1]
    d.polygon(sc([(hx - 18, hy - 10), (hx + 4, hy - 12), (hx + 16, hy - 6), (hx + 2, hy - 1), (hx - 16, hy + 2)]), fill=RU)      # upper jaw
    d.polygon(sc([(hx - 16, hy + 2), (hx + 2, hy + 3), (hx + 12, hy + 12), (hx - 4, hy + 12), (hx - 18, hy + 10)]), fill=RU)    # lower jaw
    d.polygon(sc([(hx - 12, hy), (hx + 2, hy - 1), (hx + 10, hy + 9), (hx - 4, hy + 6)]), fill=(70, 14, 14, 255))               # the gape
    for k in range(4):
        x = hx - 8 + k * 4
        d.polygon(sc([(x, hy - 1 + k * 0.2), (x + 2, hy - 1), (x + 1.5, hy + 3)]), fill=(250, 246, 230, 255))
        d.polygon(sc([(x - 1, hy + 6 + k), (x + 1, hy + 6 + k), (x + 1, hy + 2.5 + k)]), fill=(250, 246, 230, 255))
    eye(d, hx - 8, hy - 6, 2.6, iris=(230, 220, 160, 255))
    d.ellipse(sc([(hx - 8.6, hy - 6.6), (hx - 7.4, hy - 5.4)]), fill=(20, 10, 10, 255))
    return outlined(im)


def venteel_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 212), (126, 180), (100, 150), (124, 112), (104, 76), (116, 40), (112, 14)], 10)
    top, bot = tubei(spine, [2, 10, 14, 16, 18, 18, 20])
    body = poly(top, bot)
    d.polygon(sc(body), fill=RU)
    m = new(); md = ImageDraw.Draw(m)
    for k in range(8, len(spine) - 6, 7):
        x, y = spine[k]
        md.ellipse(sc([(x - 12, y - 4), (x + 12, y + 4)]), fill=YEL)
    m = m.filter(ImageFilter.GaussianBlur(0.8 * S)); m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[4:-6]), fill=RUD, width=int(2.4 * S), joint='curve')                   # the fin ribbon seen from above
    for s in (-1, 1): eye(d, 112 + s * 6, 24, 2.4, iris=(230, 220, 160, 255))
    return outlined(im)


e = lancelet(); save_all('Fish_Pit_CradleFry', e, rot90(e))
save_all('Fish_Pit_VentEel', venteel_side(), venteel_top())
print('ok')
