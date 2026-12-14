# The stratum's new life, XV (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_ClockworkTurtle  a tin wind-up turtle from above: a lithographed shell printed in red and gold and green,
#                             tin flippers on pins, a little tin head, and the brass key standing up out of its back
#   Fish_Pit_PortraitPuffer   a pufferfish puffed up round as a ball for its portrait, spines out, little fins whirring,
#                             big solemn eyes; side on
#   Fish_Pit_Bonnethead       a bonnethead shark, the smallest hammerhead, its head a rounded shovel like a gavel's
#                             head; side on
#   Fish_Pit_WishKoi          a golden koi from above, red-gold and white, its long fins and tail trailing like silk
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife15.py "<mod>/Textures/OpenSeas"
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




# ---------------------------------------------------------------- the clockwork turtle, from above
TIN, TIND, BRASS, BRASSD = (176, 182, 190, 255), (96, 100, 108, 255), (214, 174, 70, 255), (140, 104, 30, 255)


def clockturtle():
    rnd = random.Random(4421)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for (dx, dy, a) in ((-46, -30, -0.6), (46, -30, 0.6), (-40, 40, 0.6), (40, 40, -0.6)):     # the tin flippers on their pins
        fl = blob(cx + dx, cy + dy, 16, 9)
        ca, sa = math.cos(a), math.sin(a)
        fl = [(cx + dx + (x - cx - dx) * ca - (y - cy - dy) * sa, cy + dy + (x - cx - dx) * sa + (y - cy - dy) * ca) for x, y in fl]
        d.polygon(sc(fl), fill=(110, 150, 90, 255), outline=TIND)
        d.ellipse(sc([(cx + dx * 0.7 - 2, cy + dy * 0.7 - 2), (cx + dx * 0.7 + 2, cy + dy * 0.7 + 2)]), fill=TIND)
    d.polygon(sc([(cx - 4, cy + 54), (cx, cy + 68), (cx + 4, cy + 54)]), fill=(110, 150, 90, 255))       # the tail
    d.polygon(sc(blob(cx, cy - 66, 14, 16)), fill=(110, 150, 90, 255))                                 # the head
    shell = blob(cx, cy, 52, 60)
    d.polygon(sc(shell), fill=(200, 50, 40, 255))
    d.polygon(sc(blob(cx, cy, 46, 54)), outline=BRASS, width=int(2 * S))
    # the printed scutes: a hexagon in the middle and a ring round it, gold-lined on green
    hexes = [(cx, cy)] + [(cx + math.cos(k * math.pi / 3 + math.pi / 6) * 30, cy + math.sin(k * math.pi / 3 + math.pi / 6) * 34) for k in range(6)]
    for i, (hx, hy) in enumerate(hexes):
        pts = [(hx + math.cos(k * math.pi / 3) * 13, hy + math.sin(k * math.pi / 3) * 13) for k in range(6)]
        d.polygon(sc(pts), fill=(60, 130, 80, 255) if i == 0 else (230, 190, 80, 255), outline=BRASSD)
        d.ellipse(sc([(hx - 4, hy - 4), (hx + 4, hy + 4)]), fill=(200, 50, 40, 255) if i else (230, 190, 80, 255))
    shade(im, mask_of(blob(cx - 14, cy - 18, 26, 26)), (255, 255, 255, 110), 6)
    d = ImageDraw.Draw(im)
    # the key standing out of the back
    d.rectangle(sc([(cx - 2, cy - 6), (cx + 2, cy + 6)]), fill=BRASSD)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 10 - 8, cy - 7), (cx + s * 10 + 8, cy + 7)]), fill=BRASS, outline=BRASSD, width=int(1.2 * S))
    for s in (-1, 1): d.ellipse(sc([(cx + s * 10 - 3, cy - 3), (cx + s * 10 + 3, cy + 3)]), fill=(200, 50, 40, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(cx + s * 6 - 2, cy - 74), (cx + s * 6 + 2, cy - 70)]), fill=(10, 10, 10, 255))
    return out


# ---------------------------------------------------------------- the portrait puffer, side on
def puffer():
    rnd = random.Random(4422)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 66
    for k in range(70):                                                           # the spines, out all round
        a = rnd.uniform(0, 2 * math.pi)
        x0, y0 = cx + math.cos(a) * R * 0.9, cy + math.sin(a) * R * 0.9
        x1, y1 = cx + math.cos(a) * (R + 9), cy + math.sin(a) * (R + 9)
        d.polygon(sc([(x0 - math.sin(a) * 2, y0 + math.cos(a) * 2), (x1, y1), (x0 + math.sin(a) * 2, y0 - math.cos(a) * 2)]), fill=(200, 180, 130, 255))
    d.polygon(sc([(cx - R + 4, cy - 6), (cx - R - 22, cy - 22), (cx - R - 16, cy), (cx - R - 22, cy + 20), (cx - R + 4, cy + 6)]), fill=(210, 190, 140, 255))   # the tail
    body = blob(cx, cy, R, R)
    d.polygon(sc(body), fill=(214, 196, 150, 255))
    belly = blob(cx + 6, cy + 24, R * 0.85, R * 0.6)
    m = mask_of(belly); g = Image.new('RGBA', im.size, (248, 244, 230, 255)); g.putalpha(ImageChops.multiply(m, mask_of(body))); im.alpha_composite(g)
    mottle(im, blob(cx - 4, cy - 26, R * 0.9, R * 0.5), rnd, 40, [(110, 90, 60, 200), (90, 70, 46, 200)], 2.5, 5, 0.6)
    shade(im, mask_of(blob(cx - 20, cy - 30, 26, 20)), (255, 255, 255, 120), 8)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx + 30, cy + 12, 10, 6)), fill=(230, 210, 160, 255), outline=(150, 130, 90, 255))     # the little whirring fin
    for k in range(3): d.line(sc([(cx + 22 + k * 6, cy + 8), (cx + 24 + k * 6, cy + 16)]), fill=(150, 130, 90, 255), width=max(1, int(0.6 * S)))
    d.ellipse(sc([(cx + R - 12, cy + 4), (cx + R - 2, cy + 12)]), fill=(150, 90, 80, 255))                     # the pursed mouth
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, cx + 36, cy - 16, 10, iris=(30, 60, 70, 255))
    od.ellipse(sc([(cx + 32, cy - 20), (cx + 40, cy - 12)]), fill=(8, 8, 8, 255))
    od.ellipse(sc([(cx + 31, cy - 22), (cx + 35, cy - 18)]), fill=(255, 255, 255, 255))
    return out


# ---------------------------------------------------------------- the bonnethead, side on
BN, BND, BNL = (140, 150, 156, 255), (86, 94, 100, 255), (230, 232, 228, 255)


def bonnethead():
    rnd = random.Random(4423)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(44, 104), (8, 62), (18, 104), (20, 128), (44, 116)]), fill=BN)                 # the tail, the upper lobe long
    d.polygon(sc([(110, 84), (124, 44), (140, 84)]), fill=BN)                                       # the dorsal
    d.polygon(sc([(64, 96), (70, 82), (78, 96)]), fill=BN)
    body = spline([(40, 108), (70, 94), (120, 82), (170, 84), (196, 92), (212, 100), (204, 110), (176, 118), (120, 126), (70, 120), (40, 112)], 10)
    d.polygon(sc(body), fill=BN)
    belly = spline([(50, 116), (100, 124), (160, 120), (200, 108), (210, 104), (190, 114), (130, 128), (70, 124)], 6)
    m = mask_of(belly + [(50, 130)]); g = Image.new('RGBA', im.size, BNL); g.putalpha(ImageChops.multiply(m, mask_of(body))); im.alpha_composite(g)
    shade(im, mask_of(blob(120, 86, 70, 6)), BND[:3] + (170,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(140, 116), (120, 146), (160, 120)]), fill=BN)                                    # the pectoral
    # the head: flattened into a rounded shovel, seen edge-on side, a broad flat brow with the eye at its end
    d.polygon(sc(spline([(176, 88), (196, 82), (216, 86), (222, 96), (214, 104), (190, 104), (176, 100)], 6)), fill=BN)
    d.line(sc(spline([(178, 96), (200, 100), (218, 98)], 4)), fill=BND, width=int(1.2 * S))
    for k in range(5): d.line(sc([(166 - k * 5, 96), (164 - k * 5, 110)]), fill=BND, width=max(1, int(0.9 * S)))   # the gills
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 216, 92, 3, iris=(200, 170, 60, 255))
    od.line(sc([(196, 106), (210, 104)]), fill=OL, width=int(1.2 * S))
    return out


# ---------------------------------------------------------------- the wish koi, from above
KG, KR, KW = (246, 176, 40, 255), (220, 70, 30, 255), (252, 248, 240, 255)


def koi():
    rnd = random.Random(4424)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 22), (cx + 2, 60), (cx - 2, 110), (cx - 10, 150), (cx - 20, 176)], 10)
    top, bot = tubei(spine, [24, 40, 34, 18, 10])
    # the long silk fins: pectorals and the great tail, trailing
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 16, 66), (cx + s * 44, 70), (cx + s * 56, 100), (cx + s * 30, 92), (cx + s * 16, 78)], 6)), fill=(255, 214, 140, 200))
        d.polygon(sc(spline([(cx + s * 10, 130), (cx + s * 26, 140), (cx + s * 22, 156), (cx + s * 8, 140)], 5)), fill=(255, 214, 140, 200))
    d.polygon(sc(spline([(cx - 20, 170), (cx - 56, 196), (cx - 40, 218), (cx - 20, 204), (cx - 6, 216), (cx + 14, 196), (cx - 14, 170)], 8)), fill=(255, 200, 110, 210))
    for k in range(8): d.line(sc([(cx - 16, 176), (cx - 50 + k * 8, 206 + (k % 2) * 6)]), fill=(230, 150, 60, 160), width=max(1, int(0.6 * S)))
    d.polygon(sc(poly(top, bot)), fill=KG)
    for (x, y, rx, ry) in ((cx - 6, 60, 14, 18), (cx + 6, 104, 12, 16), (cx - 8, 140, 8, 12)):     # the red-gold and white patches
        m = mask_of(blob(x, y, rx, ry, wob=lambda a: 1 + 0.15 * math.sin(a * 3 + x))); g = Image.new('RGBA', im.size, KR); g.putalpha(ImageChops.multiply(m, mask_of(poly(top, bot)))); im.alpha_composite(g)
    m = mask_of(blob(cx + 8, 76, 9, 12)); g = Image.new('RGBA', im.size, KW); g.putalpha(ImageChops.multiply(m, mask_of(poly(top, bot)))); im.alpha_composite(g)
    shade(im, mask_of(blob(cx - 4, 90, 6, 60)), (255, 250, 200, 160), 4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.line(sc([(cx + s * 4, 26), (cx + s * 12, 14)]), fill=(200, 120, 60, 255), width=int(1.2 * S))       # the barbels
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 34, 2.6, iris=(40, 30, 20, 255))
    return out


k = clockturtle(); save_all('Fish_Pit_ClockworkTurtle', rot90(rot90(rot90(k))), k)
e = puffer(); save_all('Fish_Pit_PortraitPuffer', e, rot90(e))
e = bonnethead(); save_all('Fish_Pit_Bonnethead', e, rot90(e))
k = koi(); save_all('Fish_Pit_WishKoi', rot90(rot90(rot90(k))), k)
print('ok')
