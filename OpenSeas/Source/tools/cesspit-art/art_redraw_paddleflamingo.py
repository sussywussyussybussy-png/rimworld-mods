# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_FrankingCrab  the franking paddlefish: a sleek ink-blue paddlefish, pale beneath, its long flat paddle of a
#                          snout netted all over with the star-shaped bones and the pores it feels with, a red postmark
#                          ring stamped on the paddle where it brings it down on the letters, the great gape, the long
#                          pointed gill flap and the shark's tail; side on, and from above with the paddle spread
#   Fish_Pit_PuddleSnail   the puddling flamingo: pale pink, deeper on the wings, the black-tipped bent bill with a dab of
#                          clay on it, the long neck in an S, and the long legs caked to the knees in blue-grey clay,
#                          lumped and dripping; side on, standing, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_paddleflamingo.py "<mod>/Textures/OpenSeas"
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


PB, PBD, PBL, BELLY, POST = (46, 62, 112, 255), (28, 38, 76, 255), (86, 106, 160, 255), (178, 190, 214, 255), (196, 40, 40, 255)


def pores(d, rnd, pts, n, col):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    m = mask_of(pts)
    k = 0
    while k < n:
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        if m.getpixel((int(x * S), int(y * S))) < 128: continue
        r = rnd.uniform(0.6, 1.3)
        for a in range(0, 360, 60):                                                  # a little star of bone
            ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
            d.line(sc([(x, y), (x + ca * r * 1.8, y + sa * r * 1.8)]), fill=col, width=max(1, int(0.35 * S)))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x + r * 0.5, y + r * 0.5)]), fill=col)
        k += 1


def postmark(d, x, y, r, sx=1.0, sy=1.0):
    d.ellipse(sc([(x - r * sx, y - r * sy), (x + r * sx, y + r * sy)]), outline=POST, width=max(1, int(0.9 * S)))
    d.ellipse(sc([(x - r * 0.62 * sx, y - r * 0.62 * sy), (x + r * 0.62 * sx, y + r * 0.62 * sy)]), outline=POST, width=max(1, int(0.6 * S)))
    for k in range(4):                                                               # the cancelling wavy lines
        yy = y - r * sy * 0.6 + k * r * sy * 0.4
        d.line(sc([(x + r * sx * 1.1 + i * 2.2, yy + (0.8 if i % 2 else -0.8) * sy) for i in range(6)]), fill=POST, width=max(1, int(0.6 * S)))


def paddle_side():
    rnd = random.Random(4591)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(12, 112), (40, 110), (80, 106), (118, 106), (142, 110)], 20)
    ws = [6, 20, 34, 38, 34]
    top, bot = tubei(spine, ws)
    # the shark's tail, the upper lobe long
    d.polygon(sc([(24, 112), (2, 86), (14, 108), (6, 130), (30, 116)]), fill=PBD)
    d.polygon(sc([(64, 90), (80, 76), (90, 92)]), fill=PBD)                                       # the dorsal
    d.polygon(sc([(64, 124), (78, 138), (86, 124)]), fill=PBD)                                    # the anal
    d.polygon(sc([(118, 120), (132, 144), (104, 128)]), fill=PBD)                                 # the pectoral
    body = poly(top, bot)
    d.polygon(sc(body), fill=PB)
    shade(im, mask_of(blob(86, 122, 56, 7)), BELLY, 4)
    shade(im, mask_of(blob(90, 98, 50, 6)), (150, 170, 220, 255), 4)
    d = ImageDraw.Draw(im)
    # the paddle, long and flat, seen a little from above so its breadth shows
    pad = spline([(140, 100), (170, 98), (196, 94), (214, 92), (222, 98), (214, 106), (196, 108), (170, 112), (140, 116)], 8)
    d.polygon(sc(pad), fill=PBL)
    pores(d, rnd, pad, 26, (40, 56, 100, 255))
    postmark(d, 200, 100, 6.0, 1.0, 0.75)
    # the great gape, underslung, a little open
    d.polygon(sc([(146, 112), (130, 120), (146, 122)]), fill=(30, 20, 30, 255))
    # the gill flap, long and pointed back
    d.line(sc(spline([(134, 96), (128, 110), (130, 120)], 6)), fill=PBD, width=int(1.2 * S))
    d.polygon(sc([(130, 104), (108, 112), (130, 116)]), fill=PBD)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    eye(od, 142, 104, 2.2, iris=(20, 20, 30, 255))
    return out


def paddle_top():
    rnd = random.Random(4592)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # head up: the paddle spread wide above, the body, the tail below
    d.polygon(sc([(cx, 196), (cx - 16, 222), (cx + 2, 206), (cx + 10, 218)]), fill=PBD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 14, 116), (cx + s * 36, 136), (cx + s * 14, 130)]), fill=PBD)
    body = spline([(cx, 96), (cx + 17, 110), (cx + 16, 150), (cx + 8, 186), (cx, 200), (cx - 8, 186), (cx - 16, 150), (cx - 17, 110), (cx, 96)], 10)
    d.polygon(sc(body), fill=PB)
    d.line(sc([(cx, 110), (cx, 190)]), fill=PBD, width=int(1.6 * S))
    pad = spline([(cx - 8, 100), (cx - 9, 60), (cx - 16, 26), (cx - 12, 8), (cx, 4), (cx + 12, 8), (cx + 16, 26), (cx + 9, 60), (cx + 8, 100)], 10)
    d.polygon(sc(pad), fill=PBL)
    pores(d, rnd, pad, 40, (40, 56, 100, 255))
    postmark(d, cx, 22, 7.0)
    for s in (-1, 1): d.polygon(sc([(cx + s * 12, 104), (cx + s * 20, 124), (cx + s * 10, 118)]), fill=PBD)        # the gill flaps
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 100, 1.8, iris=(20, 20, 30, 255))
    return out


FP, FPD, FPL, CLAY, CLAYD, CLAYL = (240, 170, 180, 255), (220, 100, 128, 255), (252, 214, 218, 255), (120, 134, 146, 255), (84, 96, 108, 255), (160, 172, 182, 255)


def clay_leg(d, rnd, pts, w, knee):
    # a long thin leg, pink above the knee, caked in clay below it, lumped and dripping
    d.line(sc(pts[:knee + 1]), fill=OL, width=int((w + 1.2) * S), joint='curve')
    d.line(sc(pts[:knee + 1]), fill=FPD, width=int(w * S), joint='curve')
    low = pts[knee:]
    d.line(sc(low), fill=OL, width=int((w + 3.4) * S), joint='curve')
    d.line(sc(low), fill=CLAY, width=int((w + 2.2) * S), joint='curve')
    for k in range(5):
        i = rnd.randint(0, len(low) - 1)
        x, y = low[i]
        r = rnd.uniform(1.6, 2.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CLAYD if k % 2 else CLAYL, outline=OL)
    x, y = pts[knee]
    d.polygon(sc([(x - 2.4, y), (x + 2.4, y), (x + 0.6, y + 5), (x - 0.4, y + 3)]), fill=CLAY)        # a drip down from the line


def flamingo_side():
    rnd = random.Random(4593)
    im = new(); d = ImageDraw.Draw(im)
    # the far leg, the near leg folded? no: both down, one a step behind
    clay_leg(d, rnd, [(104, 128), (100, 160), (96, 186), (94, 212)], 2.2, 1)
    clay_leg(d, rnd, [(112, 128), (116, 160), (120, 186), (124, 212)], 2.4, 1)
    d.polygon(sc([(84, 212), (102, 212), (96, 216)]), fill=CLAYD, outline=OL)
    d.polygon(sc([(114, 212), (134, 212), (126, 216)]), fill=CLAYD, outline=OL)
    # the body: an egg, the tail end up a little, the wing folded on it in deeper pink and black at the tip
    body = blob(110, 112, 34, 20)
    d.polygon(sc(body), fill=FP)
    wing = spline([(92, 104), (110, 98), (134, 104), (148, 114), (132, 118), (104, 120)], 8)
    d.polygon(sc(wing), fill=FPD)
    d.polygon(sc([(130, 108), (152, 112), (146, 120), (128, 118)]), fill=(30, 26, 30, 255))
    for k in range(5): d.line(sc([(98 + k * 8, 104 + k * 0.6), (106 + k * 8, 116)]), fill=(250, 140, 160, 255), width=max(1, int(0.7 * S)))
    # the neck: a long S up and forward, the head bowed, the bill bent down
    neck = spline([(84, 106), (74, 86), (80, 62), (92, 44), (86, 26), (72, 22)], 8)
    d.line(sc(neck), fill=FP, width=int(7 * S), joint='curve')
    d.polygon(sc(blob(70, 24, 8, 6.5)), fill=FP)
    bill = [(64, 20), (52, 22), (46, 30), (48, 40), (52, 36), (56, 28), (64, 28)]
    d.polygon(sc(bill), fill=(246, 230, 214, 255))
    d.polygon(sc([(52, 30), (46, 30), (48, 40), (52, 36)]), fill=(24, 20, 22, 255))
    d.ellipse(sc([(44, 38), (51, 44)]), fill=CLAYL)                                                    # the dab of clay on it
    shade(im, mask_of(blob(104, 104, 24, 8)), (255, 236, 238, 255), 4)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(68, 20), (72, 24)]), fill=(240, 200, 80, 255), outline=OL)
    od.ellipse(sc([(69, 21), (70.6, 22.6)]), fill=(20, 16, 16, 255))
    return out


def flamingo_top():
    rnd = random.Random(4594)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # head up: the clay-caked feet showing behind, the body, the S of the neck, the head and bill
    for s in (-1, 1):
        d.polygon(sc(blob(cx + s * 8, 196, 5, 9)), fill=CLAY, outline=OL)
        d.ellipse(sc([(cx + s * 8 - 2, 200), (cx + s * 8 + 2, 204)]), fill=CLAYD)
    body = blob(cx, 150, 26, 40)
    d.polygon(sc(body), fill=FP)
    for s in (-1, 1):
        wing = spline([(cx + s * 4, 118), (cx + s * 22, 132), (cx + s * 24, 170), (cx + s * 10, 194), (cx + s * 4, 180)], 8)
        d.polygon(sc(wing), fill=FPD)
        d.polygon(sc([(cx + s * 4, 180), (cx + s * 12, 192), (cx + s * 4, 200)]), fill=(30, 26, 30, 255))
    neck = spline([(cx, 116), (cx + 10, 96), (cx - 8, 70), (cx + 2, 44)], 8)
    d.line(sc(neck), fill=FP, width=int(7 * S), joint='curve')
    d.polygon(sc(blob(cx + 2, 38, 7, 8)), fill=FP)
    d.polygon(sc([(cx - 2, 32), (cx + 6, 32), (cx + 4, 18), (cx + 2, 12), (cx, 18)]), fill=(246, 230, 214, 255))
    d.polygon(sc([(cx + 4, 18), (cx + 2, 10), (cx, 18)]), fill=(24, 20, 22, 255))
    d.ellipse(sc([(cx - 1, 8), (cx + 5, 13)]), fill=CLAYL)
    shade(im, mask_of(blob(cx, 140, 10, 26)), (255, 236, 238, 255), 5)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(cx + 2 + s * 5 - 1.6, 34), (cx + 2 + s * 5 + 1.6, 37.2)]), fill=(240, 200, 80, 255), outline=OL)
    return out


save_all('Fish_Pit_FrankingCrab', paddle_side(), paddle_top())
save_all('Fish_Pit_PuddleSnail', flamingo_side(), flamingo_top(), flip=True)
print('ok')
