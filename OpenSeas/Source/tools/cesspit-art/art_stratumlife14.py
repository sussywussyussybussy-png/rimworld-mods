# The stratum's new life, XIV (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_LensSnail         a snail from above whose shell is a clear lens of living glass, domed and bright, the
#                              coil of its body seen through it magnified, ringed brown and gold like an iris
#   Fish_Pit_Weathercock       a gilt fish shaped like the cockerel on a weathervane: a red comb of a crest fin, a
#                              wattle, a great sweeping tail of long fin rays like a cock's tail feathers; side on
#   Fish_Pit_ModellerOctopus   a small octopus from above, the cream of fresh wax, holding in its arms a half-finished
#                              wax face and a modeller's loop tool
#   Fish_Pit_PincushionUrchin  an urchin from above like a red velvet pincushion, plump and segmented, bristling with
#                              dressmaker's pins with coloured glass heads
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife14.py "<mod>/Textures/OpenSeas"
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




# ---------------------------------------------------------------- the lens snail, from above
def lenssnail():
    rnd = random.Random(4401)
    im = new(); d = ImageDraw.Draw(im)
    foot = spline([(112, 20), (126, 34), (132, 70), (136, 120), (134, 170), (124, 200), (112, 208), (100, 200), (90, 170), (88, 120), (92, 70), (98, 34), (112, 20)], 8)
    d.polygon(sc(foot), fill=(196, 188, 176, 255))
    shade(im, mask_of(blob(112, 110, 10, 90)), (230, 224, 214, 200), 5)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                            # the eye stalks
        feeler(d, [(112 + s * 6, 34), (112 + s * 14, 18), (112 + s * 20, 6)], (180, 172, 160, 255), 2.4)
    # the body's coil seen through the shell: an iris, ringed brown and gold
    cx, cy, R = 112, 120, 58
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=(120, 80, 40, 255))
    for k in range(5):
        r = R * (0.9 - k * 0.15)
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=(214, 170, 70, 255) if k % 2 == 0 else (90, 56, 26, 255), width=int(2.2 * S))
    for k in range(40):                                                          # the iris fibres
        a = 2 * math.pi * k / 40
        d.line(sc([(cx + math.cos(a) * R * 0.3, cy + math.sin(a) * R * 0.3), (cx + math.cos(a) * R * 0.92, cy + math.sin(a) * R * 0.92)]), fill=(170, 120, 50, 150), width=max(1, int(0.8 * S)))
    d.line(sc(spline([(cx, cy), (cx + 14, cy - 6), (cx + 18, cy + 14), (cx - 4, cy + 24), (cx - 26, cy + 4), (cx - 14, cy - 28), (cx + 20, cy - 34)], 8)), fill=(60, 36, 16, 255), width=int(1.6 * S))
    d.ellipse(sc([(cx - 12, cy - 12), (cx + 12, cy + 12)]), fill=(16, 12, 10, 255))   # the dark at the middle
    # the lens over it: clear glass, a rim, a bright window highlight, a soft blue cast
    lens = new(); ld = ImageDraw.Draw(lens)
    ld.ellipse(sc([(cx - R - 4, cy - R - 4), (cx + R + 4, cy + R + 4)]), fill=(200, 230, 255, 60))
    im.alpha_composite(lens)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - R - 4, cy - R - 4), (cx + R + 4, cy + R + 4)]), outline=(230, 244, 255, 255), width=int(2 * S))
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.polygon(sc(spline([(cx - 40, cy - 30), (cx - 26, cy - 48), (cx - 4, cy - 54), (cx - 10, cy - 44), (cx - 30, cy - 30), (cx - 40, cy - 30)], 6)), fill=(255, 255, 255, 220))
    hd.ellipse(sc([(cx + 26, cy + 30), (cx + 34, cy + 38)]), fill=(255, 255, 255, 180))
    im.alpha_composite(hl.filter(ImageFilter.GaussianBlur(0.8 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(112 + s * 20 - 3, 3), (112 + s * 20 + 3, 9)]), fill=(20, 20, 20, 255))
    return out


# ---------------------------------------------------------------- the weathercock, side on
GILT, GILTD, GILTL = (220, 176, 60, 255), (140, 100, 26, 255), (255, 232, 140, 255)


def weathercock():
    rnd = random.Random(4402)
    im = new(); d = ImageDraw.Draw(im)
    # the great sweeping tail: broad sickle feathers fanning up and over from the tail
    for k in range(5):
        a = math.radians(105 + k * 22)
        bx, by = 76, 112
        tip = (bx + math.cos(a) * 70, by - math.sin(a) * 66)
        mid = (bx + math.cos(a - 0.5) * 46, by - math.sin(a - 0.5) * 52 - 8)
        pts = spline([(bx, by), mid, tip], 10)
        top, bot = tubei(pts, [18, 16, 11, 3])
        col = GILT if k % 2 == 0 else (196, 140, 36, 255)
        d.polygon(sc(poly(top, bot)), fill=col, outline=GILTD)
        d.line(sc(pts[:-2]), fill=GILTD, width=max(1, int(0.9 * S)))
    body = spline([(200, 106), (186, 86), (158, 74), (118, 78), (84, 96), (66, 114), (84, 130), (120, 142), (160, 140), (188, 126), (200, 106)], 10)
    d.polygon(sc(body), fill=GILT)
    shade(im, mask_of(blob(130, 84, 60, 10)), GILTL[:3] + (220,), 5)
    shade(im, mask_of(blob(130, 140, 60, 8)), GILTD[:3] + (170,), 5)
    d = ImageDraw.Draw(im)
    for k in range(6):                                                           # the hackle scales, like neck feathers
        for j in range(3):
            x, y = 160 - k * 9, 92 + j * 12 + (k % 2) * 6
            d.arc(sc([(x - 5, y - 4), (x + 5, y + 6)]), 20, 160, fill=GILTD, width=max(1, int(0.9 * S)))
    # the comb, a red crest fin, and the wattle
    d.polygon(sc([(150, 76), (154, 58), (162, 66), (168, 50), (174, 64), (182, 54), (184, 70), (190, 82), (168, 80)]), fill=(214, 50, 40, 255))
    d.polygon(sc(spline([(186, 118), (196, 128), (190, 142), (180, 134), (182, 120)], 5)), fill=(214, 50, 40, 255))
    d.polygon(sc([(198, 102), (214, 106), (198, 112)]), fill=(230, 190, 80, 255))        # the beak of a mouth
    d.polygon(sc(spline([(120, 140), (110, 160), (96, 158), (98, 138)], 5)), fill=(200, 150, 40, 255))   # the ventral fin, the foot
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 182, 96, 4.4, iris=(200, 60, 30, 255))
    od.ellipse(sc([(180.6, 94.6), (183.4, 97.4)]), fill=(10, 10, 10, 255))
    return out


# ---------------------------------------------------------------- the modeller octopus, from above
WAX, WAXD, WAXL = (236, 222, 190, 255), (170, 150, 112, 255), (252, 246, 228, 255)


def modeller():
    rnd = random.Random(4403)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 128
    arms = []
    for k in range(8):
        a = math.pi / 2 + (k - 3.5) * 0.62 + rnd.uniform(-0.1, 0.1)
        L = rnd.uniform(60, 80)
        p0 = (cx + math.cos(a) * 18, cy + math.sin(a) * 18)
        p1 = (cx + math.cos(a) * L * 0.55 + rnd.uniform(-8, 8), cy + math.sin(a) * L * 0.55 + rnd.uniform(-8, 8))
        p2 = (cx + math.cos(a + rnd.uniform(-0.6, 0.6)) * L, cy + math.sin(a + rnd.uniform(-0.6, 0.6)) * L)
        arms.append((a, spline([p0, p1, p2], 8)))
    # two arms reach forward round the wax face
    arms[0] = (0, spline([(cx - 14, cy - 12), (cx - 34, cy - 40), (cx - 24, cy - 76), (cx - 10, cy - 84)], 8))
    arms[7] = (0, spline([(cx + 14, cy - 12), (cx + 36, cy - 36), (cx + 40, cy - 62), (cx + 30, cy - 70)], 8))
    for a, sp in arms:
        top, bot = tubei(sp, [14, 9, 4])
        d.polygon(sc(poly(top, bot)), fill=WAX)
        for i in range(2, len(sp) - 2, 3): d.ellipse(sc([(sp[i][0] - 1.2, sp[i][1] - 1.2), (sp[i][0] + 1.2, sp[i][1] + 1.2)]), fill=WAXD)
    mantle = blob(cx, cy + 24, 24, 34)
    d.polygon(sc(mantle), fill=WAX)
    shade(im, mask_of(blob(cx - 6, cy + 14, 10, 22)), WAXL[:3] + (220,), 4)
    mottle(im, mantle, rnd, 18, [(210, 190, 150, 120), (250, 240, 220, 120)], 2, 5)
    d = ImageDraw.Draw(im)
    # the half-finished wax face, held up in front: an oval with a nose, closed eyes, and one cheek not done yet
    fx, fy = cx, cy - 62
    d.ellipse(sc([(fx - 20, fy - 26), (fx + 20, fy + 24)]), fill=(240, 196, 176, 255))
    d.polygon(sc([(fx + 4, fy - 26), (fx + 20, fy - 6), (fx + 20, fy + 14), (fx + 8, fy + 24), (fx + 12, fy)]), fill=(214, 196, 166, 255))   # the cheek still rough
    d.line(sc([(fx - 12, fy - 6), (fx - 4, fy - 6)]), fill=(150, 100, 90, 255), width=int(1.2 * S))
    d.line(sc([(fx + 4, fy - 6), (fx + 10, fy - 6)]), fill=(150, 100, 90, 255), width=int(1.2 * S))
    d.polygon(sc([(fx, fy - 4), (fx - 3, fy + 6), (fx + 2, fy + 6)]), fill=(214, 166, 150, 255))
    d.line(sc([(fx - 6, fy + 13), (fx + 5, fy + 13)]), fill=(180, 100, 100, 255), width=int(1.2 * S))
    # the loop tool in the right arm
    d.line(sc([(fx + 30, fy - 8), (fx + 52, fy + 30)]), fill=(150, 110, 60, 255), width=int(3 * S))
    d.ellipse(sc([(fx + 25, fy - 16), (fx + 35, fy - 4)]), outline=(170, 174, 180, 255), width=int(1.4 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 14, cy + 2, 3.6, iris=(60, 40, 30, 255))
    return out


# ---------------------------------------------------------------- the pincushion urchin, from above
VEL, VELD, VELL = (196, 40, 50, 255), (120, 20, 30, 255), (236, 90, 96, 255)


def pincushion():
    rnd = random.Random(4404)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 62
    body = blob(cx, cy, R, R, wob=lambda a: 1 + 0.06 * math.cos(a * 8))
    d.polygon(sc(body), fill=VEL)
    for k in range(8):                                                           # the segments, tufted in to the middle
        a = 2 * math.pi * k / 8
        d.line(sc(spline([(cx, cy), (cx + math.cos(a + 0.12) * R * 0.5, cy + math.sin(a + 0.12) * R * 0.5), (cx + math.cos(a) * R, cy + math.sin(a) * R)], 6)), fill=VELD, width=int(1.6 * S))
    shade(im, mask_of(blob(cx - 18, cy - 18, 30, 26)), VELL[:3] + (200,), 10)
    shade(im, mask_of(blob(cx + 24, cy + 26, 34, 30)), VELD[:3] + (170,), 10)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 7, cy - 7), (cx + 7, cy + 7)]), fill=(220, 180, 60, 255), outline=VELD)    # the button at the middle
    heads = [(230, 60, 60), (60, 120, 220), (250, 210, 60), (250, 250, 250), (60, 180, 110), (30, 30, 34), (220, 120, 200)]
    pins = []
    for k in range(34):
        a = rnd.uniform(0, 2 * math.pi); r = R * math.sqrt(rnd.uniform(0.05, 0.95))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        b = a + rnd.gauss(0, 0.4)
        L = rnd.uniform(14, 22)
        pins.append((y, x, b, L, rnd.choice(heads)))
    pins.sort()
    for y, x, b, L, h in pins:                                                   # the pins, stuck in at a slant, out of the velvet
        x1, y1 = x + math.cos(b) * L, y + math.sin(b) * L
        d.line(sc([(x, y), (x1, y1)]), fill=(70, 72, 78, 255), width=int(1.6 * S))
        d.line(sc([(x, y), (x1, y1)]), fill=(214, 218, 226, 255), width=int(0.8 * S))
        d.ellipse(sc([(x1 - 3.4, y1 - 3.4), (x1 + 3.4, y1 + 3.4)]), fill=h + (255,), outline=(20, 20, 20, 255))
        d.ellipse(sc([(x1 - 2, y1 - 2.2), (x1 - 0.4, y1 - 0.6)]), fill=(255, 255, 255, 220))
    return outlined(im)


k = lenssnail(); save_all('Fish_Pit_LensSnail', rot90(rot90(rot90(k))), k)
e = weathercock(); save_all('Fish_Pit_Weathercock', e, rot90(e))
k = modeller(); save_all('Fish_Pit_ModellerOctopus', rot90(rot90(rot90(k))), k)
k = pincushion(); save_all('Fish_Pit_PincushionUrchin', rot90(rot90(rot90(k))), k)
print('ok')
