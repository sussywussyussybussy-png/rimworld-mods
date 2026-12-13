# The stratum's new life, XXVI (13 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_PelicanEel        a pelican eel of the black maw: a thin black eel with a mouth that is most of it, a loose
#                              jaw and pouch big as a sack, a tiny eye at the snout's tip, a whip of tail lit pink at the
#                              end; side on, and from above
#   Fish_Pit_TelescopeOctopus  a telescope octopus of the drowned library: a little octopus of clear jelly, its gut a
#                              gold spindle inside, its two eyes up on tubes like a pair of opera glasses; side on, and
#                              from above, the eyes seen end on
#   Fish_Pit_CockatooSquid     a cockatoo squid of the glass garden: a clear barrel of a squid dotted with rust-red
#                              spots, two little round fins at the tail, its arms raised over its head in a crest; side
#                              on, and from above
#   Fish_Pit_Bloodbelly        a bloodbelly comb jelly of the egg orchard: a lobed helmet of clear jelly with a gut
#                              blood-red inside it, eight rows of combs down it running with rainbows; side on, and
#                              from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife26.py "<mod>/Textures/OpenSeas"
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



EB, EBD, EBL = (34, 30, 38, 255), (18, 16, 22, 255), (70, 62, 78, 255)


def pelican_side():
    rnd = random.Random(4911)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(206, 100), (170, 104), (130, 110), (96, 120), (70, 136), (46, 150), (26, 156), (12, 150)], 12)
    top, bot = tubei(spine, [16, 14, 11, 8, 6, 4, 2.5, 1.2])
    d.polygon(sc(poly(top, bot)), fill=EB)
    jt, jb = tubei(spline([(150, 104), (180, 94), (214, 84)], 8), [9, 6, 2.5])
    pouch = spline([(212, 88), (218, 120), (206, 160), (178, 182), (150, 170), (140, 136), (152, 108)], 12)
    d.polygon(sc(pouch), fill=EBD)                                                    # the pouch, slung open under the jaw
    d.polygon(sc(spline([(206, 96), (210, 124), (198, 156), (176, 170), (156, 160), (150, 134), (160, 112)], 12)), fill=(70, 24, 38, 255))
    d.polygon(sc(poly(jt, jb)), fill=EB)                                              # the upper jaw, a long thin blade
    shade(im, mask_of(pouch), (90, 40, 60, 255), 8)
    mottle(im, poly(top, bot), rnd, 40, [(50, 44, 56, 160)], 2, 5, 1.2)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(212, 86), (182, 95), (152, 104)], 8)), fill=EBL, width=max(1, int(0.9 * S)))       # the jaw's edge
    eye(od, 206, 84, 2.4, iris=(20, 20, 24, 255))
    g = new(); ImageDraw.Draw(g).ellipse(sc([(4, 142), (24, 160)]), fill=(255, 120, 170, 220))
    out.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(9, 146), (17, 154)]), fill=(255, 190, 220, 255))
    return out


def pelican_top():
    rnd = random.Random(4912)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 60), (cx + 8, 100), (cx - 6, 140), (cx + 10, 176), (cx - 2, 206), (cx + 6, 218)], 12)
    top, bot = tubei(spine, [12, 9, 6, 4, 2.4, 1.2])
    d.polygon(sc(poly(top, bot)), fill=EB)
    jaw = spline([(cx, 8), (cx + 46, 40), (cx + 40, 74), (cx + 10, 82), (cx, 70), (cx - 10, 82), (cx - 40, 74), (cx - 46, 40), (cx, 8)], 12)
    d.polygon(sc(jaw), fill=EBD)
    d.polygon(sc(spline([(cx, 20), (cx + 34, 44), (cx + 30, 68), (cx, 62), (cx - 30, 68), (cx - 34, 44), (cx, 20)], 10)), fill=(58, 20, 30, 255))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 3, 12, 1.8, iris=(20, 20, 24, 255))
    g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - 4, 210), (cx + 16, 226)]), fill=(255, 120, 170, 220))
    out.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    return out


JEL, JELD, GUT = (200, 220, 236, 120), (150, 176, 200, 170), (230, 170, 60, 255)


def scope_side():
    im = new(); d = ImageDraw.Draw(im)
    for k in range(6):                                                               # the webbed arms trailing down
        x0 = 70 + k * 18
        d.polygon(sc(spline([(x0, 140), (x0 - 8 + k * 2, 180), (x0 - 4 + k * 3, 210), (x0 + 4, 186), (x0 + 10, 144)], 8)), fill=JELD)
    d.polygon(sc(spline([(64, 140), (90, 170), (130, 176), (170, 168), (180, 140)], 8)), fill=(190, 214, 232, 90))   # the web
    bell = spline([(60, 142), (56, 100), (80, 62), (122, 50), (164, 64), (186, 104), (182, 142), (120, 150)], 12)
    d.polygon(sc(bell), fill=JEL)
    d.polygon(sc(spline([(104, 132), (110, 96), (124, 74), (134, 98), (130, 132), (118, 140)], 10)), fill=GUT)          # the gut, a gold spindle
    d.polygon(sc(spline([(112, 128), (116, 100), (124, 86), (128, 104), (124, 128)], 8)), fill=(250, 214, 110, 255))
    for s, x in ((-1, 100), (1, 142)):                                               # the two eyes up on tubes
        d.polygon(sc([(x - 9, 70), (x - 8 + s * 2, 22), (x + 8 + s * 2, 22), (x + 9, 70)]), fill=JELD)
    shade(im, mask_of(blob(100, 80, 40, 30)), (255, 255, 255, 140), 6)
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    for s, x in ((-1, 100), (1, 142)):
        xe = x + s * 2
        od.ellipse(sc([(xe - 9, 16), (xe + 9, 28)]), fill=(40, 36, 30, 255), outline=OL)
        od.ellipse(sc([(xe - 6, 18), (xe + 6, 25)]), fill=(210, 170, 70, 255))
        od.ellipse(sc([(xe - 3, 19.5), (xe + 3, 23.5)]), fill=(12, 10, 10, 255))
    od.line(sc(spline([(74, 84), (88, 62), (110, 54)], 6)), fill=(255, 255, 255, 200), width=max(1, int(1.2 * S)))
    return out


def scope_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    for k in range(8):
        a = k * 6.283 / 8 + 0.2
        pts = [(cx + math.cos(a + t * 0.03) * (40 + t * 1.4), cy + math.sin(a + t * 0.03) * (40 + t * 1.4)) for t in range(0, 44, 4)]
        top, bot = tubei(pts, [12, 8, 4, 1.5])
        d.polygon(sc(poly(top, bot)), fill=JELD)
    d.ellipse(sc([(cx - 70, cy - 70), (cx + 70, cy + 70)]), fill=(190, 214, 232, 70))   # the web
    body = blob(cx, cy, 50, 46)
    d.polygon(sc(body), fill=JEL)
    d.polygon(sc(blob(cx + 4, cy + 22, 7, 14)), fill=GUT)
    shade(im, mask_of(blob(cx - 16, cy - 16, 28, 22)), (255, 255, 255, 120), 6)
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):                                                                # the eye-tubes, end on
        x, y = cx + s * 26, cy - 22
        od.ellipse(sc([(x - 9, y - 9), (x + 9, y + 9)]), fill=(40, 36, 30, 255), outline=OL)
        od.ellipse(sc([(x - 6.5, y - 6.5), (x + 6.5, y + 6.5)]), fill=(210, 170, 70, 255))
        od.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), fill=(12, 10, 10, 255))
        od.ellipse(sc([(x - 4, y - 5), (x - 1, y - 2)]), fill=(255, 255, 255, 220))
    return out


SQ, SQD, SPOT = (214, 224, 232, 125), (170, 190, 206, 180), (180, 70, 40, 235)


def cockatoo_side():
    rnd = random.Random(4915)
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc(spline([(24, 110), (6, 110 + s * 24), (16, 110 + s * 30), (36, 112)], 8)), fill=SQD)    # the round fins
    body = spline([(22, 112), (40, 82), (90, 70), (140, 74), (170, 86), (178, 112), (170, 138), (140, 150), (90, 154), (40, 142), (22, 112)], 12)
    d.polygon(sc(body), fill=SQ)
    d.polygon(sc(spline([(90, 118), (120, 104), (150, 110), (140, 124), (110, 126)], 8)), fill=(70, 60, 70, 220))           # the ink sac and gut
    d.polygon(sc(spline([(60, 112), (90, 106), (120, 112), (90, 118)], 8)), fill=(200, 150, 90, 200))
    for k in range(8):                                                               # the crest of arms, raised over the head
        a = -1.25 + k * 0.12
        x0, y0 = 182, 104 + k * 1.2
        pts = [(x0, y0), (x0 + 18 + k * 2, y0 - 22 - k), (x0 + 6 + k * 5, y0 - 52 - k * 3)]
        top, bot = tubei(spline(pts, 6), [5, 3.2, 1.2])
        d.polygon(sc(poly(top, bot)), fill=SQD)
    d.polygon(sc(blob(184, 112, 12, 16)), fill=SQ)                                   # the head
    shade(im, mask_of(blob(100, 84, 70, 10)), (255, 255, 255, 150), 5)
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    for k in range(60):                                                              # the rust-red spots
        x, y = rnd.uniform(36, 172), rnd.uniform(78, 148)
        if (((x - 100) / 74) ** 2 + ((y - 112) / 40) ** 2) > 0.92: continue
        r = rnd.uniform(1.0, 2.4)
        od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPOT)
    eye(od, 186, 112, 6, iris=(30, 28, 36, 255))
    g = new(); ImageDraw.Draw(g).ellipse(sc([(180, 120), (192, 128)]), fill=(150, 240, 255, 230))   # the light under the eye
    out.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.5 * S)))
    return out


def cockatoo_top():
    rnd = random.Random(4916)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1): d.polygon(sc(spline([(cx, 196), (cx + s * 28, 210), (cx + s * 22, 222), (cx, 210)], 8)), fill=SQD)
    for k in range(8):
        s = -1 if k < 4 else 1; j = k % 4
        pts = [(cx + s * (4 + j * 3), 40), (cx + s * (10 + j * 8), 20), (cx + s * (8 + j * 12), 4)]
        top, bot = tubei(spline(pts, 6), [5, 3, 1.2])
        d.polygon(sc(poly(top, bot)), fill=SQD)
    body = spline([(cx, 36), (cx + 34, 60), (cx + 40, 120), (cx + 24, 180), (cx, 204), (cx - 24, 180), (cx - 40, 120), (cx - 34, 60), (cx, 36)], 12)
    d.polygon(sc(body), fill=SQ)
    d.polygon(sc(blob(cx, 110, 10, 30)), fill=(70, 60, 70, 220))
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    for k in range(60):
        x, y = rnd.uniform(cx - 36, cx + 36), rnd.uniform(44, 196)
        if (((x - cx) / 36) ** 2 + ((y - 120) / 80) ** 2) > 0.9: continue
        r = rnd.uniform(1.0, 2.4)
        od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPOT)
    for s in (-1, 1): eye(od, cx + s * 24, 48, 5, iris=(30, 28, 36, 255))
    return out


BJ, BLOOD, BLOODD = (226, 214, 226, 110), (170, 20, 40, 255), (110, 10, 26, 255)
RAIN = [(255, 80, 80), (255, 190, 60), (240, 250, 90), (90, 240, 140), (80, 190, 255), (180, 110, 255)]


def combs(out, pts, phase):
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(len(pts) - 1):
        c = RAIN[(i + phase) % len(RAIN)]
        gd.line(sc([pts[i], pts[i + 1]]), fill=c + (255,), width=int(2.6 * S))
    out.alpha_composite(glow_of(g, (255, 255, 255, 255), 2.5, 0.6))
    out.alpha_composite(g)


def blood_side():
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(112, 26), (160, 40), (184, 90), (182, 150), (166, 196), (140, 186), (112, 200), (84, 186), (58, 196), (42, 150), (40, 90), (64, 40), (112, 26)], 12)
    d.polygon(sc(body), fill=BJ)
    gut = spline([(112, 56), (140, 78), (148, 130), (134, 168), (112, 178), (90, 168), (76, 130), (84, 78), (112, 56)], 12)
    d.polygon(sc(gut), fill=BLOOD)
    shade(im, mask_of(gut), BLOODD + (0,) if False else BLOODD, 6)
    shade(im, mask_of(blob(86, 70, 18, 30)), (255, 140, 150, 200), 6)
    out = outlined(im, 0.9)
    for k, x in enumerate((54, 84, 140, 170)):
        pts = spline([(112 + (x - 112) * 0.3, 32), (x, 90), (x + (x - 112) * 0.05, 150), (112 + (x - 112) * 0.9, 190)], 8)
        combs(out, pts, k * 2)
    return out


def blood_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    body = blob(cx, cy, 76, 64, wob=lambda a: 1 + 0.06 * math.cos(4 * a))
    d.polygon(sc(body), fill=BJ)
    d.polygon(sc(blob(cx, cy, 42, 30)), fill=BLOOD)
    shade(im, mask_of(blob(cx, cy, 42, 30)), BLOODD, 8)
    out = outlined(im, 0.9)
    for k in range(8):
        a = k * 6.283 / 8 + 0.39
        pts = [(cx + math.cos(a) * r * 1.1, cy + math.sin(a) * r * 0.92) for r in range(14, 66, 6)]
        combs(out, pts, k)
    return out


save_all('Fish_Pit_PelicanEel', pelican_side(), pelican_top())
save_all('Fish_Pit_TelescopeOctopus', scope_side(), scope_top())
save_all('Fish_Pit_CockatooSquid', cockatoo_side(), cockatoo_top())
save_all('Fish_Pit_Bloodbelly', blood_side(), blood_top())
