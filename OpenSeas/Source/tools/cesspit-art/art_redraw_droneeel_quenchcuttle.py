# Redraw (14 Dec): two small night creatures that were a scrap of a drawing each.
#   Fish_Pit_DroneEel     the drowned apiary's hummingbird: bronze-green back, a black throat with an amber gorget that
#                         flashes like a jewel, a long fine bill, a white-tipped fan of a tail, and wings humming so fast
#                         they are only a blur; side on and from above
#   Fish_Pit_QuenchCuttle the drowned smithy's desman: long, low and slate-grey, the fur wet and spiked, a long flexible
#                         trunk of a nose with a pink tip, webbed pink hind feet, a flat scaled tail, and steam coming
#                         off it where it has been in the quench; side on and from above
#   python art_redraw_droneeel_quenchcuttle.py "<mod>/Textures/OpenSeas"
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


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


BRZ, BRZD, BRZL = (96, 120, 60, 255), (56, 74, 36, 255), (150, 176, 90, 255)
AMB, AMBL, BLK = (230, 140, 30, 255), (255, 200, 90, 255), (24, 20, 22, 255)
SL, SLD, SLL, PINK = (96, 102, 112, 255), (60, 64, 72, 255), (150, 156, 166, 255), (226, 150, 150, 255)


def blur_wing(im, pts, alpha=120):
    w = new(); ImageDraw.Draw(w).polygon(sc(pts), fill=(220, 230, 236, alpha))
    for k in range(5):                                                       # the ghost edges of the beat
        ImageDraw.Draw(w).line(sc(pts[:len(pts) // 2]), fill=(240, 246, 250, 60), width=int(0.8 * S))
    im.alpha_composite(w.filter(ImageFilter.GaussianBlur(1.6 * S)))


def bird_side():
    im = new(); d = ImageDraw.Draw(im)
    # the tail fan
    for k, a in enumerate((-0.35, -0.12, 0.12, 0.35)):
        tip = (40 + math.cos(math.pi + a) * 38, 118 + math.sin(math.pi + a) * 38)
        d.polygon(sc([(84, 112), (tip[0] + 16, tip[1] - 5), (tip[0] + 14, tip[1] + 5), (84, 122)]), fill=BRZD)
        d.polygon(sc([(tip[0] + 22, tip[1] - 4), (tip[0] + 16, tip[1] - 5), (tip[0] + 14, tip[1] + 5), (tip[0] + 21, tip[1] + 4)]), fill=(240, 240, 236, 255))
    spine = spline([(80, 116), (104, 110), (126, 104), (146, 98)], 10)
    n = len(spine)
    ws = [16 + 26 * math.sin(math.pi * (0.1 + 0.8 * i / (n - 1.0))) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=BRZ)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - ws[i] * 0.25) for i, (x, y) in enumerate(spine)]), fill=BRZL, width=int(6 * S))
    gd.line(sc([(x, y + ws[i] * 0.35) for i, (x, y) in enumerate(spine)]), fill=(214, 206, 180, 255), width=int(7 * S))   # the pale belly
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    d = ImageDraw.Draw(im)
    # the head and the gorget
    d.ellipse(sc([(136, 80), (170, 112)]), fill=BRZ)
    d.polygon(sc(spline([(140, 104), (150, 118), (164, 116), (168, 104), (156, 100)], 6)), fill=BLK)
    d.polygon(sc(spline([(146, 106), (152, 116), (162, 114), (164, 106), (156, 103)], 6)), fill=AMB)
    d.ellipse(sc([(150, 106), (156, 111)]), fill=AMBL)
    d.line(sc([(168, 96), (214, 92)]), fill=BLK, width=int(2.4 * S))                                    # the long fine bill
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(155, 88), (163, 96)]), fill=BLK)
    od.ellipse(sc([(157, 89), (159, 91)]), fill=(255, 255, 255, 255))
    od.line(sc([(150, 92), (154, 92)]), fill=(240, 240, 236, 255), width=int(1.2 * S))                  # the white spot behind the eye
    for x0 in (100, 112):                                                                               # the little feet tucked up
        od.line(sc([(x0, 124), (x0 + 3, 130)]), fill=BLK, width=int(1.4 * S))
    blur_wing(out, [(110, 96), (70, 40), (96, 34), (134, 90)], 140)                                    # the wing, humming
    blur_wing(out, [(110, 96), (60, 64), (74, 54), (128, 92)], 80)
    return out


def bird_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s_ in (-1, 1):
        for a in (-0.2, 0.15):
            pass
    for k, a in enumerate((-0.3, -0.1, 0.1, 0.3)):                                                     # the tail fan
        tx, ty = cx + math.sin(a) * 34, 150 + math.cos(a) * 34
        d.polygon(sc([(cx - 4, 140), (tx - 4, ty), (tx + 4, ty), (cx + 4, 140)]), fill=BRZD)
        d.ellipse(sc([(tx - 4, ty - 3), (tx + 4, ty + 3)]), fill=(240, 240, 236, 255))
    spine = spline([(cx, 64), (cx, 90), (cx, 116), (cx, 140)], 10)
    n = len(spine)
    ws = [16 + 20 * math.sin(math.pi * (0.1 + 0.8 * i / (n - 1.0))) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=BRZ)
    g = new(); ImageDraw.Draw(g).line(sc(spine), fill=BRZL, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 12, 52), (cx + 12, 76)]), fill=BRZ)
    d.line(sc([(cx, 54), (cx, 14)]), fill=BLK, width=int(2.4 * S))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s_ in (-1, 1):
        od.ellipse(sc([(cx + s_ * 8 - 3, 58), (cx + s_ * 8 + 3, 64)]), fill=BLK)
        blur_wing(out, [(cx + s_ * 10, 90), (cx + s_ * 92, 62), (cx + s_ * 96, 80), (cx + s_ * 12, 104)], 150)
        blur_wing(out, [(cx + s_ * 10, 94), (cx + s_ * 88, 98), (cx + s_ * 82, 114), (cx + s_ * 12, 108)], 80)
    return out


def desman_side():
    rnd = random.Random(77)
    im = new(); d = ImageDraw.Draw(im)
    tail = spline([(70, 124), (44, 128), (24, 122), (8, 126)], 8)                                         # the flat scaled tail
    tt, tb = tube(tail, [10 - 6 * i / (len(tail) - 1.0) for i in range(len(tail))])
    d.polygon(sc(poly(tt, tb)), fill=SLD)
    spine = spline([(66, 120), (100, 108), (140, 108), (170, 114)], 10)
    n = len(spine)
    ws = [20 + 22 * math.sin(math.pi * (0.06 + 0.88 * i / (n - 1.0))) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=SL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - ws[i] * 0.3) for i, (x, y) in enumerate(spine)]), fill=SLL, width=int(5 * S))
    gd.line(sc([(x, y + ws[i] * 0.35) for i, (x, y) in enumerate(spine)]), fill=SLD, width=int(7 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    d = ImageDraw.Draw(im)
    for _ in range(46):                                                                                  # the wet fur, spiked
        i = rnd.randint(2, n - 3)
        x, y = top[i]
        x += rnd.uniform(-2, 2); y += rnd.uniform(0, 3)
        d.polygon(sc([(x - 1.5, y + 2), (x + rnd.uniform(-3, 1), y - rnd.uniform(2, 5)), (x + 1.5, y + 2)]), fill=SL)
    # the trunk of a nose, curving down
    trunk = spline([(168, 112), (186, 114), (200, 120), (208, 132)], 8)
    t1, t2 = tube(trunk, [9 - 5 * i / (len(trunk) - 1.0) for i in range(len(trunk))])
    d.polygon(sc(poly(t1, t2)), fill=SL)
    d.ellipse(sc([(204, 128), (212, 136)]), fill=PINK)
    # the webbed feet
    for fx in (84, 150):
        d.polygon(sc([(fx, 128), (fx - 8, 140), (fx + 2, 142), (fx + 10, 138), (fx + 6, 128)]), fill=PINK)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for fx in (84, 150):
        for k in range(3): od.line(sc([(fx, 130), (fx - 6 + k * 6, 140)]), fill=(180, 100, 104, 255), width=int(0.6 * S))
    for k in range(8): od.line(sc([(tail[0][0] - 8 - k * 7, 122 + (k % 2)), (tail[0][0] - 8 - k * 7, 128 + (k % 2))]), fill=(40, 44, 50, 255), width=int(0.6 * S))   # the scales
    od.ellipse(sc([(160, 104), (165, 109)]), fill=BLK)                                                     # the tiny eye
    od.ellipse(sc([(161, 105), (162.5, 106.5)]), fill=(255, 255, 255, 255))
    for k, x0 in enumerate((110, 126, 142)):                                                               # steam off it
        pts = [(x0 + 3 * math.sin(j * 0.9 + k), 92 - j * 5) for j in range(6)]
        od.line(sc(pts), fill=(230, 236, 240, 150), width=int(1.6 * S))
    for k in range(4):                                                                                      # drips
        x = rnd.uniform(90, 160); y = rnd.uniform(132, 140)
        od.ellipse(sc([(x - 1.2, y - 1.6), (x + 1.2, y + 1.6)]), fill=(180, 210, 230, 220))
    return out


def desman_top():
    rnd = random.Random(78)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 150), (cx + 4, 176), (cx - 2, 200), (cx, 216)], 8)
    tt, tb = tube(tail, [10 - 6 * i / (len(tail) - 1.0) for i in range(len(tail))])
    d.polygon(sc(poly(tt, tb)), fill=SLD)
    for s_ in (-1, 1):
        for fy in (70, 136):
            d.polygon(sc([(cx + s_ * 22, fy), (cx + s_ * 38, fy - 4), (cx + s_ * 40, fy + 6), (cx + s_ * 24, fy + 8)]), fill=PINK)
    spine = spline([(cx, 50), (cx, 90), (cx, 130), (cx, 154)], 10)
    n = len(spine)
    body = blob(cx, 102, 27, 54, wob=lambda a: 1 + 0.08 * math.sin(a) - 0.04 * math.cos(2 * a))
    d.polygon(sc(body), fill=SL)
    g = new(); ImageDraw.Draw(g).line(sc(spine), fill=SLL, width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    trunk = spline([(cx, 52), (cx + 3, 36), (cx - 2, 20), (cx + 2, 10)], 8)
    t1, t2 = tube(trunk, [9 - 5 * i / (len(trunk) - 1.0) for i in range(len(trunk))])
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly(t1, t2)), fill=SL)
    d.ellipse(sc([(cx - 2, 6), (cx + 6, 14)]), fill=PINK)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s_ in (-1, 1): od.ellipse(sc([(cx + s_ * 9 - 2, 58), (cx + s_ * 9 + 2, 62)]), fill=BLK)
    return out


save_all('Fish_Pit_DroneEel', bird_side(), bird_top())
save_all('Fish_Pit_QuenchCuttle', desman_side(), desman_top())
print('ok')
