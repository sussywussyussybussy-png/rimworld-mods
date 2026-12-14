# Redraw: two creatures whose pictures didn't say what they were.
#   Fish_Pit_NeedleAngler  was a thin black fish with no thread. Now the thread it is named for: a needle-thin black
#                          dragonfish, fanged jaw, a row of blue lights along the belly, and from the chin one long
#                          barbel trailing back under it, glittering all its length, ending in a lit lure
#   Fish_Pit_StormEel      the drowned sky's night hunter (a feathered raptor since a redesign), was a black lump on two
#                          wheels. Now a lean dromaeosaur in its running pose: storm-black feathers barred with jagged
#                          yellow, a long stiff tail, folded feathered arms, the sickle claw raised on each foot, a
#                          toothed snout and a yellow eye, a ruff of feathers at the neck
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_needlestorm.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot): return top + bot[::-1]


def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


# ---------------------------------------------------------------- the needle angler
NA = (26, 26, 32, 255)


def needle_side():
    rnd = random.Random(4181)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(40, 92), (70, 90), (110, 92), (150, 96), (182, 98)], 12)
    ws = [16, 14, 11, 8, 5]
    top, bot = tubei(spine, ws)
    # fins far back, the tail
    d.polygon(sc(spline([(150, 92), (164, 82), (174, 94)], 6)), fill=(40, 40, 50, 255))
    d.polygon(sc(spline([(146, 102), (162, 112), (172, 100)], 6)), fill=(40, 40, 50, 255))
    d.polygon(sc(spline([(180, 97), (198, 86), (200, 98), (198, 110), (180, 100)], 6)), fill=(40, 40, 50, 255))
    d.polygon(sc(body_poly(top, bot)), fill=NA)
    # the head: a big jaw, open a little, fangs
    d.polygon(sc(spline([(26, 86), (34, 80), (48, 82), (50, 94), (38, 100), (28, 96)], 8)), fill=NA)
    d.polygon(sc([(28, 90), (46, 92), (30, 98)]), fill=(70, 14, 22, 255))
    for x in (31, 35, 39, 43):
        d.polygon(sc([(x, 90), (x + 1.2, 90), (x + 0.6, 94.5)]), fill=(230, 226, 210, 255))
    for x in (33, 38):
        d.polygon(sc([(x, 97.5), (x + 1.2, 97.5), (x + 0.6, 93)]), fill=(230, 226, 210, 255))
    eye(d, 36, 85, 3.4, iris=(20, 30, 50, 255))
    d.ellipse(sc([(40, 88), (45, 91)]), fill=(120, 200, 255, 255))         # the light under the eye
    # the belly lights, blue, in a row
    blues = []
    for i in range(4, len(spine) - 8, 4):
        x, y = bot[i]
        x, y = x, y - 1.6
        d.ellipse(sc([(x - 1.0, y - 1.0), (x + 1.0, y + 1.0)]), fill=(110, 190, 255, 255))
        blues.append((x, y, 2.2))
    # a faint sheen down the back
    d.line(sc([(x, y + 1.2) for x, y in top[2:-4]]), fill=(80, 84, 104, 200), width=int(0.8 * S), joint='curve')
    # the thread: from the chin, trailing down and back under the body in a long loose curve, beaded with light
    thread = spline([(32, 99), (40, 120), (70, 136), (110, 140), (150, 132), (176, 138), (194, 150)], 14)
    d.line(sc(thread), fill=(50, 54, 70, 255), width=int(1.0 * S), joint='curve')
    beads = []
    for i in range(3, len(thread) - 3, 3):
        x, y = thread[i]
        r = 0.7 if i % 2 else 0.5
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 240, 255, 255))
        beads.append((x, y, 1.6))
    lx, ly = thread[-1]
    d.ellipse(sc([(lx - 3.2, ly - 3.2), (lx + 3.2, ly + 3.2)]), fill=(170, 230, 255, 255))
    d.ellipse(sc([(lx - 1.6, ly - 2.0), (lx + 0.4, ly - 0.2)]), fill=(255, 255, 255, 255))
    for a in (-0.5, 0.2, 0.9):
        d.line(sc([(lx, ly), (lx + math.cos(a) * 5, ly + math.sin(a) * 5)]), fill=(150, 210, 240, 220), width=max(1, int(0.5 * S)))
    out = outlined(im, 1.4)
    soft_glow(out, blues, (110, 190, 255), 1.5, a=34)
    soft_glow(out, beads, (200, 230, 255), 1.2, a=30)
    soft_glow(out, [(lx, ly, 7)], (150, 220, 255), 4.0, a=38)
    return out


def needle_top():
    rnd = random.Random(4182)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 36), (112, 80), (110, 130), (114, 168)], 12)
    ws = [14, 12, 8, 5]
    top, bot = tubei(spine, ws)
    d.polygon(sc(spline([(114, 166), (102, 186), (112, 180), (122, 186), (114, 166)], 6)), fill=(40, 40, 50, 255))
    d.polygon(sc(body_poly(top, bot)), fill=NA)
    d.polygon(sc(spline([(104, 40), (112, 26), (120, 40), (118, 52), (106, 52)], 8)), fill=NA)
    for s in (-1, 1):
        eye(d, 112 + s * 6, 40, 3.0, iris=(20, 30, 50, 255))
        d.ellipse(sc([(112 + s * 6 - 2, 45), (112 + s * 6 + 2, 48)]), fill=(120, 200, 255, 255))
    thread = spline([(112, 30), (124, 50), (134, 90), (130, 130), (140, 160), (150, 186)], 14)
    d.line(sc(thread), fill=(50, 54, 70, 255), width=int(1.0 * S), joint='curve')
    beads = []
    for i in range(3, len(thread) - 3, 3):
        x, y = thread[i]
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(220, 240, 255, 255))
        beads.append((x, y, 1.6))
    lx, ly = thread[-1]
    d.ellipse(sc([(lx - 3.2, ly - 3.2), (lx + 3.2, ly + 3.2)]), fill=(170, 230, 255, 255))
    out = outlined(im, 1.4)
    soft_glow(out, beads, (200, 230, 255), 1.2, a=30)
    soft_glow(out, [(lx, ly, 7)], (150, 220, 255), 4.0, a=38)
    return out


# ---------------------------------------------------------------- the storm raptor
SB = (34, 34, 42, 255)
SBL = (64, 66, 80, 255)
YEL = (250, 210, 60, 255)


def zig(d, x0, y0, x1, y1, n, w):
    pts = []
    for k in range(n + 1):
        t = k / float(n)
        off = (1 if k % 2 else -1) * 2.2
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        a = math.atan2(y1 - y0, x1 - x0) + math.pi / 2
        pts.append((x + math.cos(a) * off, y + math.sin(a) * off))
    d.line(sc(pts), fill=YEL, width=int(w * S), joint='curve')


def leg(d, hip, knee, ankle, foot, back):
    d.line(sc([hip, knee]), fill=OL, width=int(6.6 * S)); d.line(sc([hip, knee]), fill=SB, width=int(4.8 * S))
    d.line(sc([knee, ankle]), fill=OL, width=int(4.0 * S)); d.line(sc([knee, ankle]), fill=(60, 56, 50, 255), width=int(2.4 * S))
    d.line(sc([ankle, foot]), fill=OL, width=int(3.4 * S)); d.line(sc([ankle, foot]), fill=(60, 56, 50, 255), width=int(2.0 * S))
    fx, fy = foot
    for dx in (4, 6.5):
        d.line(sc([(fx, fy), (fx - dx, fy + 0.6)]), fill=(60, 56, 50, 255), width=int(1.6 * S))
        d.polygon(sc([(fx - dx, fy - 0.4), (fx - dx - 2.0, fy + 1.4), (fx - dx + 0.4, fy + 1.0)]), fill=(220, 210, 180, 255))
    # the sickle claw, held up off the ground
    sx, sy = fx + 1, fy - 1
    d.line(sc(curve((sx, sy), (sx - 2, sy - 6), (sx - 6.5, sy - 6.5), 8)), fill=OL, width=int(2.6 * S))
    d.line(sc(curve((sx, sy), (sx - 2, sy - 6), (sx - 6.5, sy - 6.5), 8)), fill=(236, 228, 200, 255), width=int(1.4 * S))


def storm_side():
    rnd = random.Random(4183)
    im = new(); d = ImageDraw.Draw(im)
    # the far leg first
    leg(d, (126, 104), (114, 124), (128, 144), (122, 160), True)
    # the tail: long and stiff, straight out behind, feathered at the end
    tail = spline([(128, 96), (160, 92), (196, 90), (212, 90)], 10)
    tt, tb = tubei(tail, [20, 12, 6, 3])
    d.polygon(sc(body_poly(tt, tb)), fill=SB)
    for k in range(7):
        x = 176 + k * 5
        d.polygon(sc([(x, 89), (x + 9, 82 - k * 0.3), (x + 6, 90)]), fill=SBL)
        d.polygon(sc([(x, 91), (x + 9, 98 + k * 0.3), (x + 6, 90)]), fill=SBL)
    # the body
    body = spline([(84, 92), (98, 80), (122, 82), (140, 92), (136, 106), (116, 114), (96, 110), (84, 100)], 10)
    d.polygon(sc(body), fill=SB)
    # the neck in an S, up to the head
    neck = spline([(92, 92), (80, 84), (70, 70), (64, 58)], 10)
    nt, nb = tubei(neck, [16, 13, 10, 9])
    d.polygon(sc(body_poly(nt, nb)), fill=SB)
    # the head: a long low snout, teeth, the yellow eye
    head = spline([(58, 52), (66, 50), (72, 56), (70, 62), (56, 64), (40, 64), (34, 61), (38, 57)], 10)
    d.polygon(sc(head), fill=SB)
    d.line(sc([(36, 61), (62, 62)]), fill=OL, width=int(1.0 * S))
    for x in range(38, 60, 3):
        d.polygon(sc([(x, 61.4), (x + 1.2, 61.4), (x + 0.6, 63.4)]), fill=(236, 230, 210, 255))
    eye(d, 60, 55, 2.6, iris=(40, 30, 10, 255))
    d.ellipse(sc([(58.6, 53.6), (61.4, 56.4)]), fill=YEL)
    d.ellipse(sc([(59.6, 54.2), (60.6, 55.8)]), fill=(20, 16, 10, 255))
    d.ellipse(sc([(37, 58), (39, 59.5)]), fill=(14, 12, 12, 255))             # the nostril
    # the ruff and the crest
    for k in range(6):
        y = 60 + k * 4.4
        d.polygon(sc([(74 - k * 1.2, y), (84 - k * 0.6, y - 3), (82 - k * 0.8, y + 3)]), fill=SBL)
    for k in range(4):
        d.polygon(sc([(62 + k * 3, 51 - k * 0.4), (66 + k * 3.4, 44 - k), (67 + k * 3, 51)]), fill=SBL)
    # the folded wing of an arm, feathered, lying along the side
    wing = spline([(96, 88), (110, 86), (126, 92), (130, 100), (114, 100), (100, 96)], 10)
    d.polygon(sc(wing), fill=SBL)
    for k in range(5):
        x = 104 + k * 5
        d.line(sc([(x, 90), (x + 6, 100)]), fill=SB, width=int(0.8 * S))
    d.line(sc([(96, 96), (92, 104), (96, 108)]), fill=OL, width=int(2.2 * S))
    d.line(sc([(96, 96), (92, 104), (96, 108)]), fill=(60, 56, 50, 255), width=int(1.2 * S))
    # the lightning bars, jagged yellow across back and tail and neck
    for x0, y0, x1, y1, n in ((100, 82, 112, 112, 5), (118, 84, 124, 112, 4), (134, 92, 136, 106, 3), (156, 86, 158, 98, 2), (176, 86, 178, 96, 2), (72, 66, 82, 74, 2), (82, 80, 92, 88, 2)):
        zig(d, x0, y0, x1, y1, n, 1.3)
    # the near leg, on top
    leg(d, (112, 104), (100, 124), (114, 144), (108, 160), False)
    return outlined(im)


def storm_top():
    rnd = random.Random(4184)
    im = new(); d = ImageDraw.Draw(im)
    tail = spline([(112, 120), (112, 160), (112, 196), (112, 210)], 10)
    tt, tb = tubei(tail, [22, 12, 6, 3])
    d.polygon(sc(body_poly(tt, tb)), fill=SB)
    for k in range(6):
        y = 176 + k * 5
        for s in (-1, 1):
            d.polygon(sc([(112, y), (112 + s * 9, y + 8), (112 + s * 1, y + 6)]), fill=SBL)
    body = spline([(112, 70), (126, 80), (130, 104), (122, 126), (112, 130), (102, 126), (94, 104), (98, 80), (112, 70)], 10)
    for s in (-1, 1):
        # the legs out to either side, the sickle claws
        d.line(sc([(112 + s * 12, 112), (112 + s * 24, 120), (112 + s * 22, 136)]), fill=OL, width=int(5.4 * S))
        d.line(sc([(112 + s * 12, 112), (112 + s * 24, 120), (112 + s * 22, 136)]), fill=(60, 56, 50, 255), width=int(3.4 * S))
        d.line(sc(curve((112 + s * 22, 134), (112 + s * 26, 130), (112 + s * 27, 125), 6)), fill=OL, width=int(2.6 * S))
        d.line(sc(curve((112 + s * 22, 134), (112 + s * 26, 130), (112 + s * 27, 125), 6)), fill=(236, 228, 200, 255), width=int(1.4 * S))
        # the arms half spread, feathered
        wing = [(112 + s * 12, 84), (112 + s * 34, 92), (112 + s * 38, 104), (112 + s * 28, 104), (112 + s * 14, 98)]
        d.polygon(sc(wing), fill=SBL)
        for k in range(4):
            d.line(sc([(112 + s * (18 + k * 5), 92), (112 + s * (20 + k * 5), 104)]), fill=SB, width=int(0.8 * S))
    d.polygon(sc(body), fill=SB)
    neck = spline([(112, 76), (112, 58), (112, 44)], 8)
    nt, nb = tubei(neck, [14, 11, 9])
    d.polygon(sc(body_poly(nt, nb)), fill=SB)
    d.polygon(sc(spline([(106, 46), (112, 22), (118, 46), (116, 50), (108, 50)], 8)), fill=SB)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 5 - 1.8, 40), (112 + s * 5 + 1.8, 43.6)]), fill=YEL)
        d.ellipse(sc([(112 + s * 5 - 0.6, 40.6), (112 + s * 5 + 0.6, 43)]), fill=(20, 16, 10, 255))
    for y0, y1 in ((82, 92), (96, 106), (110, 120), (134, 142), (152, 160), (58, 66)):
        zig(d, 104, y0, 120, y1, 4, 1.3)
    return outlined(im)


save_all('Fish_Pit_NeedleAngler', needle_side(), needle_top(), flip=True)
save_all('Fish_Pit_StormEel', storm_side(), storm_top(), flip=True)
print('ok')
