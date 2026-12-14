# The stratum's new life, XX (13 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_SeaButterfly  a sea butterfly of the glass forest from above: a snail no bigger than a lentil with a shell
#                          of clear glass, and two wings where its foot should be, flapping it up through the water
#   Fish_Pit_QueueLobster  a spiny lobster of the sunken city from above: no great claws, two thick spiny horns out in
#                          front, tan and brown, cream spots on the tail; they walk the streets by night in a queue
#   Fish_Pit_SalpChain     a chain of salps of the jellyfish bloom from above: clear barrels, each a glass lantern with
#                          a gut like an orange coal in it and its muscle hoops, joined end to end in a long curving chain
#   Fish_Pit_HorseshoeCrab a horseshoe crab of the amber trench from above: the domed horseshoe of the head shield, the
#                          spined plate behind, the long spike of a tail, an olive brown older than the amber
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife20.py "<mod>/Textures/OpenSeas"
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




def seabutterfly():
    rnd = random.Random(4551)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the two wings, spread wide and translucent, veined
    for s in (-1, 1):
        w = spline([(cx + s * 8, 96), (cx + s * 40, 62), (cx + s * 84, 60), (cx + s * 96, 84), (cx + s * 78, 112), (cx + s * 36, 120), (cx + s * 8, 112)], 8)
        d.polygon(sc(w), fill=(214, 226, 236, 170))
        for k in range(5):
            a = -0.9 + k * 0.38
            d.line(sc(spline([(cx + s * 10, 104), (cx + s * (28 + k * 4), 100 + math.sin(a) * 14), (cx + s * (56 + k * 6), 92 + math.sin(a) * 24)], 5)), fill=(160, 180, 200, 200), width=max(1, int(0.8 * S)))
    # the glass shell: a clear cone, pointed behind, with the coil of the body showing through it
    shell = spline([(cx, 60), (cx + 22, 78), (cx + 26, 112), (cx + 16, 156), (cx, 190), (cx - 16, 156), (cx - 26, 112), (cx - 22, 78), (cx, 60)], 8)
    d.polygon(sc(shell), fill=(206, 230, 236, 150))
    gut = blob(cx, 120, 11, 26)
    d.polygon(sc(gut), fill=(216, 120, 60, 235))                                                       # the body, orange, inside
    d.polygon(sc(blob(cx, 134, 6, 10)), fill=(240, 170, 90, 255))
    d.polygon(sc(blob(cx, 70, 12, 10)), fill=(190, 140, 120, 230))                                     # the head end, out of the mouth of the shell
    for k in range(4):                                                                                 # growth lines across the glass
        y = 92 + k * 22
        d.arc(sc([(cx - 24 + k * 2, y - 8), (cx + 24 - k * 2, y + 8)]), 10, 170, fill=(150, 190, 204, 220), width=max(1, int(0.8 * S)))
    d.line(sc([(cx - 10, 84), (cx - 14, 150)]), fill=(255, 255, 255, 200), width=int(2.2 * S))         # the shine on the glass
    out = outlined(im, 1.2)
    return out


def queuelobster():
    rnd = random.Random(4552)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    TN, BR, CR = (176, 120, 70, 255), (120, 74, 44, 255), (236, 216, 160, 255)
    # the horns: two thick spiny antennae, the length of the body, out in front and curving apart
    for s in (-1, 1):
        horn = spline([(cx + s * 8, 66), (cx + s * 16, 40), (cx + s * 30, 16), (cx + s * 50, 2)], 8)
        feeler(d, horn, BR, 4.4)
        for k in range(2, len(horn) - 1, 2):
            x, y = horn[k]
            d.line(sc([(x, y), (x + s * 3, y + 2)]), fill=CR, width=max(1, int(0.9 * S)))
        feeler(d, spline([(cx + s * 3, 62), (cx + s * 6, 46), (cx + s * 4, 34)], 4), TN, 1.2)          # the little feelers between
    # the walking legs, banded
    for s in (-1, 1):
        for k in range(5):
            y0 = 76 + k * 9
            d.line(sc([(cx + s * 14, y0), (cx + s * 34, y0 - 4 + k * 3), (cx + s * 40, y0 + 12 + k * 3)]), fill=BR, width=int(2.4 * S), joint='curve')
            d.line(sc([(cx + s * 30, y0 - 3 + k * 3), (cx + s * 33, y0 - 2 + k * 3)]), fill=CR, width=int(2.4 * S))
    cara = spline([(cx, 58), (cx + 14, 64), (cx + 18, 90), (cx + 17, 120), (cx, 126), (cx - 17, 120), (cx - 18, 90), (cx - 14, 64), (cx, 58)], 6)
    d.polygon(sc(cara), fill=TN)
    spine = [(cx, 124), (cx, 138), (cx, 152), (cx, 166), (cx, 180), (cx, 192)]
    seg_body(d, spine, [30, 30, 28, 24, 20, 16], [TN, (190, 132, 82, 255)])
    for k, a in enumerate((-0.9, -0.45, 0, 0.45, 0.9)):
        d.polygon(sc([(cx, 190), (cx + math.sin(a) * 24 - 6, 190 + math.cos(a) * 24), (cx + math.sin(a) * 24 + 6, 190 + math.cos(a) * 24)]), fill=(150, 96, 56, 255), outline=OL)
    mottle(im, cara, rnd, 70, [BR[:3] + (220,), (90, 54, 30, 200)], 0.8, 1.8, 0.1)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 9 - 3.5, 142), (cx + s * 9 + 3.5, 149)]), fill=CR, outline=OL)   # the two cream spots on the tail
    for k in range(14):                                                                                # the spines on the shell
        x, y = cx + rnd.uniform(-13, 13), rnd.uniform(64, 116)
        d.polygon(sc([(x - 1.4, y + 1.2), (x + 1.4, y + 1.2), (x, y - 2.2)]), fill=(214, 170, 110, 255), outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 4, 60), (cx + s * 10, 50), (cx + s * 11, 60)]), fill=TN, outline=OL)   # the horns over the eyes
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 60, 2.4, iris=(14, 12, 10, 255))
    return out


def salpchain():
    rnd = random.Random(4553)
    im = new(); d = ImageDraw.Draw(im)
    # the chain, curving down the picture, each salp a clear barrel with its gut glowing
    pts = spline([(100, 10), (126, 50), (112, 100), (96, 150), (118, 214)], 30)
    n = 7
    cells = []
    acc = [0.0]
    for i in range(1, len(pts)): acc.append(acc[-1] + math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]))
    for k in range(n):
        want = acc[-1] * (k + 0.5) / n
        i = 0
        while i < len(pts) - 2 and acc[i + 1] < want: i += 1
        x, y = pts[i]; x2, y2 = pts[i + 1]
        a = math.atan2(y2 - y, x2 - x)
        cells.append((x, y, a))
    lay = new(); ld = ImageDraw.Draw(lay)
    for (x, y, a) in cells:
        ca, sa = math.cos(a), math.sin(a)
        def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
        barrel = [P(math.cos(t) * 17, math.sin(t) * 13 * (1 - 0.15 * abs(math.cos(t)))) for t in [i * 6.283 / 40 for i in range(40)]]
        ld.polygon(sc(barrel), fill=(200, 228, 236, 120), outline=(150, 190, 206, 230))
        for u in (-9, -3, 3, 9):                                                                       # the muscle hoops round the barrel
            ld.line(sc([P(u, -12 + abs(u) * 0.3), P(u + 2, 12 - abs(u) * 0.3)]), fill=(170, 206, 220, 200), width=max(1, int(0.9 * S)))
        ld.polygon(sc([P(6, -4), P(11, 0), P(6, 4), P(3, 0)]), fill=(226, 120, 50, 255), outline=(150, 70, 30, 255))   # the gut, an orange coal
    glow = lay.split()[3].point(lambda v: 0)
    im.alpha_composite(lay)
    out = outlined(im, 1.0)
    # the guts glow a little
    gl = new(); gd = ImageDraw.Draw(gl)
    for (x, y, a) in cells:
        gx, gy = x + math.cos(a) * 7, y + math.sin(a) * 7
        gd.ellipse(sc([(gx - 8, gy - 8), (gx + 8, gy + 8)]), fill=(255, 160, 80, 110))
    gl = gl.filter(ImageFilter.GaussianBlur(5 * S))
    res = Image.new('RGBA', out.size, (0, 0, 0, 0)); res.alpha_composite(out); res.alpha_composite(gl)
    return res


def horseshoecrab():
    rnd = random.Random(4554)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    OLV, OLD, OLL = (112, 98, 62, 255), (80, 68, 42, 255), (146, 130, 86, 255)
    # the tail spike, behind it all
    d.line(sc([(cx, 150), (cx + 2, 190), (cx + 6, 222)]), fill=OLD, width=int(5 * S), joint='curve')
    d.line(sc([(cx, 150), (cx + 2, 190), (cx + 6, 222)]), fill=OLV, width=int(3 * S), joint='curve')
    # the plate behind the head: six-sided, the edge spined
    pl = [(cx - 32, 116), (cx + 32, 116), (cx + 28, 140), (cx + 12, 160), (cx - 12, 160), (cx - 28, 140)]
    for k in range(6):                                                                                 # the movable spines along its edges
        for s in (-1, 1):
            y = 122 + k * 6
            x = cx + s * (31 - k * 2.6)
            d.polygon(sc([(x, y - 2), (x + s * 9, y + 1), (x, y + 3)]), fill=OLD)
    d.polygon(sc(pl), fill=OLV)
    d.line(sc([(cx, 118), (cx, 158)]), fill=OLL, width=int(1.6 * S))
    for s in (-1, 1): d.line(sc([(cx + s * 10, 120), (cx + s * 8, 156)]), fill=OLD, width=int(1.0 * S))
    # the head shield: a great horseshoe, domed, with a keel down the middle and a ridge each side
    hs = spline([(cx - 34, 120), (cx - 64, 110), (cx - 72, 76), (cx - 56, 40), (cx - 26, 22), (cx, 18), (cx + 26, 22), (cx + 56, 40), (cx + 72, 76), (cx + 64, 110), (cx + 34, 120)], 8)
    d.polygon(sc(hs + [(cx + 30, 116), (cx - 30, 116)]), fill=OLV)
    shade(im, mask_of(blob(cx, 70, 40, 40)), (170, 154, 104, 200), 14)                              # the dome, lit
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 24), (cx, 116)]), fill=OLD, width=int(1.4 * S))
    for s in (-1, 1):
        d.line(sc(spline([(cx + s * 22, 36), (cx + s * 34, 70), (cx + s * 32, 112)], 6)), fill=OLD, width=int(1.4 * S))
        d.line(sc([(cx + s * 3, 34), (cx + s * 3, 40)]), fill=OLL, width=int(1.6 * S))
    mottle(im, hs, rnd, 90, [(70, 60, 36, 160), (160, 146, 100, 160)], 1.0, 2.4, 0.6)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):                                                                                 # the compound eyes on the ridges, and the two small ones in front
        od.ellipse(sc([(cx + s * 33 - 3.5, 56), (cx + s * 33 + 3.5, 66)]), fill=(30, 26, 20, 255), outline=(170, 160, 120, 255))
        od.ellipse(sc([(cx + s * 3 - 1.2, 27), (cx + s * 3 + 1.2, 29.4)]), fill=(30, 26, 20, 255))
    return out


k = seabutterfly(); save_all('Fish_Pit_SeaButterfly', rot90(rot90(rot90(k))), k)
k = queuelobster(); save_all('Fish_Pit_QueueLobster', rot90(rot90(rot90(k))), k)
k = salpchain(); save_all('Fish_Pit_SalpChain', rot90(rot90(rot90(k))), k)
k = horseshoecrab(); save_all('Fish_Pit_HorseshoeCrab', rot90(rot90(rot90(k))), k)
print('ok')
