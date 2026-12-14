# Redraw (13 Dec): two of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_ThrowingEel  the throwing genet: a slim long-bodied genet, clay-grey with rows of dark spots running into
#                         stripes down the back, a pointed face, big round ears, and a long tail ringed dark and light
#                         like the throwing rings on a pot; side on, and from above with the tail curled round
#   Fish_Pit_BrineCrab    the brine sanderling: a round little shorebird, pale grey scalloped back, white front blushed
#                         brine pink, black bill and legs, a dark shoulder patch, running; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_genetsanderling.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the throwing genet
CL, CLD, CLL, SPOT = (176, 168, 152, 255), (120, 112, 100, 255), (222, 216, 200, 255), (52, 46, 42, 255)


def ringed_tail(d, pts, w0, w1, rings=11):
    top, bot = tubei(pts, [w0 + (w1 - w0) * k / (len(pts) - 1) for k in range(len(pts))])
    d.polygon(sc(poly(top, bot)), fill=CL)
    n = len(pts)
    for k in range(rings):                                   # the dark rings, like throwing rings on a pot
        i0 = int(n * (k + 0.15) / rings); i1 = min(n - 1, int(n * (k + 0.6) / rings))
        seg = poly(top[i0:i1 + 1], bot[i0:i1 + 1])
        if len(seg) > 2: d.polygon(sc(seg), fill=SPOT)
    i = n - 1
    d.polygon(sc(poly(top[int(n * 0.92):], bot[int(n * 0.92):])), fill=SPOT)    # the dark tip


def genet():
    rnd = random.Random(4350)
    im = new(); d = ImageDraw.Draw(im)
    # the far legs first
    for x, dx in ((150, -2), (84, 2)):
        d.line(sc([(x, 128), (x + dx, 158), (x + dx + 3, 160)]), fill=CLD, width=int(6 * S))
    # the tail: long, low, curving up at the end
    tail = spline([(66, 112), (44, 118), (24, 124), (10, 116), (6, 100)], 8)
    ringed_tail(d, tail, 13, 7)
    # the body: long and low, a deep chest, slung between the legs
    body = spline([(62, 104), (90, 96), (130, 96), (158, 100), (170, 112), (160, 130), (120, 134), (82, 132), (62, 122), (62, 104)], 10)
    d.polygon(sc(body), fill=CL)
    shade(im, mask_of(blob(116, 130, 54, 6)), CLL[:3] + (220,), 3)
    m = new(); md = ImageDraw.Draw(m)
    for row, (y0, n) in enumerate([(100, 0), (106, 7), (114, 8), (122, 6)]):   # stripes on the spine, spots below
        for k in range(n):
            x = 74 + k * 12 + (row % 2) * 6 + rnd.uniform(-2, 2)
            md.ellipse(sc([(x - 3.6, y0 - 2.4), (x + 3.6, y0 + 2.4)]), fill=SPOT)
    md.line(sc(spline([(64, 102), (100, 96), (140, 96), (160, 102)], 6)), fill=SPOT, width=int(3 * S))   # the dorsal crest
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    # the near legs, the cat's feet
    for x, dx in ((160, 2), (76, -2)):
        d.line(sc([(x, 120), (x + dx, 158)]), fill=CL, width=int(8 * S))
        d.ellipse(sc([(x + dx - 5, 156), (x + dx + 6, 163)]), fill=CL)
        for k in range(2): d.line(sc([(x - 3, 132 + k * 6), (x + 3, 131 + k * 6)]), fill=SPOT, width=int(1.4 * S))
    # the head: pointed face, big round ears
    head = spline([(160, 100), (172, 90), (190, 92), (206, 102), (198, 108), (176, 112), (162, 110), (160, 100)], 8)
    for ex, ey in ((172, 80), (184, 78)):
        ear = blob(ex, ey, 7, 9)
        d.polygon(sc(ear), fill=CL)
        d.polygon(sc(blob(ex, ey + 1, 4, 5.5)), fill=(214, 204, 188, 255))
    d.polygon(sc(head), fill=CL)
    d.polygon(sc([(184, 104), (206, 102), (198, 110), (184, 110)]), fill=CLL)                       # the pale muzzle
    d.line(sc([(176, 92), (168, 108)]), fill=SPOT, width=int(1.6 * S))                              # the face stripes
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 186, 96, 3.6, iris=(140, 110, 40, 255))
    od.ellipse(sc([(185, 94), (188, 98)]), fill=(10, 10, 10, 255))
    od.ellipse(sc([(203, 100), (208, 104)]), fill=(40, 30, 30, 255))                               # the nose
    for k in range(3): od.line(sc([(198, 106), (214, 100 + k * 5)]), fill=(230, 230, 220, 200), width=max(1, int(0.5 * S)))
    return out


def genet_top():
    rnd = random.Random(4351)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 168), (cx + 6, 190), (cx + 30, 204), (cx + 56, 196), (cx + 64, 172)], 8)   # curled round
    ringed_tail(d, tail, 13, 7)
    for y, s in ((72, 1), (72, -1), (144, 1), (144, -1)):                                           # the feet
        d.line(sc([(cx + s * 12, y), (cx + s * 26, y + 6)]), fill=CL, width=int(7 * S))
        d.ellipse(sc([(cx + s * 26 - 5, y + 2), (cx + s * 26 + 5, y + 10)]), fill=CL)
    body = blob(cx, 112, 20, 60)
    d.polygon(sc(body), fill=CL)
    m = new(); md = ImageDraw.Draw(m)
    md.line(sc([(cx, 56), (cx, 166)]), fill=SPOT, width=int(4 * S))
    for k in range(9):
        for s in (-1, 1):
            y = 66 + k * 11 + (s > 0) * 5
            md.ellipse(sc([(cx + s * 10 - 3, y - 2.4), (cx + s * 10 + 3, y + 2.4)]), fill=SPOT)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 12, 40, 7, 8)), fill=CL)                          # ears
    d.polygon(sc(spline([(cx - 14, 52), (cx - 12, 38), (cx, 22), (cx + 12, 38), (cx + 14, 52), (cx - 14, 52)], 6)), fill=CL)
    d.polygon(sc([(cx - 4, 30), (cx, 20), (cx + 4, 30)]), fill=CLL)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 6, 36, 2.6, iris=(140, 110, 40, 255))
    od.ellipse(sc([(cx - 2, 19), (cx + 2, 23)]), fill=(40, 30, 30, 255))
    return out


# ---------------------------------------------------------------- the brine sanderling
GR, GRD, WH, PK, BK = (176, 178, 176, 255), (110, 112, 112, 255), (248, 246, 244, 255), (238, 190, 196, 255), (24, 24, 26, 255)


def sanderling():
    rnd = random.Random(4352)
    im = new(); d = ImageDraw.Draw(im)
    # the legs, black, running: one forward, one back
    d.line(sc([(104, 138), (118, 164), (130, 182)]), fill=BK, width=int(3 * S))
    d.line(sc([(96, 138), (88, 166), (70, 178)]), fill=BK, width=int(3 * S))
    for (x, y, a) in ((130, 182, 0.2), (70, 178, 2.9)):
        for k in (-0.5, 0, 0.5): d.line(sc([(x, y), (x + math.cos(a + k) * 8, y + math.sin(a + k) * 3)]), fill=BK, width=int(1.6 * S))
    body = spline([(56, 104), (80, 84), (124, 80), (150, 88), (160, 104), (150, 128), (118, 142), (80, 136), (56, 118), (40, 110), (56, 104)], 10)
    d.polygon(sc(body), fill=WH)
    shade(im, mask_of(blob(116, 128, 30, 14)), PK[:3] + (230,), 6)                                 # the brine blush
    # the folded wing, scalloped grey, a dark shoulder
    wing = spline([(60, 104), (84, 88), (126, 90), (140, 104), (120, 116), (80, 118), (44, 110), (60, 104)], 8)
    d.polygon(sc(wing), fill=GR)
    for k in range(6):
        for j in range(2):
            x, y = 70 + k * 11 + j * 5, 96 + j * 8
            d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 20, 160, fill=GRD, width=max(1, int(0.9 * S)))
    d.polygon(sc(blob(126, 96, 8, 6)), fill=(60, 62, 64, 255))                                      # the dark shoulder
    d.polygon(sc([(44, 110), (24, 104), (28, 114), (48, 116)]), fill=(70, 72, 72, 255))            # the wing tips past the tail
    # the head: round, pale grey cap, black bill straight
    head = blob(160, 84, 17, 15)
    d.polygon(sc(head), fill=WH)
    shade(im, mask_of(blob(158, 74, 16, 7)), GR[:3] + (230,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(174, 84), (204, 90), (174, 90)]), fill=BK)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(163, 78), (170, 85)]), fill=BK)
    od.ellipse(sc([(164, 79), (166.4, 81.4)]), fill=(255, 255, 255, 230))
    return out


def sanderling_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    body = blob(cx, 116, 34, 48)
    d.polygon(sc(body), fill=WH)
    for s in (-1, 1):                                        # the wings folded on the back
        wing = spline([(cx + s * 4, 78), (cx + s * 30, 94), (cx + s * 28, 140), (cx + s * 10, 178), (cx + s * 2, 150), (cx + s * 4, 78)], 8)
        d.polygon(sc(wing), fill=GR)
        for k in range(6):
            y = 94 + k * 11
            d.arc(sc([(cx + s * 16 - 6, y - 4), (cx + s * 16 + 6, y + 4)]), 20, 160, fill=GRD, width=max(1, int(0.9 * S)))
        d.polygon(sc(blob(cx + s * 22, 90, 6, 7)), fill=(60, 62, 64, 255))
    d.polygon(sc([(cx - 6, 162), (cx, 186), (cx + 6, 162)]), fill=(70, 72, 72, 255))
    head = blob(cx, 62, 17, 17)
    d.polygon(sc(head), fill=WH)
    shade(im, mask_of(blob(cx, 62, 9, 14)), GR[:3] + (230,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 3, 48), (cx, 20), (cx + 3, 48)]), fill=BK)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(cx + s * 11 - 3, 54), (cx + s * 11 + 3, 60)]), fill=BK)
    return out


save_all('Fish_Pit_ThrowingEel', genet(), genet_top())
save_all('Fish_Pit_BrineCrab', sanderling(), sanderling_top())
print('ok')
