# Redraw (14 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_WreckerAngler  the wrecker angler of the drowned lighthouse: a long black angler, its head great and its
#                           jaw underslung and full of needle teeth, ragged fins, a sheen of blue-grey on the black, and
#                           on a rod from its forehead its false light, a little lit window with four panes, warm yellow,
#                           glowing; side on, and from above
#   Fish_Pit_PotHermit      the pot hermit of the drowned kitchen: a vinegaroon, glossy and dark red-brown, its great
#                           pincer-arms held up in front, its long feeler legs reaching forward, six walking legs, its
#                           back in plates, and the whip of its tail up behind, a faint mist of vinegar off the end of it;
#                           side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_angler_hermit.py "<mod>/Textures/OpenSeas"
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



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


# ---- the wrecker angler
AB, AD, AS = (34, 34, 40, 255), (16, 16, 20, 255), (70, 80, 100, 255)
WARM = (255, 200, 90)


def window(od, im, x, y, r):
    # the false light: a little lit window with four panes, and a glow round it
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 3.2, y - r * 3.2), (x + r * 3.2, y + r * 3.2)]), fill=WARM + (150,))
    g = g.filter(ImageFilter.GaussianBlur(r * 1.6 * S))
    im.alpha_composite(g)
    od = ImageDraw.Draw(im)
    od.rectangle(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 226, 140, 255), outline=(60, 40, 20, 255), width=max(1, int(0.8 * S)))
    od.line(sc([(x, y - r), (x, y + r)]), fill=(90, 60, 30, 255), width=max(1, int(0.7 * S)))
    od.line(sc([(x - r, y), (x + r, y)]), fill=(90, 60, 30, 255), width=max(1, int(0.7 * S)))
    od.rectangle(sc([(x - r * 0.8, y - r * 0.8), (x - r * 0.15, y - r * 0.15)]), fill=(255, 246, 200, 255))


def ragged(d, pts, col):
    d.polygon(sc(pts), fill=col)


def angler_side():
    rnd = random.Random(5801)
    im = new(); d = ImageDraw.Draw(im)
    ragged(d, [(42, 110), (14, 86), (22, 100), (10, 112), (22, 124), (14, 138), (42, 118)], AB)                       # the tail, ragged
    ragged(d, [(76, 92), (88, 78), (96, 88), (104, 76), (114, 88), (122, 80), (128, 94)], AB)                          # the soft dorsal
    ragged(d, [(80, 130), (92, 146), (100, 136), (110, 148), (118, 134)], AB)
    body = spline([(40, 112), (70, 98), (110, 84), (150, 70), (184, 66), (206, 78), (212, 100), (204, 124), (176, 140), (130, 142), (80, 128), (42, 116)], 16)
    d.polygon(sc(body), fill=AB)
    shade(im, mask_of(blob(150, 78, 50, 10)), AS, 10)
    mottle(im, body, rnd, 160, [(50, 54, 62, 200), (22, 22, 26, 200)], 1.0, 2.6, 1.0)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(206, 98), (186, 108), (160, 112), (176, 128), (204, 124), (214, 108)], 8)), fill=(70, 20, 24, 255))   # the gape
    for k in range(9):                                                                       # needle teeth, up and down
        x = 166 + k * 5
        od.polygon(sc([(x - 1.2, 106 - k * 0.3), (x + 1.2, 106 - k * 0.3), (x, 118)]), fill=(236, 236, 226, 255))
        od.polygon(sc([(x - 1.0, 126 - k * 0.2), (x + 1.0, 126 - k * 0.2), (x + 1, 114)]), fill=(220, 220, 210, 255))
    od.polygon(sc(spline([(132, 112), (110, 104), (112, 124)], 6)), fill=(50, 52, 60, 255), outline=OL)                   # the pectoral
    eye(od, 184, 84, 3.4, iris=(120, 130, 150, 255))
    for k in range(7): od.ellipse(sc([(70 + k * 18 - 1, 110 - k * 4 - 1), (70 + k * 18 + 1, 110 - k * 4 + 1)]), fill=(110, 120, 140, 255))   # the lateral line
    rod = spline([(172, 66), (170, 44), (184, 30), (198, 36)], 10)                                                       # the rod off its forehead
    od.line(sc(rod), fill=OL, width=int(2.4 * S)); od.line(sc(rod), fill=(70, 70, 80, 255), width=int(1.2 * S))
    window(od, out, 198, 44, 5)
    return out


def angler_top():
    rnd = random.Random(5802)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    ragged(d, [(cx, 186), (cx - 16, 218), (cx - 6, 210), (cx, 220), (cx + 6, 210), (cx + 16, 218)], AB)
    for s in (-1, 1): ragged(d, [(cx + s * 26, 96), (cx + s * 48, 104), (cx + s * 44, 114), (cx + s * 50, 122), (cx + s * 26, 120)], AB)
    body = spline([(cx, 40), (cx + 30, 52), (cx + 36, 90), (cx + 24, 140), (cx + 8, 190), (cx - 8, 190), (cx - 24, 140), (cx - 36, 90), (cx - 30, 52), (cx, 40)], 14)
    d.polygon(sc(body), fill=AB)
    shade(im, mask_of(blob(cx, 100, 10, 60)), AS, 10)
    mottle(im, body, rnd, 120, [(50, 54, 62, 200), (22, 22, 26, 200)], 1.0, 2.6, 1.0)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.arc(sc([(cx - 30, 34), (cx + 30, 64)]), 200, 340, fill=(236, 236, 226, 255), width=int(1.4 * S))                  # teeth showing round the jaw
    for s in (-1, 1): eye(od, cx + s * 20, 66, 3, iris=(120, 130, 150, 255))
    od.line(sc([(cx, 56), (cx, 34)]), fill=OL, width=int(2.4 * S)); od.line(sc([(cx, 56), (cx, 34)]), fill=(70, 70, 80, 255), width=int(1.2 * S))
    window(od, out, cx, 28, 5)
    return out


# ---- the pot hermit: a vinegaroon
VB, VD_, VH = (66, 32, 26, 255), (30, 14, 12, 255), (170, 110, 90, 255)


def leg(od, pts, w=2.2, col=VB):
    od.line(sc(pts), fill=OL, width=int((w + 1.4) * S))
    od.line(sc(pts), fill=col, width=int(w * S))
    for x, y in pts[1:-1]: od.ellipse(sc([(x - w * 0.6, y - w * 0.6), (x + w * 0.6, y + w * 0.6)]), fill=VD_)


def hermit_side():
    im = new()
    od = ImageDraw.Draw(im)
    for k, x in enumerate((98, 120, 140)):                                                   # the six walking legs (the far side darker)
        leg(od, [(x, 116), (x - 6 + k * 8, 86), (x - 12 + k * 12, 150)], 2.4, VD_)
    whip = spline([(46, 116), (30, 96), (20, 70), (26, 46), (40, 34)], 14)                    # the whip tail, up behind
    od.line(sc(whip), fill=OL, width=int(2.6 * S)); od.line(sc(whip), fill=VB, width=int(1.4 * S))
    mist = new(); md = ImageDraw.Draw(mist)
    rm = random.Random(5803)
    for k in range(26):                                                                      # a fine spray of vinegar off the end
        a = rm.uniform(-2.4, -1.2); r = rm.uniform(4, 22)
        x, y = 40 + math.cos(a) * r, 34 + math.sin(a) * r
        b = rm.uniform(0.6, 1.4)
        md.ellipse(sc([(x - b, y - b), (x + b, y + b)]), fill=(230, 236, 220, 150))
    d = ImageDraw.Draw(im)
    abd = spline([(48, 118), (70, 108), (110, 104), (140, 108), (150, 118), (140, 128), (100, 132), (60, 128), (48, 120)], 12)
    d.polygon(sc(abd), fill=VB)
    head = spline([(140, 108), (170, 98), (190, 104), (192, 116), (176, 124), (146, 126)], 10)
    d.polygon(sc(head), fill=VB)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(8): gd.line(sc([(60 + k * 11, 104), (58 + k * 11, 132)]), fill=VD_, width=int(1.0 * S))       # the plates
    im.alpha_composite(clip_to(g, abd))
    shade(im, mask_of(blob(100, 108, 36, 2)), VH, 3)
    shade(im, mask_of(blob(172, 102, 14, 2)), VH, 3)
    out = outlined(im, 1.0)
    out.alpha_composite(mist.filter(ImageFilter.GaussianBlur(0.4 * S)))
    od = ImageDraw.Draw(out)
    for k, x in enumerate((104, 126, 146)):                                                  # the near legs, knees up above the back
        leg(od, [(x, 124), (x + 2 + k * 6, 88), (x + 10 + k * 10, 152)], 2.8)
    feeler = spline([(178, 110), (196, 88), (214, 80), (220, 96)], 10)                        # the long feeler leg, reaching forward
    od.line(sc(feeler), fill=OL, width=int(2.2 * S)); od.line(sc(feeler), fill=VB, width=int(1.1 * S))
    arm = [(184, 114), (200, 100), (206, 76)]                                                 # the great pincer-arm, held up
    leg(od, arm, 5.4)
    od.polygon(sc(spline([(200, 78), (204, 60), (212, 58), (212, 74)], 6)), fill=VB, outline=OL)
    od.polygon(sc(spline([(208, 74), (220, 62), (222, 70), (212, 80)], 6)), fill=VB, outline=OL)
    od.ellipse(sc([(180, 100), (184, 104)]), fill=(20, 10, 10, 255))
    od.ellipse(sc([(181, 100.5), (182.4, 102)]), fill=(255, 230, 220, 255))
    return out


def hermit_top():
    im = new()
    od = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        for k, y in enumerate((92, 110, 128)):
            leg(od, [(cx + s * 12, y), (cx + s * 40, y - 8 + k * 6), (cx + s * 58, y + 12 + k * 10)], 2.2)
        feeler = spline([(cx + s * 10, 76), (cx + s * 36, 48), (cx + s * 50, 20), (cx + s * 44, 6)], 10)
        od.line(sc(feeler), fill=OL, width=int(2.2 * S)); od.line(sc(feeler), fill=VB, width=int(1.1 * S))
    whip = spline([(cx, 180), (cx - 6, 200), (cx + 4, 214), (cx - 2, 222)], 10)
    od.line(sc(whip), fill=OL, width=int(2.6 * S)); od.line(sc(whip), fill=VB, width=int(1.4 * S))
    d = ImageDraw.Draw(im)
    body = spline([(cx, 60), (cx + 16, 70), (cx + 18, 90), (cx + 22, 130), (cx + 14, 176), (cx, 184), (cx - 14, 176), (cx - 22, 130), (cx - 18, 90), (cx - 16, 70), (cx, 60)], 14)
    d.polygon(sc(body), fill=VB)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(9): gd.line(sc([(cx - 24, 102 + k * 9), (cx + 24, 102 + k * 9)]), fill=VD_, width=int(1.0 * S))
    im.alpha_composite(clip_to(g, body))
    shade(im, mask_of(blob(cx - 6, 120, 4, 50)), VH, 4)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):                                                                        # the pincer-arms, held forward
        leg(od, [(cx + s * 8, 66), (cx + s * 24, 50), (cx + s * 18, 30)], 4.2)
        od.polygon(sc([(cx + s * 18, 32), (cx + s * 26, 18), (cx + s * 16, 26)]), fill=VB, outline=OL)
        od.polygon(sc([(cx + s * 14, 30), (cx + s * 10, 16), (cx + s * 18, 24)]), fill=VB, outline=OL)
        od.ellipse(sc([(cx + s * 5 - 1.6, 66), (cx + s * 5 + 1.6, 69.2)]), fill=(20, 10, 10, 255))
    return out


# redrawn in art_redraw592.py: save_all('Fish_Pit_WreckerAngler', angler_side(), angler_top())
save_all('Fish_Pit_PotHermit', hermit_side(), hermit_top())
print('ok')
