# The Cinder Iguana (PitCinderIguana.cs), the lava gardens' leviathan: a marine iguana as long as a ship, black as the
# glass, with a saw-tooth crest and a blunt old face crusted white with salt. Its crest as a trophy (on a slab of black
# glass), and its two dishes: tataki seared black and red inside, and a side smoked over smoke fern.
#   python art_cinderiguana.py <OpenSeas Textures>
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



# ---- the Vesper
MAN, MANL, MAND = (74, 20, 30, 255), (132, 44, 56, 255), (34, 10, 16, 255)
WEB, WEBL = (42, 12, 20, 255), (96, 30, 42, 255)
SPN, TIPB, LITE = (236, 226, 220, 255), (14, 10, 12, 255), (110, 170, 255)


GL, GLL, GLD = (222, 234, 242, 225), (248, 252, 255, 240), (168, 190, 206, 230)
BONE = (128, 156, 184, 220)
FINC = (228, 238, 246, 195)
DARKFIN = (84, 92, 104, 235)


BODY, BODYL, BODYD = (214, 178, 166, 255), (238, 214, 202, 255), (158, 118, 110, 255)
FLEECE, FLEECED = (246, 244, 236, 255), (200, 196, 182, 255)
RED, REDL, REDD = (196, 36, 40, 255), (236, 90, 80, 255), (120, 16, 24, 255)
YEL = (236, 210, 70, 255)


SKY, SKYL, SKYD = (40, 46, 88, 255), (76, 86, 140, 255), (18, 20, 44, 255)
BELLY = (176, 170, 190, 255)
HUM = (140, 220, 255, 255)


def speckle(im, body, rnd, n, rmin, rmax):
    sp = new(); d = ImageDraw.Draw(sp)
    xs = [x for x, y in body]; ys = [y for x, y in body]
    for k in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax) * (2.2 if rnd.random() < 0.06 else 1)
        a = 255 if r > 1.2 else 220
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 248, 236, a))
    g = sp.filter(ImageFilter.GaussianBlur(1.5 * S))
    im.alpha_composite(clip_to(g, body)); im.alpha_composite(clip_to(sp, body))


def constellation(im, body, pts):
    c = new(); d = ImageDraw.Draw(c)
    d.line(sc(pts), fill=(220, 230, 255, 150), width=int(0.6 * S))
    for x, y in pts: d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(255, 250, 220, 255))
    im.alpha_composite(clip_to(c, body))


IG, IGD, IGL = (40, 38, 42, 255), (18, 16, 20, 255), (92, 84, 88, 255)
RUST = (150, 70, 46, 255)
SALT = (238, 236, 228, 255)


def leg(d, pts, w, col):
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    x, y = pts[-1]
    for k in range(4):                                                   # long clawed toes
        a = math.radians(-40 + k * 26)
        d.line(sc([(x, y), (x + math.cos(a) * w * 1.6, y + math.sin(a) * w * 0.7 + 1)]), fill=OL, width=int(1.6 * S))
        d.line(sc([(x, y), (x + math.cos(a) * w * 1.5, y + math.sin(a) * w * 0.7 + 1)]), fill=col, width=int(0.9 * S))


def crest(d, pts, h, rnd, col):
    for i in range(0, len(pts) - 1, 2):
        x, y = pts[i]; x2, y2 = pts[i + 1]
        hh = h * rnd.uniform(0.75, 1.1)
        d.polygon(sc([(x - 2.2, y + 1), (x + rnd.uniform(-1, 2), y - hh), (x2 + 1.6, y2 + 1)]), fill=col, outline=OL)


def scales_on(lay, body, rnd, n, col, rmin, rmax):
    g = new(); gd = ImageDraw.Draw(g)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(rmin, rmax)
        gd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col)
    lay.alpha_composite(clip_to(g, body))


def iguana_side():
    im = new(); rnd = random.Random(7301)
    d = ImageDraw.Draw(im)
    far = (14, 12, 16, 255)
    leg(d, [(80, 134), (70, 146), (62, 156)], 6, far)
    leg(d, [(148, 134), (160, 146), (170, 154)], 5.5, far)
    tsp = spline([(70, 128), (44, 132), (22, 128), (6, 118)], 10)           # the tail, flattened, an oar
    tt, tb = tubei(tsp, [22, 26, 16, 4])
    tail = poly(tt, tb)
    bsp = spline([(62, 126), (96, 118), (140, 116), (168, 118), (182, 116)], 10)
    bt, bb = tubei(bsp, [26, 34, 34, 28, 22])
    body = poly(bt, bb)
    head = spline([(176, 104), (196, 98), (214, 104), (218, 116), (212, 126), (186, 128), (174, 122)], 8)   # blunt
    lay = new(); ld = ImageDraw.Draw(lay)
    crest(ld, spline([(60, 114), (96, 102), (140, 100), (170, 102), (188, 98)], 4), 11, rnd, IGD)
    crest(ld, spline([(10, 112), (30, 118), (58, 116)], 4), 6, rnd, IGD)
    ld.polygon(sc(tail), fill=IG)
    ld.polygon(sc(body), fill=IG)
    ld.polygon(sc(head), fill=IG)
    leg(ld, [(92, 136), (82, 148), (74, 160)], 7, IG)
    leg(ld, [(156, 134), (164, 148), (176, 158)], 6.5, IG)
    scales_on(lay, body + tail, rnd, 260, IGL[:3] + (120,), 0.8, 1.8)
    sh = new(); ImageDraw.Draw(sh).line(sc([(x, y + 6) for x, y in bt[4:-4]]), fill=RUST[:3] + (110,), width=int(7 * S))    # a rusty flush along the flank
    lay.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    sl = new(); sd = ImageDraw.Draw(sl)                                      # the salt crusted on its face
    for _ in range(70):
        x, y = rnd.uniform(190, 218), rnd.uniform(98, 118); r = rnd.uniform(0.8, 2.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT)
    lay.alpha_composite(clip_to(sl, head))
    for _ in range(18):                                                      # big round tubercles on the cheek
        x, y = rnd.uniform(180, 200), rnd.uniform(108, 124); r = rnd.uniform(1.4, 2.6)
        ImageDraw.Draw(lay).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=IGL)
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(194, 104), (202, 112)]), fill=(150, 30, 20, 255))
    od.ellipse(sc([(196.5, 106), (199.5, 110)]), fill=(10, 8, 8, 255))
    od.line(sc([(216, 120), (190, 124)]), fill=(10, 8, 8, 255), width=int(0.9 * S))
    for k in range(4):                                                       # a puff of salt, just sneezed
        g = new(); ImageDraw.Draw(g).ellipse(sc([(214 + k * 3, 108 - k * 4), (222 + k * 3, 116 - k * 4)]), fill=(255, 255, 255, 120))
        out.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.5 * S)))
    return out


def iguana_top():
    im = new(); cx = 112; rnd = random.Random(7302)
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):                                                        # sprawled legs
        leg(ld, [(cx + s * 14, 70), (cx + s * 32, 70), (cx + s * 40, 56)], 7, IG)
        leg(ld, [(cx + s * 14, 128), (cx + s * 32, 134), (cx + s * 40, 148)], 7.5, IG)
    tsp = spline([(cx, 140), (cx + 8, 168), (cx - 4, 196), (cx + 6, 222)], 10)
    tt, tb = tubei(tsp, [14, 14, 9, 3]); tail = poly(tt, tb)
    body = spline([(cx, 40), (cx + 15, 60), (cx + 19, 96), (cx + 15, 132), (cx + 7, 146), (cx - 7, 146), (cx - 15, 132), (cx - 19, 96), (cx - 15, 60), (cx, 40)], 10)
    head = spline([(cx, 8), (cx + 12, 14), (cx + 15, 34), (cx + 10, 48), (cx - 10, 48), (cx - 15, 34), (cx - 12, 14), (cx, 8)], 8)
    ld.polygon(sc(tail), fill=IG)
    ld.polygon(sc(body), fill=IG)
    ld.polygon(sc(head), fill=IG)
    scales_on(lay, body + tail, rnd, 260, IGL[:3] + (120,), 0.8, 1.8)
    sl = new(); sd = ImageDraw.Draw(sl)
    for _ in range(60):
        x, y = cx + rnd.uniform(-12, 12), rnd.uniform(8, 30); r = rnd.uniform(0.8, 2.2)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT)
    lay.alpha_composite(clip_to(sl, head))
    cr = new(); cd = ImageDraw.Draw(cr)                                      # the crest down the spine, seen from above
    for y in range(44, 200, 6):
        w = 3.2 if y < 150 else 2
        cd.polygon(sc([(cx - w, y + 4), (cx, y - 2), (cx + w, y + 4)]), fill=(70, 64, 70, 255), outline=OL)
    lay.alpha_composite(cr)
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 12 - 3, 24), (cx + s * 12 + 3, 30)]), fill=(150, 30, 20, 255))
        od.ellipse(sc([(cx + s * 12 - 1.2, 25.5), (cx + s * 12 + 1.2, 28.5)]), fill=(10, 8, 8, 255))
    return out


def crest_trophy():
    R = 128; rnd = random.Random(7303)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(12, 96), (116, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    slab = [(10, 106), (18, 92), (60, 86), (104, 90), (118, 102), (108, 116), (50, 120)]
    d.polygon(sc(slab), fill=(34, 30, 40, 255), outline=OL)
    d.line(sc([(22, 96), (60, 90), (102, 94)]), fill=(120, 110, 140, 255), width=int(1.2 * S))      # the glass's sheen
    d.line(sc([(30, 110), (70, 112)]), fill=(70, 64, 84, 255), width=int(0.8 * S))
    cr = Image.new('RGBA', im.size, (0, 0, 0, 0)); cd = ImageDraw.Draw(cr)
    cd.polygon(sc(spline([(16, 96), (40, 84), (70, 80), (100, 84), (114, 94)], 6) + [(100, 92), (70, 90), (40, 92)]), fill=(70, 50, 44, 255))   # the ridge of hide
    for k in range(9):
        x = 20 + k * 11
        h = 46 + 18 * math.sin((k + 0.5) / 9 * math.pi) + rnd.uniform(-4, 4)
        cd.polygon(sc([(x - 4.5, 88), (x + rnd.uniform(-2, 3), 88 - h), (x + 5.5, 88)]), fill=(46, 42, 48, 255))
        cd.line(sc([(x - 1, 86), (x + 0.5, 88 - h + 8)]), fill=(110, 100, 110, 255), width=int(1 * S))
    im.alpha_composite(outlined(cr, 0.7))
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(glow).line(sc([(20, 90), (110, 90)]), fill=(255, 120, 40, 140), width=int(4 * S))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(3 * S)))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def tataki():
    rnd = random.Random(7304)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 40), (124, 116)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 34), (120, 108)]), fill=(44, 40, 46, 255), outline=OL, width=int(1.3 * S))      # a dark plate
    d.ellipse(sc([(12, 40), (114, 102)]), fill=(58, 54, 60, 255))
    for k in range(6):                                                   # slices, seared black rims, red inside, fanned
        x = 22 + k * 13; y = 58 + abs(k - 2.5) * 3
        d.polygon(sc([(x, y), (x + 14, y - 3), (x + 17, y + 22), (x + 3, y + 25)]), fill=(30, 22, 22, 255), outline=OL)
        d.polygon(sc([(x + 2, y + 1.5), (x + 12.5, y - 1), (x + 15, y + 20.5), (x + 4.5, y + 23)]), fill=(200, 60, 66, 255))
        d.line(sc([(x + 4, y + 6), (x + 13, y + 4)]), fill=(240, 130, 130, 255), width=int(0.9 * S))
    d.ellipse(sc([(88, 84), (106, 96)]), fill=(244, 244, 236, 255), outline=OL)       # grated radish
    d.ellipse(sc([(92, 86), (97, 90)]), fill=(250, 140, 60, 255))
    d.ellipse(sc([(20, 86), (40, 98)]), fill=(120, 70, 30, 200), outline=OL)          # a pool of ponzu
    for k in range(6):                                                   # chives
        x = 36 + k * 9
        d.line(sc([(x, 54), (x + 3, 51)]), fill=(110, 190, 80, 255), width=int(1 * S))
    dsave(im, 'SignatureCinderIguana')


def smoked():
    rnd = random.Random(7305)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 50), (124, 108)]), fill=(20, 16, 14, 100)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(6, 44), (120, 102)]), radius=6 * S, fill=(150, 108, 66, 255), outline=OL, width=int(1.3 * S))   # a plank
    for k in range(4): d.line(sc([(10, 52 + k * 13), (116, 50 + k * 13)]), fill=(126, 88, 52, 255), width=int(0.8 * S))
    for k in range(5):                                                   # the fern it was smoked over, dark and curled
        x = 16 + k * 22
        pts = spline([(x, 96), (x + 4, 84), (x + 10, 80), (x + 12, 86)], 6)
        d.line(sc(pts), fill=(70, 80, 50, 255), width=int(1.4 * S))
        for j in range(1, len(pts), 2):
            px, py = pts[j]
            d.line(sc([(px, py), (px - 3, py - 2)]), fill=(70, 80, 50, 255), width=int(0.8 * S))
    side = spline([(20, 74), (44, 58), (84, 54), (110, 62), (104, 80), (70, 88), (34, 86)], 8)
    d.polygon(sc(side), fill=(196, 132, 56, 255), outline=OL)           # the side, dark gold
    g = dnew(); ImageDraw.Draw(g).line(sc([(30, 66), (70, 60), (100, 64)]), fill=(240, 190, 110, 200), width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), side))
    d = ImageDraw.Draw(im)
    for k in range(7):                                                   # the flakes, coming apart
        x = 32 + k * 10
        d.arc(sc([(x - 6, 60), (x + 6, 84)]), 280, 80, fill=(140, 86, 34, 255), width=int(1 * S))
    for k in range(3):
        x = 40 + k * 20
        d.line(sc(spline([(x, 50), (x - 4, 40), (x + 3, 30), (x - 2, 18)], 6)), fill=(255, 255, 255, 80), width=int(1.4 * S))
    dsave(im, 'SignatureCinderIguanaSmoked')


# redrawn in art_redraw591.py: save_all('Fish_Pit_CinderIguana', iguana_side(), iguana_top())
crest_trophy().save(os.path.join(T, 'Cesspit', 'PitCinderIguanaCrest.png'))
tataki()
smoked()
print('ok')
