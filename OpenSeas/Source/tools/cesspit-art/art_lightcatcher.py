# The Lightcatcher (Design/PitLeviathans.md), the glass forest's leviathan, and its trophy and two dishes.
#   Fish_Pit_Lightcatcher         a ray of living glass seen from above: an angular, faceted body like cut crystal,
#                                 pale and clear, bands of every colour bending through it, a row of little crystal
#                                 spires down its back, a long glass tail with a crystal barb
#   Cesspit/PitLightcatcherLens   its trophy: the lens of its eye in a black iron ring on a plinth, colours thrown under it
#   Cooking/SignatureLightcatcher glass sashimi: faceted clear cubes on shaved ice in a black dish, colours on the ice,
#                                 a wedge of yuzu
#   Cooking/SignatureSmokedGlass  smoked-glass yaki: dark smoky slabs grill-marked on a board, grated daikon, soy
#   python art_lightcatcher.py "<mod>/Textures/OpenSeas"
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


GLS, GLSD, GLSL, RIM = (196, 232, 240, 255), (130, 176, 194, 255), (236, 250, 252, 255), (255, 255, 255, 255)
SPEC = [(255, 90, 90), (255, 160, 60), (255, 230, 80), (110, 240, 110), (90, 190, 255), (120, 110, 255), (220, 110, 255)]


def ray_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the tail first, under the body
    tail = [(cx, 150), (cx + 1, 180), (cx - 1, 206)]
    d.line(sc(tail), fill=OL, width=int(5 * S)); d.line(sc(tail), fill=GLS, width=int(3 * S))
    d.line(sc([(cx - 0.8, 152), (cx - 1.2, 204)]), fill=GLSL, width=int(1 * S))
    d.polygon(sc([(cx - 1, 200), (cx - 7, 210), (cx - 1, 222), (cx + 5, 210)]), fill=GLSL, outline=OL)       # the crystal barb
    d.line(sc([(cx - 1, 202), (cx - 1, 220)]), fill=(170, 220, 255, 255), width=int(0.8 * S))
    # the body: angular, faceted
    out_pts = [(cx, 30), (cx + 26, 52), (cx + 64, 76), (cx + 100, 100), (cx + 82, 116), (cx + 44, 136), (cx + 14, 152), (cx, 156),
               (cx - 14, 152), (cx - 44, 136), (cx - 82, 116), (cx - 100, 100), (cx - 64, 76), (cx - 26, 52)]
    body = out_pts
    d.polygon(sc(body), fill=GLS)
    c0 = (cx, 98)
    fac = new(); fd = ImageDraw.Draw(fac)                                                                     # the facets, light and dark by turns
    for i in range(len(out_pts)):
        a, b = out_pts[i], out_pts[(i + 1) % len(out_pts)]
        mid = ((a[0] + b[0]) / 2 * 0.55 + c0[0] * 0.45, (a[1] + b[1]) / 2 * 0.55 + c0[1] * 0.45)
        fd.polygon(sc([a, b, mid]), fill=(GLSL if i % 2 == 0 else GLSD)[:3] + (120,))
        fd.polygon(sc([a, mid, c0]), fill=(GLSL if i % 3 == 0 else GLS)[:3] + (80,))
    im.alpha_composite(clip_to(fac, body))
    rb = new(); rd = ImageDraw.Draw(rb)                                                                      # the light bending through it
    for k, col in enumerate(SPEC):
        x0 = 40 + k * 9
        rd.polygon(sc([(x0, 60), (x0 + 8, 60), (x0 + 60, 150), (x0 + 52, 150)]), fill=col + (110,))
    im.alpha_composite(clip_to(rb.filter(ImageFilter.GaussianBlur(2.2 * S)), body))
    ln = new(); lnd = ImageDraw.Draw(ln)                                                                     # facet edges
    for i in range(len(out_pts)):
        a = out_pts[i]
        lnd.line(sc([a, c0]), fill=(255, 255, 255, 150), width=int(0.7 * S))
    lnd.line(sc(body + [body[0]]), fill=RIM, width=int(2.4 * S))
    im.alpha_composite(clip_to(ln, body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for k in range(7):                                                                                       # the spires down its back
        y = 66 + k * 11; h = 7 - k * 0.5
        od.polygon(sc([(cx, y - h), (cx + 3, y), (cx, y + 2), (cx - 3, y)]), fill=GLSL, outline=OL)
        od.line(sc([(cx - 1, y - h + 2), (cx - 1, y)]), fill=RIM, width=int(0.6 * S))
    for s in (-1, 1):                                                                                        # the eyes, small, on top
        x, y = cx + s * 12, 48
        od.ellipse(sc([(x - 3.6, y - 3), (x + 3.6, y + 3)]), fill=OL)
        od.ellipse(sc([(x - 2.6, y - 2.1), (x + 2.6, y + 2.1)]), fill=(60, 110, 160, 255))
        od.ellipse(sc([(x - 1.6, y - 1.6), (x - 0.2, y - 0.4)]), fill=(255, 255, 255, 255))
    out.alpha_composite(glow_of(out, (200, 240, 255, 255), 6, 0.35))
    return out


def lens_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)                                     # colours thrown on the floor
    for k, col in enumerate(SPEC):
        gd.polygon(sc([(30 + k * 10, 116), (40 + k * 10, 116), (52 + k * 6, 72), (48 + k * 6, 72)]), fill=col + (90,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(38, 100), (90, 112)]), radius=3 * S, fill=(36, 32, 34, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(42, 103), (86, 103)]), fill=(70, 64, 66, 255), width=int(1.2 * S))
    d.rectangle(sc([(60, 84), (68, 100)]), fill=(46, 42, 44, 255), outline=OL, width=int(1 * S))
    d.ellipse(sc([(26, 14), (102, 90)]), fill=(40, 38, 42, 255), outline=OL, width=int(1.3 * S))              # the iron ring
    for k in range(10):
        a = k * 2 * math.pi / 10
        x, y = 64 + math.cos(a) * 35, 52 + math.sin(a) * 35
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(120, 112, 110, 255))
    ln = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(ln)
    ld.ellipse(sc([(31, 19), (97, 85)]), fill=(200, 236, 246, 255))
    lm = Image.new('L', im.size, 0); ImageDraw.Draw(lm).ellipse(sc([(31, 19), (97, 85)]), fill=255)
    rb = Image.new('RGBA', im.size, (0, 0, 0, 0)); rd = ImageDraw.Draw(rb)
    for k, col in enumerate(SPEC):
        rd.ellipse(sc([(36 + k * 2.5, 24 + k * 2.5), (92 - k * 2.5, 80 - k * 2.5)]), outline=col + (150,), width=int(2.2 * S))
    rb = rb.filter(ImageFilter.GaussianBlur(1.2 * S)); rb.putalpha(ImageChops.multiply(rb.split()[3], lm))
    ln.alpha_composite(rb)
    ld = ImageDraw.Draw(ln)
    ld.arc(sc([(36, 24), (92, 80)]), 200, 260, fill=(255, 255, 255, 255), width=int(2.4 * S))
    ld.ellipse(sc([(44, 32), (52, 40)]), fill=(255, 255, 255, 230))
    im.alpha_composite(glow_of(ln, (220, 240, 255, 255), 4, 0.5))
    im.alpha_composite(ln)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def glass_sashimi():
    rnd = random.Random(1501)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(14, 30), (118, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 24), (114, 112)]), fill=(28, 26, 30, 255), outline=OL, width=int(1.3 * S))            # the black dish
    d.arc(sc([(12, 26), (112, 108)]), 200, 300, fill=(90, 86, 94, 255), width=int(1.4 * S))
    ice = dnew(); idr = ImageDraw.Draw(ice)                                                                  # shaved ice
    idr.ellipse(sc([(20, 32), (104, 102)]), fill=(232, 244, 250, 255))
    for k in range(260):
        x, y = rnd.uniform(22, 102), rnd.uniform(34, 100)
        idr.point((x * S, y * S), fill=(255, 255, 255, 255))
        if k % 3 == 0: idr.point((x * S + 1, y * S), fill=(200, 222, 236, 255))
    im.alpha_composite(ice)
    g = dnew(); gd = ImageDraw.Draw(g)                                                                       # colours on the ice
    for k, col in enumerate(SPEC):
        gd.polygon(sc([(30 + k * 6, 92), (36 + k * 6, 92), (60 + k * 4, 50), (54 + k * 4, 50)]), fill=col + (90,))
    m = Image.new('L', g.size, 0); ImageDraw.Draw(m).ellipse(sc([(20, 32), (104, 102)]), fill=255)
    g = g.filter(ImageFilter.GaussianBlur(1.5 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    cubes = [(42, 52), (60, 46), (78, 52), (36, 70), (54, 66), (72, 70), (88, 66), (48, 84), (66, 86)]
    for x, y in cubes:                                                                                       # faceted cubes, clear
        s = 7
        top = [(x, y - s), (x + s, y - s * 0.5), (x, y), (x - s, y - s * 0.5)]
        left = [(x - s, y - s * 0.5), (x, y), (x, y + s * 0.9), (x - s, y + s * 0.4)]
        right = [(x, y), (x + s, y - s * 0.5), (x + s, y + s * 0.4), (x, y + s * 0.9)]
        d.polygon(sc(left), fill=(190, 226, 236, 235), outline=OL)
        d.polygon(sc(right), fill=(160, 204, 220, 235), outline=OL)
        d.polygon(sc(top), fill=(236, 250, 252, 245), outline=OL)
        d.line(sc([(x - s * 0.6, y - s * 0.5), (x - s * 0.1, y - s * 0.75)]), fill=(255, 255, 255, 255), width=int(0.7 * S))
        col = SPEC[rnd.randrange(len(SPEC))]
        d.line(sc([(x + s * 0.3, y + 1), (x + s * 0.3, y + s * 0.6)]), fill=col + (255,), width=int(0.8 * S))
    yx, yy = 94, 90                                                                                          # a wedge of yuzu
    d.pieslice(sc([(yx - 10, yy - 10), (yx + 10, yy + 10)]), 200, 340, fill=(250, 214, 60, 255), outline=OL, width=int(0.9 * S))
    d.pieslice(sc([(yx - 7, yy - 7), (yx + 7, yy + 7)]), 205, 335, fill=(255, 240, 150, 255))
    dsave(im, 'SignatureLightcatcher')


def smoked_glass():
    rnd = random.Random(1502)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(14, 36), (120, 108)]), radius=6 * S, fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(10, 30), (116, 102)]), radius=6 * S, fill=(176, 128, 78, 255), outline=OL, width=int(1.3 * S))     # the board
    for k in range(6): d.line(sc([(14, 40 + k * 11), (112, 39 + k * 11)]), fill=(150, 104, 60, 255), width=int(0.7 * S))
    d.line(sc([(14, 33), (112, 33)]), fill=(206, 160, 104, 255), width=int(1.2 * S))
    for k, (x, y) in enumerate(((24, 46), (50, 42), (76, 46))):                                             # the smoky slabs
        sl = [(x, y), (x + 22, y - 2), (x + 24, y + 30), (x + 2, y + 32)]
        d.polygon(sc(sl), fill=(78, 64, 60, 255), outline=OL)
        g = dnew(); gd = ImageDraw.Draw(g)
        gd.polygon(sc([(x + 3, y + 3), (x + 20, y + 1), (x + 21, y + 14), (x + 4, y + 16)]), fill=(150, 136, 130, 160))
        m = Image.new('L', g.size, 0); ImageDraw.Draw(m).polygon(sc(sl), fill=255)
        g = g.filter(ImageFilter.GaussianBlur(3 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
        d = ImageDraw.Draw(im)
        for j in range(4):                                                                                   # grill marks
            d.line(sc([(x + 2 + j * 5.5, y + 2), (x + 8 + j * 5.5, y + 30)]), fill=(26, 20, 20, 255), width=int(1.4 * S))
        d.line(sc([(x + 1, y + 1), (x + 21, y - 1)]), fill=(200, 190, 186, 255), width=int(0.8 * S))
        d.polygon(sc([(x + 9, y + 12), (x + 14, y + 11), (x + 15, y + 18), (x + 10, y + 19)]), fill=(150, 200, 214, 200))   # still clear at the heart
    dx, dy = 36, 90                                                                                          # grated daikon
    d.ellipse(sc([(dx - 9, dy - 6), (dx + 9, dy + 6)]), fill=(246, 246, 240, 255), outline=OL, width=int(0.9 * S))
    for k in range(18):
        x, y = dx + rnd.uniform(-6, 6), dy + rnd.uniform(-4, 3)
        d.point((x * S, y * S), fill=(214, 214, 200, 255))
    px, py = 94, 92                                                                                          # soy
    d.ellipse(sc([(px - 11, py - 7), (px + 11, py + 7)]), fill=(232, 228, 220, 255), outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(px - 8, py - 4.6), (px + 8, py + 4.6)]), fill=(60, 30, 20, 255))
    d.arc(sc([(px - 6, py - 3.5), (px + 6, py + 3.5)]), 200, 280, fill=(150, 90, 60, 255), width=int(0.9 * S))
    wisp = dnew(); wd = ImageDraw.Draw(wisp)                                                                 # smoke
    for k in range(3):
        x0 = 40 + k * 24
        pts = [(x0 + math.sin(t * 0.5 + k) * 4, 40 - t * 3.2) for t in range(10)]
        wd.line(sc(pts), fill=(220, 220, 224, 120), width=int(2.4 * S))
    im.alpha_composite(wisp.filter(ImageFilter.GaussianBlur(1.6 * S)))
    dsave(im, 'SignatureSmokedGlass')


top = ray_top()
save_all('Fish_Pit_Lightcatcher', top.rotate(-90, resample=Image.BICUBIC), top)
lens_trophy().save(os.path.join(T, 'Cesspit', 'PitLightcatcherLens.png'))
glass_sashimi()
smoked_glass()
print('ok')
