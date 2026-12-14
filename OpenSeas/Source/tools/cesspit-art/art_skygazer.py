# The Skygazer (PitSkygazer.cs), the fallen stars' leviathan: a stargazer the size of a whale, a box of a head with two
# eyes on top looking only up and a great upturned mouth fringed like a portcullis, its hide night-blue speckled white
# all over like the sky, with a cyan hum of electric organs behind its eyes. Its skull as a trophy (on a lump of
# star-iron), and its two dishes: cheek sashimi on black slate, and a side baked in a crust of salt and star dust.
#   python art_skygazer.py <OpenSeas Textures>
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


def sky_side():
    im = new(); rnd = random.Random(7101)
    # the body: a box of a head on the right, tapering to the tail on the left
    top = spline([(36, 112), (70, 98), (110, 84), (150, 74), (178, 72), (202, 80)], 8)
    bot = spline([(36, 120), (70, 132), (110, 144), (150, 150), (182, 148), (204, 132)], 8)
    body = top + [(206, 104)] + bot[::-1]
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(40, 116), (14, 92), (6, 116), (14, 140), (40, 118)], 6)), fill=SKYD)           # the tail fin
    fd.polygon(sc(spline([(96, 88), (80, 66), (60, 74), (56, 96)], 6)), fill=SKYD)                         # dorsal fins
    fd.polygon(sc(spline([(128, 80), (118, 60), (100, 64), (96, 86)], 6)), fill=SKYD)
    fd.polygon(sc(spline([(84, 134), (60, 150), (50, 142), (62, 128)], 6)), fill=SKYD)                     # anal fin
    fd.polygon(sc(spline([(156, 132), (130, 170), (104, 168), (118, 140)], 6)), fill=SKYL)                 # the great pectoral fin
    for k in range(5): fd.line(sc([(150, 134), (112 + k * 6, 166 - k * 2)]), fill=SKYD, width=int(1 * S))
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SKY)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(x, y - 16) for x, y in bot[::-1]] + bot), fill=BELLY)                                  # pale belly
    gd.line(sc([(x, y + 5) for x, y in top]), fill=SKYL, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    speckle(im, body, rnd, 170, 0.5, 1.4)
    constellation(im, body, [(70, 112), (84, 104), (100, 110), (112, 100), (124, 106)])
    hum = new(); hd = ImageDraw.Draw(hum)                                                                    # the electric organs, humming
    hd.ellipse(sc([(146, 82), (174, 104)]), fill=HUM)
    im.alpha_composite(clip_to(hum.filter(ImageFilter.GaussianBlur(4 * S)), body))
    sp = new(); spd = ImageDraw.Draw(sp)                                                                     # the venom spine over the pectoral
    spd.polygon(sc([(150, 122), (128, 116), (150, 128)]), fill=(220, 214, 200, 255))
    im.alpha_composite(outlined(sp, 0.6))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    # the mouth: upturned, a slit up the front of the head, fringed like a portcullis
    od.polygon(sc([(206, 76), (196, 92), (206, 104)]), fill=(120, 40, 60, 255), outline=OL)                    # the mouth open, upturned
    od.line(sc([(204, 82), (198, 100), (204, 118)]), fill=OL, width=int(1.6 * S))
    od.polygon(sc([(194, 76), (210, 70), (206, 84)]), fill=SKYD, outline=OL)                                  # lower jaw jutting up
    for k in range(6):
        x = 196 + k * 2.4
        od.line(sc([(x, 76 - k * 0.8), (x - 1, 68 - k * 0.8)]), fill=(240, 236, 220, 255), width=int(0.9 * S))   # the fringe
    od.ellipse(sc([(172, 64), (186, 76)]), fill=(250, 236, 170, 255), outline=OL)                            # the eyes on top, looking up
    od.ellipse(sc([(176, 63), (182, 69)]), fill=OL)
    od.ellipse(sc([(177, 64), (179, 66)]), fill=(255, 255, 255, 255))
    od.ellipse(sc([(160, 66), (170, 74)]), fill=(250, 236, 170, 255), outline=OL)
    od.ellipse(sc([(163, 65), (167, 69)]), fill=OL)
    od.line(sc([(176, 108), (188, 124)]), fill=SKYD, width=int(1 * S))                                         # gill slit
    return out


def sky_top():
    im = new(); rnd = random.Random(7102)
    cx = 112
    left = spline([(cx - 2, 214), (cx - 10, 176), (cx - 22, 130), (cx - 34, 88), (cx - 38, 52), (cx - 34, 28)], 8)
    right = [(2 * cx - x, y) for x, y in left]
    body = left + [(cx, 24)] + right[::-1]
    fl = new(); fd = ImageDraw.Draw(fl)
    for s in (-1, 1):
        fd.polygon(sc(spline([(cx + s * 30, 70), (cx + s * 72, 92), (cx + s * 70, 122), (cx + s * 26, 110)], 6)), fill=SKYL)   # pectorals
        for k in range(5): fd.line(sc([(cx + s * 30, 84), (cx + s * (52 + k * 4), 96 + k * 6)]), fill=SKYD, width=int(1 * S))
        fd.polygon(sc(spline([(cx + s * 16, 150), (cx + s * 34, 170), (cx + s * 14, 176)], 6)), fill=SKYD)
    fd.polygon(sc(spline([(cx, 204), (cx - 22, 222), (cx, 216), (cx + 22, 222)], 6)), fill=SKYD)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SKY)
    g = new(); gd = ImageDraw.Draw(g); gd.line(sc([(cx, 40), (cx, 200)]), fill=SKYL, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    speckle(im, body, rnd, 220, 0.5, 1.4)
    constellation(im, body, [(cx - 10, 120), (cx + 4, 132), (cx - 4, 148), (cx + 10, 160)])
    hum = new(); hd = ImageDraw.Draw(hum); hd.ellipse(sc([(cx - 24, 50), (cx + 24, 78)]), fill=HUM)
    im.alpha_composite(clip_to(hum.filter(ImageFilter.GaussianBlur(5 * S)), body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.arc(sc([(cx - 30, 18), (cx + 30, 44)]), 180, 360, fill=OL, width=int(1.6 * S))                        # the mouth, a wide slot across the front
    for k in range(13):
        x = cx - 24 + k * 4
        od.line(sc([(x, 27), (x, 21)]), fill=(240, 236, 220, 255), width=int(0.9 * S))
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 12 - 7, 40), (cx + s * 12 + 7, 54)]), fill=(250, 236, 170, 255), outline=OL)
        od.ellipse(sc([(cx + s * 12 - 3, 44), (cx + s * 12 + 3, 50)]), fill=OL)
    return out


def skull_trophy():
    R = 128; rnd = random.Random(7103)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(18, 98), (110, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    iron = [(24, 112), (18, 98), (30, 86), (52, 82), (80, 84), (102, 90), (108, 104), (98, 116), (60, 118)]   # the lump of star-iron
    d.polygon(sc(iron), fill=(70, 66, 70, 255), outline=OL)
    for k in range(14):
        x, y = rnd.uniform(26, 100), rnd.uniform(90, 112); r = rnd.uniform(1.2, 2.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(46, 42, 48, 255))
    d.line(sc([(32, 90), (60, 86), (96, 94)]), fill=(150, 150, 160, 255), width=int(1 * S))
    sk = Image.new('RGBA', im.size, (0, 0, 0, 0)); kd = ImageDraw.Draw(sk)
    box = [(30, 88), (28, 54), (40, 36), (86, 32), (100, 44), (100, 86)]
    kd.polygon(sc(box), fill=(226, 220, 204, 255))
    for k in range(40):
        x, y = rnd.uniform(32, 98), rnd.uniform(38, 86); r = rnd.uniform(0.6, 1.4)
        kd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 156, 190, 255))
    kd.ellipse(sc([(44, 34), (60, 46)]), fill=(30, 26, 34, 255)); kd.ellipse(sc([(66, 32), (82, 44)]), fill=(30, 26, 34, 255))   # the sockets on top, looking up
    kd.polygon(sc([(86, 40), (104, 30), (104, 70), (96, 86)]), fill=(206, 198, 180, 255))                    # the upturned jaw
    for k in range(7): kd.line(sc([(92 + k * 1.8, 38 - k * 1.2), (92 + k * 1.8, 30 - k * 1.2)]), fill=(240, 236, 222, 255), width=int(1 * S))
    kd.line(sc([(36, 66), (90, 64)]), fill=(170, 160, 140, 255), width=int(1 * S))
    im.alpha_composite(outlined(sk, 0.7))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def cheek_sashimi():
    rnd = random.Random(7104)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 38), (122, 110)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(8, 32), (118, 104)]), fill=(30, 30, 36, 255), outline=OL, width=int(1.3 * S))           # black slate
    for k in range(70):                                                                                  # salt speckled on it like the hide
        x, y = rnd.uniform(12, 114), rnd.uniform(36, 100); r = rnd.uniform(0.5, 1.2)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 240, 236, 255))
    for k in range(6):                                                                                   # the slices, pale and translucent, a fan
        x = 24 + k * 12
        sl = [(x, 52), (x + 14, 48), (x + 18, 84), (x + 4, 88)]
        d.polygon(sc(sl), fill=(246, 226, 222, 255), outline=OL)
        d.line(sc([(x + 3, 56), (x + 15, 52)]), fill=(255, 250, 248, 255), width=int(1.2 * S))
        d.line(sc([(x + 5, 70), (x + 16, 66)]), fill=(232, 196, 196, 255), width=int(0.8 * S))
    d.ellipse(sc([(92, 76), (104, 86)]), fill=(150, 200, 90, 255), outline=OL)                              # a dab of wasabi
    for k in range(5):                                                                                   # little star-shaped flakes of chive flower
        x, y = 30 + k * 16, 94
        for a in range(5):
            aa = math.radians(a * 72 - 90)
            d.line(sc([(x, y), (x + math.cos(aa) * 2.4, y + math.sin(aa) * 2.4)]), fill=(200, 170, 255, 255), width=int(0.8 * S))
    dsave(im, 'SignatureSkygazer')


def star_crust():
    rnd = random.Random(7105)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 34), (124, 118)]), fill=(20, 16, 14, 100)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 28), (120, 112)]), fill=(150, 112, 70, 255), outline=OL, width=int(1.3 * S))         # a wooden board
    d.ellipse(sc([(12, 34), (114, 106)]), fill=(176, 136, 90, 255))
    crust = spline([(18, 70), (40, 50), (80, 46), (108, 60), (110, 76), (84, 94), (40, 92)], 8)              # the crust, a fish shape, black and white
    d.polygon(sc(crust), fill=(52, 50, 60, 255), outline=OL)
    for k in range(160):
        x, y = rnd.uniform(20, 108), rnd.uniform(48, 92); r = rnd.uniform(0.6, 1.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 234, 228, 255) if rnd.random() < 0.6 else (90, 88, 104, 255))
    d.polygon(sc([(60, 52), (88, 50), (96, 66), (82, 78), (58, 72)]), fill=(250, 232, 216, 255), outline=OL)   # cracked open, the white flesh
    d.line(sc([(64, 60), (90, 60)]), fill=(232, 208, 190, 255), width=int(1.2 * S))
    d.line(sc([(62, 68), (86, 70)]), fill=(232, 208, 190, 255), width=int(1.2 * S))
    for k in range(4):                                                                                   # shards of crust broken off
        x, y = 70 + rnd.uniform(-30, 30), 100 + rnd.uniform(-2, 4)
        d.polygon(sc([(x, y), (x + 6, y - 2), (x + 4, y + 3)]), fill=(52, 50, 60, 255), outline=OL)
    d.polygon(sc([(98, 40), (110, 36), (112, 46), (102, 48)]), fill=(250, 220, 90, 255), outline=OL)       # a lemon wedge
    dsave(im, 'SignatureSkygazerCrust')


save_all('Fish_Pit_Skygazer', sky_side(), sky_top())
skull_trophy().save(os.path.join(T, 'Cesspit', 'PitSkygazerSkull.png'))
cheek_sashimi()
star_crust()
print('ok')
