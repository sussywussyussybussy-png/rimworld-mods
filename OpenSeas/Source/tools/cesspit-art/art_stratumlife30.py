# The stratum's new life, XXX (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_BubbleEye     a bubble-eye of the drowned bathhouse: a fancy goldfish with no back fin, red-gold and white,
#                          its eyes turned up to the ceiling and under each a great soft sac of water that wobbles as it
#                          swims, and a long double tail; side on, and from above
#   Fish_Pit_PyjamaShark   a pyjama shark of the drowned nursery: a slim little catshark striped nose to tail in long
#                          dark stripes on grey-cream, like a child's pyjamas, that curls up with its tail over its eyes;
#                          side on, and from above
#   Fish_Pit_Seamoth       a seamoth of the drowned planetarium: a small flat armoured fish in brown and gold plates, a
#                          long snout, and two great wing fins it spreads flat like a winged horse; side on, and from above
#   Fish_Pit_BiscuitStar   a biscuit star of the drowned bakery: a thick five-sided sea star with short round arms, the
#                          colour of a biscuit, a crust of pale plates round its edge; side on, and from above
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



def spots(im, body, rnd, n, col, rmin, rmax):
    g = new(); gd = ImageDraw.Draw(g)
    m = mask_of(body)
    for k in range(n):
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.uniform(rmin, rmax)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g)


def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


# ---- the bubble-eye
GO, GW, GF = (232, 110, 40, 255), (246, 236, 220, 255), (250, 170, 110, 215)


def bubble_side():
    rnd = random.Random(5401)
    im = new(); d = ImageDraw.Draw(im)
    for k, dy in enumerate((-16, 10)):                                                     # the double tail, trailing
        d.polygon(sc(spline([(64, 112), (36, 100 + dy), (8, 96 + dy * 1.6), (14, 116 + dy * 1.4), (40, 118 + dy * 0.5), (64, 116)], 10)), fill=GF)
    d.polygon(sc(spline([(110, 150), (96, 176), (120, 170), (128, 152)], 6)), fill=GF)        # the anal fins
    body = spline([(62, 114), (80, 86), (120, 74), (160, 80), (184, 100), (186, 124), (168, 146), (120, 156), (80, 144), (62, 116)], 14)
    d.polygon(sc(body), fill=GW)
    g = new(); gd = ImageDraw.Draw(g)                                                       # the red-gold patches on white
    gd.polygon(sc(blob(110, 96, 44, 26)), fill=GO); gd.polygon(sc(blob(150, 124, 22, 16)), fill=GO); gd.polygon(sc(blob(80, 120, 16, 14)), fill=GO)
    im.alpha_composite(clip_to(g, body))
    shade(im, mask_of(blob(120, 150, 60, 12)), (255, 250, 240, 255), 8)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(144, 126), (128, 144), (148, 140)], 6)), fill=GF, outline=OL)      # the pectoral
    sac = blob(176, 132, 22, 18)                                                            # the great soft sac under the eye
    sl = new(); sd = ImageDraw.Draw(sl)
    sd.polygon(sc(sac), fill=(255, 214, 196, 200))
    sd.ellipse(sc([(168, 122), (180, 130)]), fill=(255, 255, 255, 200))
    out.alpha_composite(sl)
    od = ImageDraw.Draw(out)
    od.polygon(sc(sac), outline=(150, 100, 80, 255))
    eye(od, 176, 104, 5.5, iris=(20, 20, 26, 255))                                          # turned up to the ceiling
    od.arc(sc([(170, 96), (184, 106)]), 180, 360, fill=OL, width=int(1.0 * S))
    return out


def bubble_top():
    rnd = random.Random(5402)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        d.polygon(sc(spline([(cx, 150), (cx + s * 30, 186), (cx + s * 40, 216), (cx + s * 10, 196), (cx, 160)], 10)), fill=GF)
    body = spline([(cx, 42), (cx + 22, 62), (cx + 26, 110), (cx + 16, 150), (cx, 164), (cx - 16, 150), (cx - 26, 110), (cx - 22, 62), (cx, 42)], 12)
    d.polygon(sc(body), fill=GO)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(blob(cx + 6, 120, 14, 22)), fill=GW); gd.polygon(sc(blob(cx - 10, 84, 10, 12)), fill=GW)
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    for s in (-1, 1):                                                                       # the two sacs either side of the head
        sl = new(); sd = ImageDraw.Draw(sl)
        sac = blob(cx + s * 30, 62, 18, 20)
        sd.polygon(sc(sac), fill=(255, 214, 196, 200))
        sd.ellipse(sc([(cx + s * 30 - 8, 50), (cx + s * 30 - 1, 58)]), fill=(255, 255, 255, 200))
        out.alpha_composite(sl)
        od = ImageDraw.Draw(out)
        od.polygon(sc(sac), outline=(150, 100, 80, 255))
        eye(od, cx + s * 16, 56, 4.5, iris=(20, 20, 26, 255))
    return out


# ---- the pyjama shark
PC, PS = (200, 192, 170, 255), (52, 40, 34, 255)


def pyjama_side():
    rnd = random.Random(5403)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 114), (14, 104), (6, 120), (40, 122)], 8)), fill=PC)            # the low tail
    d.polygon(sc(spline([(100, 98), (108, 82), (118, 98)], 6)), fill=PC)                      # two little back fins, far back
    d.polygon(sc(spline([(66, 106), (72, 94), (80, 106)], 6)), fill=PC)
    d.polygon(sc(spline([(150, 124), (144, 144), (164, 128)], 6)), fill=PC)
    body = spline([(36, 118), (70, 106), (120, 98), (170, 100), (200, 108), (212, 118), (200, 126), (160, 132), (110, 130), (70, 126), (36, 120)], 16)
    d.polygon(sc(body), fill=PC)
    g = new(); gd = ImageDraw.Draw(g)                                                       # the stripes, nose to tail
    for k, y in enumerate((100, 106, 112, 118, 124)):
        gd.line(sc(spline([(30, 118 + (y - 116) * 0.25), (90, y + 2), (150, y - 1), (214, 116 + (y - 116) * 0.35)], 10)), fill=PS, width=int(2.4 * S))
    im.alpha_composite(clip_to(g, body))
    for k in range(5):                                                                      # stripes on the fins too
        pass
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 192, 112, 3.4, iris=(150, 120, 40, 255))
    od.line(sc([(196, 122), (206, 120)]), fill=OL, width=int(0.8 * S))
    for k in range(4): od.line(sc([(176 - k * 4, 108), (176 - k * 4, 118)]), fill=(90, 80, 70, 255), width=int(0.5 * S))   # the gill slits
    return out


def pyjama_top():
    rnd = random.Random(5404)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 10, 64), (cx + s * 34, 88), (cx + s * 10, 84)], 6)), fill=PC)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 6, 120), (cx + s * 18, 134), (cx + s * 6, 132)], 6)), fill=PC)
    body = spline([(cx, 18), (cx + 10, 30), (cx + 13, 70), (cx + 9, 130), (cx + 4, 190), (cx, 214), (cx - 4, 190), (cx - 9, 130), (cx - 13, 70), (cx - 10, 30), (cx, 18)], 14)
    d.polygon(sc(body), fill=PC)
    g = new(); gd = ImageDraw.Draw(g)
    for x in (-9, -4.5, 0, 4.5, 9):
        gd.line(sc(spline([(cx + x * 0.5, 20), (cx + x * 1.1, 70), (cx + x * 0.7, 150), (cx + x * 0.2, 214)], 10)), fill=PS, width=int(2.0 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 8, 34, 2.6, iris=(150, 120, 40, 255))
    return out


# ---- the seamoth
MB, MG, MD = (150, 112, 70, 255), (210, 170, 90, 255), (96, 70, 44, 255)


def plates(od, pts, col, w=0.8):
    for a, b in zip(pts, pts[1:]): od.line(sc([a, b]), fill=col, width=max(1, int(w * S)))


def moth_side():
    rnd = random.Random(5405)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(120, 118), (80, 126), (40, 134), (90, 130), (130, 124)], 8)), fill=(200, 170, 110, 170))   # the wing, flat, seen edge on
    d.polygon(sc(spline([(46, 120), (30, 112), (26, 126), (46, 124)], 6)), fill=MB)
    body = spline([(44, 122), (70, 116), (110, 106), (150, 104), (176, 110), (184, 120), (170, 128), (120, 130), (70, 128), (44, 124)], 14)
    d.polygon(sc(body), fill=MB)
    d.polygon(sc(spline([(180, 114), (206, 116), (214, 119), (206, 122), (182, 122)], 6)), fill=MG)   # the long snout
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in range(58, 176, 12): od.line(sc([(x, 128), (x + 4, 110 - max(0, 140 - x) * 0.05)]), fill=MD, width=int(0.8 * S))
    od.line(sc(spline([(46, 123), (110, 116), (176, 116)], 8)), fill=MG, width=int(1.0 * S))
    eye(od, 168, 114, 4, iris=(40, 30, 20, 255))
    return out


def moth_top():
    rnd = random.Random(5406)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):                                                                       # the great wing fins, spread flat
        wing = spline([(cx + s * 12, 80), (cx + s * 50, 62), (cx + s * 88, 76), (cx + s * 96, 104), (cx + s * 70, 126), (cx + s * 30, 128), (cx + s * 12, 118)], 14)
        wl = new(); wd = ImageDraw.Draw(wl)
        wd.polygon(sc(wing), fill=(214, 186, 126, 200))
        for k in range(7):                                                                  # the rays
            a = -0.5 + k * 0.22
            wd.line(sc([(cx + s * 14, 96), (cx + s * (14 + math.cos(a) * 82), 96 + math.sin(a) * 30)]), fill=(150, 110, 60, 230), width=int(0.9 * S))
        for k in range(9):                                                                  # brown blotches, and a dark edge
            x, y = cx + s * rnd.uniform(30, 80), rnd.uniform(74, 120)
            wd.ellipse(sc([(x - 5, y - 4), (x + 5, y + 4)]), fill=(110, 74, 40, 170))
        wd.line(sc(wing[len(wing) // 6: len(wing) * 5 // 6]), fill=(96, 64, 36, 230), width=int(2.4 * S))
        clip_to(wl, wing)
        im.alpha_composite(wl)
    d = ImageDraw.Draw(im)
    body = spline([(cx, 52), (cx + 16, 70), (cx + 18, 110), (cx + 10, 140), (cx + 4, 190), (cx, 200), (cx - 4, 190), (cx - 10, 140), (cx - 18, 110), (cx - 16, 70), (cx, 52)], 14)
    d.polygon(sc(body), fill=MB)
    d.polygon(sc(spline([(cx, 200), (cx - 8, 214), (cx + 8, 214)], 4)), fill=MB)
    d.polygon(sc(spline([(cx - 4, 54), (cx, 18), (cx + 4, 54)], 6)), fill=MG)                # the snout, like a horn
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for y in range(76, 196, 10): od.line(sc([(cx - 15 + max(0, y - 140) * 0.18, y), (cx + 15 - max(0, y - 140) * 0.18, y)]), fill=MD, width=int(0.8 * S))
    od.line(sc([(cx, 70), (cx, 196)]), fill=MG, width=int(1.0 * S))
    for s in (-1, 1): eye(od, cx + s * 12, 66, 3.4, iris=(40, 30, 20, 255))
    return out


# ---- the biscuit star
BB, BC, BE = (206, 150, 84, 255), (236, 204, 150, 255), (170, 110, 56, 255)


def biscuit_outline(cx, cy, R, arm=0.18):
    pts = []
    for k in range(5 * 12):
        a = -math.pi / 2 + k * 2 * math.pi / 60
        f = 1 + arm * math.cos(5 * (a + math.pi / 2))
        pts.append((cx + math.cos(a) * R * f, cy + math.sin(a) * R * f))
    return pts


def biscuit_top():
    rnd = random.Random(5407)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    body = biscuit_outline(cx, cy, 86)
    d.polygon(sc(body), fill=BE)
    d.polygon(sc(biscuit_outline(cx, cy, 72)), fill=BB)
    shade(im, mask_of(blob(cx - 10, cy - 12, 40, 36)), (226, 176, 110, 255), 14)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    edge = biscuit_outline(cx, cy, 79)                                                      # the crust of pale plates round the edge
    for k in range(0, len(edge), 2):
        x, y = edge[k]
        od.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=BC, outline=BE)
    for k in range(5):                                                                      # a line of plates up each arm
        a = -math.pi / 2 + k * 2 * math.pi / 5
        for j in range(1, 6):
            x, y = cx + math.cos(a) * j * 12, cy + math.sin(a) * j * 12
            od.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), fill=(222, 180, 120, 255), outline=BE)
    for k in range(60):                                                                     # the granules, like sugar
        a, r = rnd.uniform(0, 6.28), rnd.uniform(0, 64)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        od.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(246, 232, 200, 255))
    od.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(160, 100, 50, 255), outline=BE)
    return out


def biscuit_side():
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(30, 128), (40, 110), (80, 100), (144, 100), (184, 110), (194, 128), (180, 136), (44, 136), (30, 128)], 14)
    d.polygon(sc(body), fill=BB)
    shade(im, mask_of(blob(112, 104, 70, 8)), (226, 176, 110, 255), 8)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in range(40, 190, 10): od.ellipse(sc([(x - 5, 124), (x + 5, 134)]), fill=BC, outline=BE)
    for x in range(54, 176, 9): od.ellipse(sc([(x - 1, 106), (x + 1, 108)]), fill=(246, 232, 200, 255))
    for x in range(44, 186, 8): od.line(sc([(x, 136), (x + 2, 140)]), fill=(240, 200, 170, 255), width=int(1.0 * S))   # tube feet
    return out


save_all('Fish_Pit_BubbleEye', bubble_side(), bubble_top())
save_all('Fish_Pit_PyjamaShark', pyjama_side(), pyjama_top())
save_all('Fish_Pit_Seamoth', moth_side(), moth_top())
save_all('Fish_Pit_BiscuitStar', biscuit_side(), biscuit_top())
