# The stratum's new life, XXXII (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_SleeperSkate   a sleeper skate of the drowned railway station: a long flat skate the brown of a creosoted
#                           sleeper, grained like one, a row of pale bolt-head spots down each wing; from above, both
#   Fish_Pit_VioletSnail    a violet snail of the drowned launderette: a thin purple shell, deep at the mouth and pale at
#                           the spire, hanging upside down under a raft of soap bubbles; side on, and from above
#   Fish_Pit_Schoolmaster   a schoolmaster of the drowned school: a grey-brown snapper, yellow edges to every fin, a heavy
#                           jaw and a stern eye under a brow; side on, and from above
#   Fish_Pit_SeaGooseberry  a sea gooseberry of the drowned greenhouse: a little round comb jelly, clear, eight rows of
#                           combs down it in rainbow, two long sticky threads trailed out behind with side threads on
#                           them; side on, and from above
#   python art_stratumlife32.py "<mod>/Textures/OpenSeas"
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


# ---- the sleeper skate, drawn from above head up
SK, SKD, SKL = (112, 78, 52, 255), (70, 46, 30, 255), (150, 112, 80, 255)


def skate_top():
    rnd = random.Random(5701)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.line(sc(spline([(cx, 150), (cx + 2, 180), (cx - 1, 214)], 6)), fill=SK, width=int(5 * S))       # the long tail
    d.polygon(sc([(cx - 3, 196), (cx - 8, 206), (cx, 204)]), fill=SK); d.polygon(sc([(cx + 3, 196), (cx + 8, 206), (cx, 204)]), fill=SK)
    body = spline([(cx, 14), (cx + 14, 40), (cx + 70, 92), (cx + 82, 104), (cx + 50, 126), (cx + 16, 156), (cx, 160), (cx - 16, 156), (cx - 50, 126), (cx - 82, 104), (cx - 70, 92), (cx - 14, 40), (cx, 14)], 14)
    d.polygon(sc(body), fill=SK)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-9, 10):                                                                  # the grain of a sleeper, along the wings
        y0 = 100 + k * 5 + rnd.uniform(-1, 1)
        pts = [(cx - 90 + t, y0 + math.sin(t * 0.05 + k) * 2.5) for t in range(0, 181, 6)]
        gd.line(sc(pts), fill=SKD if k % 2 else SKL, width=max(1, int(0.9 * S)))
    for k in range(4):                                                                       # knots in it
        x, y = cx + rnd.choice((-1, 1)) * rnd.uniform(20, 56), rnd.uniform(86, 120)
        gd.ellipse(sc([(x - 4, y - 2.5), (x + 4, y + 2.5)]), outline=SKD, width=int(1.0 * S))
    im.alpha_composite(clip_to(g, body))
    shade(im, mask_of(blob(cx, 80, 16, 60)), SKL, 10)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        for k in range(4):                                                                   # the bolt-head spots
            x, y = cx + s * (28 + k * 11), 96 + k * 3
            od.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=(206, 196, 170, 255), outline=SKD)
        eye(od, cx + s * 8, 52, 3.2, iris=(60, 40, 20, 255))
        od.ellipse(sc([(cx + s * 9 - 2, 62), (cx + s * 9 + 2, 66)]), fill=SKD)              # the spiracles behind the eyes
    return out


# ---- the violet snail, under its raft of bubbles
VD, VL = (72, 30, 120), (214, 184, 240)


def bubbles(d, rnd, cx, cy, rx, ry, n, rmin, rmax):
    for k in range(n):
        a = rnd.uniform(0, 6.28); r = math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        b = rnd.uniform(rmin, rmax)
        d.ellipse(sc([(x - b, y - b), (x + b, y + b)]), fill=(226, 236, 246, 200), outline=(150, 170, 190, 255), width=max(1, int(0.6 * S)))
        d.arc(sc([(x - b * 0.6, y - b * 0.7), (x + b * 0.2, y)]), 180, 270, fill=(255, 255, 255, 255), width=max(1, int(0.7 * S)))


def violet_side():
    rnd = random.Random(5702)
    im = new(); d = ImageDraw.Draw(im)
    shell = spline([(24, 126), (60, 112), (110, 98), (160, 92), (194, 104), (204, 130), (190, 156), (156, 166), (110, 156), (60, 140), (26, 128)], 14)
    d.polygon(sc(shell), fill=lerpc(VD, VL, 0.4))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(40):                                                                      # deep at the mouth, pale at the spire
        t = k / 39.0
        x = 20 + t * 190
        gd.rectangle(sc([(x, 80), (x + 5, 180)]), fill=lerpc(VL, VD, t ** 0.8))
    for k, x in enumerate((52, 84, 120, 160)):                                               # the sutures, slanting round the spire
        w = 8 + k * 6
        gd.line(sc(spline([(x - w * 0.3, 98 - k * 2), (x + w * 0.2, 126), (x - w * 0.4, 162 + k * 2)], 8)), fill=lerpc(VD, (30, 10, 60), 0.6), width=int(1.6 * S))
        gd.line(sc(spline([(x - w * 0.3 + 3, 98 - k * 2), (x + w * 0.2 + 3, 126), (x - w * 0.4 + 3, 162 + k * 2)], 8)), fill=lerpc(VL, (255, 255, 255), 0.3), width=max(1, int(0.8 * S)))
    im.alpha_composite(clip_to(g, shell))
    shade(im, mask_of(blob(120, 104, 60, 6)), (240, 220, 255, 255), 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(176, 100), (204, 108), (214, 130), (200, 154), (186, 134)], 8)), fill=(46, 16, 80, 255))   # the mouth
    d.polygon(sc(spline([(184, 104), (214, 92), (206, 78), (172, 88)], 6)), fill=(150, 110, 170, 255))              # the foot, up to the raft
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    bubbles(od, rnd, 150, 70, 52, 10, 50, 3, 7)
    for k in range(3):                                                                       # a little dye let go
        x, y = 210 + k * 4, 152 + k * 8
        od.ellipse(sc([(x - 3 - k, y - 3 - k), (x + 3 + k, y + 3 + k)]), fill=(150, 80, 200, 140 - k * 30))
    return out


def violet_top():
    rnd = random.Random(5703)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    shell = spline([(cx, 22), (cx + 14, 60), (cx + 30, 120), (cx + 32, 160), (cx + 20, 186), (cx, 192), (cx - 20, 186), (cx - 32, 160), (cx - 30, 120), (cx - 14, 60), (cx, 22)], 14)
    d.polygon(sc(shell), fill=lerpc(VD, VL, 0.5))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(40):
        t = k / 39.0
        gd.rectangle(sc([(0, 20 + t * 180), (W, 25 + t * 180)]), fill=lerpc(VD, VL, t))
    for k, y in enumerate((50, 78, 108)):
        gd.line(sc(spline([(cx - 30, y + 8), (cx, y - 4), (cx + 30, y + 10)], 6)), fill=lerpc(VD, (30, 10, 60), 0.6), width=int(1.4 * S))
    im.alpha_composite(clip_to(g, shell))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    bubbles(od, rnd, cx, 150, 34, 34, 55, 3, 7)                                              # the raft over the mouth end; the spire shows
    return out


# ---- the schoolmaster
SM, SMD, SMB, SY = (128, 118, 104, 255), (84, 76, 66, 255), (196, 188, 172, 255), (236, 200, 60, 255)


def master_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 112), (18, 88), (22, 112), (18, 140), (46, 118)], 8)), fill=SY)                      # the tail, yellow
    d.polygon(sc(spline([(50, 112), (28, 96), (30, 112), (28, 130), (50, 116)], 8)), fill=SM)
    d.polygon(sc(spline([(70, 84), (92, 58), (150, 60), (170, 80)], 8)), fill=SY)                                    # the spiny dorsal, edged
    d.polygon(sc(spline([(72, 86), (94, 64), (148, 66), (166, 82)], 8)), fill=SMD)
    for k in range(9): d.line(sc([(80 + k * 10, 84), (86 + k * 9, 62)]), fill=SY, width=max(1, int(0.7 * S)))
    d.polygon(sc(spline([(80, 144), (96, 166), (124, 150)], 6)), fill=SY)
    body = spline([(44, 114), (70, 88), (120, 76), (168, 82), (200, 100), (212, 120), (204, 138), (170, 150), (120, 154), (70, 142), (44, 118)], 14)
    d.polygon(sc(body), fill=SM)
    shade(im, mask_of(blob(130, 142, 70, 14)), SMB, 10)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(7): gd.line(sc([(70 + k * 18, 92), (64 + k * 18, 140)]), fill=(118, 108, 94, 255), width=int(3 * S))   # faint bars
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(150, 118), (126, 106), (122, 124)], 6)), fill=SY, outline=OL)
    eye(od, 180, 100, 5.5, iris=(120, 40, 30, 255))
    od.line(sc([(171, 92), (189, 95)]), fill=OL, width=int(1.6 * S))                                                 # the stern brow
    od.line(sc(spline([(212, 120), (200, 128), (186, 126)], 6)), fill=OL, width=int(1.4 * S))                        # the heavy jaw
    od.polygon(sc([(206, 122), (208, 126), (204, 126)]), fill=(250, 250, 250, 255))                                  # a canine
    return out


def master_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 176), (cx - 22, 214), (cx + 22, 214), (cx, 176)], 6)), fill=SY)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 16, 80), (cx + s * 40, 104), (cx + s * 16, 104)], 6)), fill=SY)
    body = spline([(cx, 18), (cx + 18, 34), (cx + 26, 80), (cx + 18, 140), (cx + 6, 180), (cx - 6, 180), (cx - 18, 140), (cx - 26, 80), (cx - 18, 34), (cx, 18)], 12)
    d.polygon(sc(body), fill=SM)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 52), (cx, 168)]), fill=SMD, width=int(2.0 * S))
    for s in (-1, 1):
        eye(od, cx + s * 13, 40, 4, iris=(120, 40, 30, 255))
        od.line(sc([(cx + s * 8, 34), (cx + s * 18, 33)]), fill=OL, width=int(1.2 * S))
    return out


# ---- the sea gooseberry
RB = [(255, 90, 90), (255, 170, 60), (250, 236, 90), (110, 220, 110), (90, 200, 255), (170, 110, 240)]


def threads(d, pts, rnd):
    d.line(sc(pts), fill=(240, 220, 200, 200), width=max(1, int(0.9 * S)))
    for i in range(1, len(pts) - 1, 2):                                                      # the side threads
        x, y = pts[i]; x2, y2 = pts[i + 1]
        a = math.atan2(y2 - y, x2 - x) + rnd.choice((-1, 1)) * 1.1
        d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=(240, 220, 200, 170), width=max(1, int(0.6 * S)))


def berry(cx, cy, rx, ry, rows_vertical, trail, rnd):
    im = new(); d = ImageDraw.Draw(im)
    body = blob(cx, cy, rx, ry)
    d.polygon(sc(body), fill=(196, 240, 236, 95))
    shade(im, mask_of(blob(cx - rx * 0.3, cy - ry * 0.3, rx * 0.4, ry * 0.35)), (255, 255, 255, 255), 8)
    out = outlined(im, 0.8)
    od = ImageDraw.Draw(out)
    od.polygon(sc(blob(cx, cy, rx * 0.25, ry * 0.4)), fill=(230, 200, 150, 150))            # the gut, a little amber
    for k in range(8):                                                                       # the comb rows, a rainbow running down each
        if rows_vertical:
            ph = (k + 0.5) / 8.0 * math.pi
            if math.sin(ph) < 0.35: continue                                                 # the rows round the back are not seen
            off = math.cos(ph) * rx * 0.92
            pts = [(cx + off * math.sin(u * math.pi), cy - ry + u * 2 * ry) for u in [j / 12.0 for j in range(1, 12)]]
        else:
            a = k * 6.283 / 8
            pts = [(cx + math.cos(a) * rx * u, cy + math.sin(a) * ry * u) for u in [j / 10.0 for j in range(3, 10)]]
        for j in range(len(pts) - 1):
            c = RB[(j + k * 2) % len(RB)]
            od.line(sc([pts[j], pts[j + 1]]), fill=c + (235,), width=int(1.5 * S))
    for tp in trail: threads(od, tp, rnd)
    return out


def berry_side():
    rnd = random.Random(5704)
    t1 = spline([(100, 120), (70, 130), (40, 122), (14, 136)], 10)
    t2 = spline([(100, 126), (74, 146), (44, 150), (18, 166)], 10)
    return berry(130, 112, 34, 40, True, [t1, t2], rnd)


def berry_top():
    rnd = random.Random(5705)
    t1 = spline([(106, 140), (100, 170), (108, 196), (98, 216)], 10)
    t2 = spline([(118, 140), (124, 168), (116, 194), (126, 214)], 10)
    return berry(112, 100, 38, 38, False, [t1, t2], rnd)


st = skate_top()
# (redrawn in art_redraw590.py) save_all('Fish_Pit_SleeperSkate', rot90(st), st, flip=True)
save_all('Fish_Pit_VioletSnail', violet_side(), violet_top())
save_all('Fish_Pit_Schoolmaster', master_side(), master_top())
save_all('Fish_Pit_SeaGooseberry', berry_side(), berry_top())
print('ok')
