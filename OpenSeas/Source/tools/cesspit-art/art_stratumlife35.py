# The stratum's new life, XXXV (14 Dec): three new creatures by day and one by night.
#   Fish_Pit_BargeHorse     a barge horse of the drowned canal lock: a stocky brown seahorse with a pale blaze down its
#                           face, brass discs hung on its neck like horse brasses, a frayed tow line trailing; side on,
#                           and from above
#   Fish_Pit_Tumbler        a tumbler of the drowned pigeon loft: a little slate-blue fish, its throat shot green and
#                           violet like a pigeon's neck, an orange eye, a racing ring on its fin; side on, and from above
#   Fish_Pit_Pupilfish      a pupilfish of the open eye: a round black fish ringed brown and gold like an iris, the
#                           middle of it black as a pupil; side on, and from above
#   Fish_Pit_FortuneJelly   a fortune-teller of the drowned fairground: a hooded violet jelly fringed with gold like a
#                           booth's curtain, a glass ball glowing inside, a long dark veil; side on, and from above
import sys, os, math, random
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



# ---- the barge horse
HB, HD, HL, BR = (128, 84, 50, 255), (92, 58, 34, 255), (232, 214, 178, 255), (222, 182, 72, 255)
ROPE = (196, 170, 120, 255)


def brass(d, x, y, r):
    d.ellipse(sc([(x - r - 0.9, y - r - 0.9), (x + r + 0.9, y + r + 0.9)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BR)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x + r * 0.5, y + r * 0.5)]), outline=(150, 110, 40, 255), width=int(0.8 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.3)]), fill=(255, 240, 190, 255))


def horse_side():
    im = new(); d = ImageDraw.Draw(im)
    # the dorsal fin, on the back
    d.polygon(sc(spline([(78, 112), (58, 104), (56, 128), (78, 134)], 8)), fill=(170, 120, 80, 255))
    spine = spline([(150, 52), (128, 66), (104, 92), (98, 124), (108, 152), (124, 170), (126, 188), (112, 198), (100, 190), (106, 180)], 10)
    n = len(spine)
    ws = []
    for i in range(n):
        f = i / (n - 1)
        ws.append(30 if f < 0.08 else (26 + 20 * math.sin(min(1, (f - 0.08) / 0.45) * math.pi) if f < 0.55 else max(5, 26 - (f - 0.55) * 50)))
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=HB)
    # the head and snout
    head = spline([(132, 40), (152, 30), (172, 40), (204, 52), (206, 62), (172, 62), (150, 72), (132, 60), (132, 40)], 8)
    d.polygon(sc(head), fill=HB)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(9): gd.line(sc([(70, 96 + k * 9), (150, 90 + k * 9)]), fill=HD, width=int(1.6 * S))        # the ridges
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(150, 36), (168, 42), (200, 54), (172, 56), (152, 50)], 6)), fill=HL)                    # the blaze
    d.polygon(sc(spline([(142, 30), (148, 16), (156, 30)], 4)), fill=HD)                                              # the coronet
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k, (x, y) in enumerate([(126, 76), (118, 90), (114, 104), (114, 118)]): brass(od, x + 10, y, 5.2)            # the brasses on the neck
    od.line(sc([(124, 70), (140, 82), (130, 122)]), fill=(70, 44, 24, 255), width=int(2.4 * S))                         # the strap
    rope = spline([(132, 128), (110, 140), (80, 150), (52, 148), (28, 160), (14, 176)], 10)
    od.line(sc(rope), fill=OL, width=int(4.2 * S))
    od.line(sc(rope), fill=ROPE, width=int(2.6 * S))
    for x, y in [(14, 176), (12, 182), (18, 184)]: od.line(sc([(14, 176), (x - 4, y + 4)]), fill=ROPE, width=int(1.2 * S))  # the frayed end
    eye(od, 158, 44, 4.4, iris=(30, 20, 14, 255))
    return out


def horse_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 36 + k * 8) for k in range(20)]
    ws = [10, 14, 22, 30, 34, 36, 36, 34, 32, 28, 24, 20, 16, 13, 10, 8, 7, 6, 5, 4]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(cx - 4, 14), (cx + 4, 14), (cx + 6, 40), (cx - 6, 40)], 4)), fill=HB)                   # the snout
    d.polygon(sc(body), fill=HB)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(10): gd.line(sc([(cx - 30, 80 + k * 9), (cx + 30, 80 + k * 9)]), fill=HD, width=int(1.6 * S))
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 3, 16), (cx + 3, 16), (cx + 4, 52), (cx - 4, 52)]), fill=HL)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in (cx - 13, cx, cx + 13): brass(od, x, 70, 5.0)
    od.arc(sc([(cx - 24, 186), (cx + 6, 214)]), 270, 180, fill=OL, width=int(4 * S))                                  # the tail curled under
    od.arc(sc([(cx - 24, 186), (cx + 6, 214)]), 270, 180, fill=HB, width=int(2.4 * S))
    rope = spline([(cx + 16, 110), (cx + 40, 130), (cx + 50, 170), (cx + 70, 206)], 8)
    od.line(sc(rope), fill=OL, width=int(4 * S)); od.line(sc(rope), fill=ROPE, width=int(2.4 * S))
    for s in (-1, 1): eye(od, cx + s * 9, 50, 3.4, iris=(30, 20, 14, 255))
    return out


# ---- the tumbler
TB, TD, TL = (112, 128, 162, 255), (74, 86, 116, 255), (176, 186, 206, 255)
GR, VI, RNG = (90, 200, 120, 255), (160, 90, 200, 255), (236, 140, 50, 255)


def tumbler_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(60, 112), (22, 80), (34, 112), (22, 146), (60, 120)], 8)), fill=TD)                         # the forked tail
    d.polygon(sc(spline([(96, 74), (120, 58), (150, 64), (140, 80)], 8)), fill=TD)                                     # the dorsal
    d.polygon(sc(spline([(104, 144), (124, 162), (144, 150)], 8)), fill=TD)
    body = spline([(58, 116), (84, 84), (130, 70), (176, 80), (202, 104), (204, 122), (180, 144), (130, 154), (86, 146), (58, 118)], 14)
    d.polygon(sc(body), fill=TB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(84, 140), (130, 158), (180, 146), (200, 124), (130, 128)], 8)), fill=TL)                    # the pale belly
    gd.polygon(sc(spline([(150, 96), (176, 92), (196, 112), (186, 140), (154, 140), (146, 118)], 8)), fill=GR)        # the throat, green
    gd.polygon(sc(spline([(150, 118), (176, 112), (190, 130), (170, 144), (148, 138)], 8)), fill=VI)                  # and violet
    for x in (96, 112): gd.line(sc([(x, 76), (x - 8, 150)]), fill=TD, width=int(3.2 * S))                             # the two wing bars
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    fin = spline([(132, 112), (110, 100), (100, 120), (130, 124)], 8)
    od.polygon(sc(fin), fill=OL); od.polygon(sc([(x + 0.8, y) for x, y in fin]), fill=TD)
    od.rectangle(sc([(112, 104), (118, 122)]), fill=OL); od.rectangle(sc([(113, 105), (117, 121)]), fill=RNG)            # the racing ring
    eye(od, 186, 98, 4.6, iris=(232, 120, 40, 255))
    od.line(sc([(202, 110), (210, 112)]), fill=OL, width=int(1.4 * S))
    return out


def tumbler_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 160), (cx - 30, 206), (cx, 192), (cx + 30, 206), (cx, 160)], 6)), fill=TD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 16, 90), (cx + s * 46, 112), (cx + s * 18, 116)], 6)), fill=TD)
    body = spline([(cx, 22), (cx + 20, 40), (cx + 26, 90), (cx + 18, 140), (cx + 8, 170), (cx - 8, 170), (cx - 18, 140), (cx - 26, 90), (cx - 20, 40), (cx, 22)], 12)
    d.polygon(sc(body), fill=TB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 30, 50), (cx + 30, 64)]), fill=GR); gd.rectangle(sc([(cx - 30, 64), (cx + 30, 74)]), fill=VI)
    for y in (100, 116): gd.rectangle(sc([(cx - 30, y), (cx + 30, y + 5)]), fill=TD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.4 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.rectangle(sc([(cx + 30, 104), (cx + 36, 112)]), fill=OL); od.rectangle(sc([(cx + 31, 105), (cx + 35, 111)]), fill=RNG)
    for s in (-1, 1): eye(od, cx + s * 14, 38, 3.8, iris=(232, 120, 40, 255))
    return out


# ---- the pupilfish
PK, PBR, PG = (20, 18, 22, 255), (110, 70, 34, 255), (226, 176, 60, 255)


def iris_layer(cx, cy, r, rnd):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=PBR)
    for k in range(60):                                                                                                # the gold streaks, radial
        a = k / 60 * 2 * math.pi + rnd.uniform(-0.03, 0.03)
        r0, r1 = r * 0.42, r * rnd.uniform(0.7, 0.95)
        gd.line(sc([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + r1 * math.cos(a), cy + r1 * math.sin(a))]), fill=PG, width=int(1.4 * S))
    gd.ellipse(sc([(cx - r * 0.45, cy - r * 0.45), (cx + r * 0.45, cy + r * 0.45)]), fill=(180, 120, 40, 255))
    gd.ellipse(sc([(cx - r * 0.36, cy - r * 0.36), (cx + r * 0.36, cy + r * 0.36)]), fill=PK)                          # the pupil
    gd.ellipse(sc([(cx - r * 0.2, cy - r * 0.28), (cx - r * 0.02, cy - r * 0.1)]), fill=(255, 255, 255, 220))           # a catchlight
    return g


def pupil_side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(3501)
    d.polygon(sc(spline([(50, 112), (24, 92), (32, 112), (24, 132), (50, 116)], 8)), fill=PK)
    d.polygon(sc(spline([(96, 50), (124, 34), (150, 46)], 8)), fill=PK); d.polygon(sc(spline([(96, 176), (124, 190), (150, 176)], 8)), fill=PK)
    body = blob(118, 112, 70, 66)
    d.polygon(sc(body), fill=PK)
    im.alpha_composite(clip_to(iris_layer(112, 112, 50, rnd), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 176, 92, 4.0, iris=(30, 20, 14, 255))
    od.arc(sc([(170, 112), (190, 126)]), 0, 120, fill=(70, 60, 60, 255), width=int(1.4 * S))
    return out


def pupil_top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(3502)
    cx = 112
    d.polygon(sc(spline([(cx, 150), (cx - 22, 196), (cx, 184), (cx + 22, 196), (cx, 150)], 6)), fill=PK)
    body = spline([(cx, 40), (cx + 14, 56), (cx + 18, 100), (cx + 12, 144), (cx, 160), (cx - 12, 144), (cx - 18, 100), (cx - 14, 56), (cx, 40)], 12)
    d.polygon(sc(body), fill=PK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 30, 74), (cx + 30, 130)]), fill=PBR)
    for y in range(76, 130, 3): gd.line(sc([(cx - 30, y), (cx + 30, y + rnd.uniform(-1, 1))]), fill=PG if rnd.random() < 0.5 else PBR, width=int(1.2 * S))
    gd.rectangle(sc([(cx - 30, 94), (cx + 30, 110)]), fill=PK)
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 10, 54, 3.4, iris=(30, 20, 14, 255))
    return out


# ---- the fortune-teller
FV, FVD, FG, BALL = (128, 64, 176, 255), (70, 30, 100, 255), (232, 190, 70, 255), (210, 240, 255, 255)


def fortune_side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(3503)
    # the veil, long and dark, translucent
    veil = spline([(70, 112), (66, 150), (80, 186), (100, 210), (124, 206), (148, 212), (164, 186), (162, 150), (156, 112)], 10)
    v = new(); ImageDraw.Draw(v).polygon(sc(veil), fill=(60, 26, 90, 170))
    for k in range(5):
        x = 82 + k * 17
        ImageDraw.Draw(v).line(sc(spline([(x, 116), (x - 4 + rnd.uniform(-4, 4), 160), (x + rnd.uniform(-6, 6), 204)], 8)), fill=(40, 16, 66, 200), width=int(1.6 * S))
    im.alpha_composite(v)
    d = ImageDraw.Draw(im)
    bell = spline([(56, 116), (58, 78), (80, 44), (112, 30), (146, 44), (168, 78), (170, 116), (112, 108), (56, 116)], 12)
    d.polygon(sc(bell), fill=FV)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(66, 30), (150, 90)]), fill=(170, 110, 220, 255))                                                   # the hood's sheen
    gd.ellipse(sc([(84, 36), (120, 60)]), fill=(206, 160, 240, 255))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), bell))
    # the glass ball, glowing inside the bell
    ball = blob(113, 84, 18, 18)
    gl = new(); ImageDraw.Draw(gl).polygon(sc(ball), fill=BALL)
    im.alpha_composite(glow_of(gl, (190, 230, 255), 7, 1.6))
    d = ImageDraw.Draw(im)
    d.polygon(sc(ball), fill=(170, 220, 250, 230))
    d.ellipse(sc([(102, 72), (114, 82)]), fill=(255, 255, 255, 240))
    d.ellipse(sc([(108, 86), (124, 98)]), fill=(140, 120, 220, 160))                                                    # the clouded part
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(10):                                                                                                # the gold fringe, scalloped
        x = 58 + k * 11.2
        od.ellipse(sc([(x - 0.8, 108), (x + 11.2 + 0.8, 124)]), fill=OL)
    for k in range(10):
        x = 58 + k * 11.2
        od.ellipse(sc([(x, 109), (x + 11.2, 123)]), fill=FG)
        od.line(sc([(x + 5.6, 120), (x + 5.6, 130)]), fill=FG, width=int(1.4 * S))                                      # the tassels
    od.line(sc([(56, 112), (170, 112)]), fill=(180, 140, 40, 255), width=int(1.8 * S))
    return out


def fortune_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    v = new(); vd = ImageDraw.Draw(v)
    for k in range(12):
        a = k / 12 * 2 * math.pi
        vd.line(sc([(cx, cy), (cx + 88 * math.cos(a), cy + 88 * math.sin(a))]), fill=(60, 26, 90, 150), width=int(8 * S))
    im.alpha_composite(v.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    bell = blob(cx, cy, 60, 60)
    d.polygon(sc(bell), fill=FV)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(8):
        a = k / 8 * 2 * math.pi
        gd.line(sc([(cx, cy), (cx + 60 * math.cos(a), cy + 60 * math.sin(a))]), fill=FVD, width=int(2.4 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.5 * S)), bell))
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(cx - 20, cy - 20), (cx + 20, cy + 20)]), fill=BALL)
    im.alpha_composite(glow_of(gl, (190, 230, 255), 8, 1.8))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 16, cy - 16), (cx + 16, cy + 16)]), fill=(170, 220, 250, 230))
    d.ellipse(sc([(cx - 10, cy - 10), (cx, cy - 2)]), fill=(255, 255, 255, 240))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(20):
        a = k / 20 * 2 * math.pi
        x, y = cx + 60 * math.cos(a), cy + 60 * math.sin(a)
        od.ellipse(sc([(x - 6.5, y - 6.5), (x + 6.5, y + 6.5)]), fill=OL)
        od.ellipse(sc([(x - 5.5, y - 5.5), (x + 5.5, y + 5.5)]), fill=FG)
    return out


save_all('Fish_Pit_BargeHorse', horse_side(), horse_top())
save_all('Fish_Pit_Tumbler', tumbler_side(), tumbler_top())
save_all('Fish_Pit_Pupilfish', pupil_side(), pupil_top())
save_all('Fish_Pit_FortuneJelly', fortune_side(), fortune_top())
print('ok')
