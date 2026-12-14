# THE SHROUD (PitShroud.cs): the jellyfish bloom's leviathan, a phantom jelly the size of a chapel: a dark wine-red
# bell, lit a little from inside, with radial canals and a scalloped rim, and four broad curtain arms trailing; its
# statolith (a faceted crystal on a black stone), and its two dishes, phantom jelly salad and curtain noodles.
#   python art_shroud.py <OpenSeas Textures>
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



# ---- the Shroud
BL, BLD, BLE, ARM, ARMD = (128, 34, 46, 235), (74, 16, 26, 255), (220, 120, 130, 200), (110, 24, 36, 215), (60, 10, 20, 230)


def ribbon_arm(lay, pts, w0, w1, rnd, frill=True):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        wob = 1.0 + 0.25 * math.sin(i * 0.9 + rnd.uniform(0, 0.2))
        top.append((pts[i][0] - nx * w * wob, pts[i][1] - ny * w * wob)); bot.append((pts[i][0] + nx * w / wob, pts[i][1] + ny * w / wob))
    d = ImageDraw.Draw(lay)
    d.polygon(sc(top + bot[::-1]), fill=ARM)
    if frill:
        for e in (top, bot):
            for i in range(1, n - 1, 2):
                x, y = e[i]
                d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(170, 50, 66, 230))
    d.line(sc(pts), fill=ARMD, width=int(1.6 * S))
    for e in (top, bot):
        d.line(sc(e), fill=(176, 64, 80, 200), width=int(0.9 * S))      # the frilled edge, catching the light


def canals(lay, cx, cy, rx, ry, n, a0, a1, col):
    d = ImageDraw.Draw(lay)
    for k in range(n):
        a = math.radians(a0 + (a1 - a0) * k / max(1, n - 1))
        pts = [(cx + math.cos(a) * rx * t, cy + math.sin(a) * ry * t) for t in (0.15, 0.5, 0.95)]
        d.line(sc(pts), fill=col, width=int(1.0 * S))


def shroud_side():
    im = new()
    rnd = random.Random(5281)
    arms = new()
    for k, (yo, amp, ph) in enumerate(((-26, 10, 0.0), (-9, 12, 1.4), (9, 12, 2.6), (26, 10, 3.9))):     # the four curtains, trailing
        pts = [(150 - t * 7.2, 112 + yo * (0.4 + t / 34.0) + amp * math.sin(t * 0.45 + ph)) for t in range(20)]
        ribbon_arm(arms, pts, 26, 12, rnd, frill=False)
    im.alpha_composite(outlined(arms, 0.8))
    # the bell, its dome to the right
    bell = blob(170, 112, 46, 58)
    bell = [(x, y) for x, y in bell if x >= 148] + [(148, 54 + 116 * k / 20.0) for k in range(20, -1, -1)]
    b = new(); bd = ImageDraw.Draw(b)
    bd.polygon(sc(spline([(146, 52), (176, 56), (206, 76), (216, 112), (206, 148), (176, 168), (146, 172), (152, 142), (148, 112), (152, 82), (146, 52)], 8)), fill=BL)
    body = spline([(146, 52), (176, 56), (206, 76), (216, 112), (206, 148), (176, 168), (146, 172), (152, 142), (148, 112), (152, 82), (146, 52)], 8)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(160, 80), (204, 144)]), fill=(200, 90, 100, 150))                                        # lit a little from inside
    gd.ellipse(sc([(184, 70), (206, 100)]), fill=(255, 190, 200, 120))
    b.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    cn = new(); canals(cn, 146, 112, 70, 62, 9, -70, 70, (70, 14, 24, 200))
    b.alpha_composite(clip_to(cn.filter(ImageFilter.GaussianBlur(0.4 * S)), body))
    rim = new(); rd = ImageDraw.Draw(rim)
    for k in range(14):                                                                                    # the scalloped rim
        y = 56 + k * 8.4
        rd.ellipse(sc([(144, y - 2.6), (151, y + 2.6)]), fill=BLE)
    b.alpha_composite(rim)
    im.alpha_composite(outlined(b, 1.0))
    od = ImageDraw.Draw(im)
    od.arc(sc([(170, 70), (214, 154)]), 300, 60, fill=(255, 210, 214, 160), width=int(1.4 * S))            # the shine on the dome
    return im


def shroud_top():
    im = new()
    rnd = random.Random(5282)
    arms = new()
    for k, (xo, ph) in enumerate(((-24, 0.0), (-8, 1.3), (8, 2.5), (24, 3.7))):
        pts = [(112 + xo * (0.5 + t / 30.0) + 9 * math.sin(t * 0.5 + ph), 120 + t * 5.0) for t in range(19)]
        ribbon_arm(arms, pts, 20, 10, rnd, frill=False)
    im.alpha_composite(outlined(arms, 0.8))
    b = new(); bd = ImageDraw.Draw(b)
    body = blob(112, 92, 64, 64)
    bd.polygon(sc(body), fill=BL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(80, 60), (144, 124)]), fill=(200, 90, 100, 150))
    gd.ellipse(sc([(92, 62), (118, 86)]), fill=(255, 190, 200, 130))
    b.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    cn = new(); canals(cn, 112, 92, 62, 62, 24, 0, 345, (70, 14, 24, 190))
    b.alpha_composite(clip_to(cn.filter(ImageFilter.GaussianBlur(0.4 * S)), body))
    rim = new(); rd = ImageDraw.Draw(rim)
    for k in range(32):
        a = k * 2 * math.pi / 32
        x, y = 112 + math.cos(a) * 62, 92 + math.sin(a) * 62
        rd.ellipse(sc([(x - 2.8, y - 2.8), (x + 2.8, y + 2.8)]), fill=BLE)
    b.alpha_composite(rim)
    d = ImageDraw.Draw(b)
    d.ellipse(sc([(100, 80), (124, 104)]), fill=(90, 20, 30, 230))                                         # the stomach at the centre
    im.alpha_composite(outlined(b, 1.0))
    return im


def statolith():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(18, 102), (110, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(64, 100, 40, 13)), fill=(46, 40, 44, 255), outline=OL)                                # a black stone
    d.arc(sc([(30, 90), (98, 108)]), 200, 340, fill=(90, 84, 90, 255), width=int(1 * S))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(22, 16), (106, 100)]), fill=(255, 110, 130, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(7 * S)))
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    cx, cy = 64, 56
    outer = [(cx, 16), (cx + 24, 30), (cx + 30, 58), (cx + 20, 88), (cx, 96), (cx - 20, 88), (cx - 30, 58), (cx - 24, 30)]
    ld.polygon(sc(outer), fill=(236, 214, 220, 220))
    facets = [((cx, 16), (cx + 24, 30), (cx, 48)), ((cx + 24, 30), (cx + 30, 58), (cx, 48)), ((cx + 30, 58), (cx + 20, 88), (cx, 48)),
              ((cx + 20, 88), (cx, 96), (cx, 48)), ((cx, 96), (cx - 20, 88), (cx, 48)), ((cx - 20, 88), (cx - 30, 58), (cx, 48)),
              ((cx - 30, 58), (cx - 24, 30), (cx, 48)), ((cx - 24, 30), (cx, 16), (cx, 48))]
    shades = [(255, 240, 244, 200), (230, 170, 186, 190), (200, 120, 140, 190), (170, 80, 100, 200), (190, 100, 120, 200), (220, 150, 166, 190), (250, 220, 228, 200), (255, 250, 252, 210)]
    for f, c in zip(facets, shades): ld.polygon(sc(list(f)), fill=c)
    for f in facets: ld.line(sc([f[0], f[1], f[2], f[0]]), fill=(150, 70, 90, 200), width=int(0.6 * S))
    ld.polygon(sc([(cx - 10, 24), (cx - 2, 20), (cx - 14, 44)]), fill=(255, 255, 255, 220))
    lay = outlined(lay, 1.1)
    im.alpha_composite(lay)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def ribbons(d, rnd, cx, cy, rx, ry, n, cols, w=3.2):
    for k in range(n):
        x, y = cx + rnd.uniform(-rx, rx), cy + rnd.uniform(-ry, ry)
        a = rnd.uniform(0, math.pi); L = rnd.uniform(10, 22)
        pts = [(x + math.cos(a) * L * (t / 6.0 - 0.5) + math.sin(t * 1.3 + k) * 2, y + math.sin(a) * L * (t / 6.0 - 0.5) + math.cos(t * 1.1 + k) * 2) for t in range(7)]
        c = rnd.choice(cols)
        d.line(sc(pts), fill=OL, width=int((w + 1.0) * S))
        d.line(sc(pts), fill=c, width=int(w * S))
        d.line(sc(pts[1:4]), fill=tuple(min(255, v + 70) for v in c[:3]) + (200,), width=int(0.8 * S))


def jelly_salad():
    rnd = random.Random(5283)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 28), (120, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 24), (120, 112)]), fill=(34, 34, 40, 255), outline=OL, width=int(1.3 * S))           # a dark plate
    d.ellipse(sc([(14, 30), (114, 106)]), fill=(46, 46, 54, 255))
    for k in range(18):                                                                                     # cucumber shreds under
        x, y = rnd.uniform(30, 98), rnd.uniform(44, 92)
        a = rnd.uniform(0, math.pi)
        d.line(sc([(x, y), (x + math.cos(a) * 10, y + math.sin(a) * 6)]), fill=(120, 190, 100, 255), width=int(1.6 * S))
    ribbons(d, rnd, 64, 66, 26, 16, 22, [(196, 110, 90, 255), (170, 80, 70, 255), (214, 140, 110, 255)])
    for k in range(40):                                                                                     # sesame
        x, y = rnd.uniform(36, 92), rnd.uniform(48, 88)
        d.ellipse(sc([(x - 1, y - 0.6), (x + 1, y + 0.6)]), fill=(246, 236, 210, 255))
    for k in range(10):                                                                                     # black vinegar and chilli oil
        x, y = rnd.uniform(26, 102), rnd.uniform(40, 96)
        d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=rnd.choice([(30, 16, 12, 220), (220, 70, 30, 220)]))
    d.ellipse(sc([(92, 36), (104, 46)]), fill=(240, 200, 80, 255), outline=OL, width=int(0.6 * S))           # a twist of mustard
    dsave(im, 'SignatureShroud')


def curtain_noodles():
    rnd = random.Random(5284)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 26), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 20), (120, 116)]), fill=(214, 206, 196, 255), outline=OL, width=int(1.4 * S))        # a deep bowl
    d.ellipse(sc([(16, 28), (112, 108)]), fill=(176, 50, 30, 255))                                          # the chilli broth
    br = dnew(); brd = ImageDraw.Draw(br)
    brd.ellipse(sc([(24, 36), (80, 80)]), fill=(230, 110, 60, 140))
    im.alpha_composite(br.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                                      # long ribbon noodles, looping
        y = 46 + k * 6.5
        pts = [(26 + t * 8, y + 4 * math.sin(t * 0.8 + k)) for t in range(11)]
        pts = [(x, yy) for x, yy in pts if ((x - 64) / 46) ** 2 + ((yy - 68) / 38) ** 2 < 1]
        if len(pts) < 2: continue
        d.line(sc(pts), fill=(70, 14, 20, 255), width=int(4.2 * S))
        d.line(sc(pts), fill=(150, 40, 54, 255), width=int(3 * S))
        d.line(sc(pts), fill=(210, 110, 120, 200), width=int(0.8 * S))
    for k in range(30):                                                                                     # chilli oil beads
        x, y = rnd.uniform(24, 104), rnd.uniform(36, 100)
        if ((x - 64) / 46) ** 2 + ((y - 68) / 38) ** 2 < 1:
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(250, 140, 50, 230))
    for k in range(12):                                                                                     # scallion rings
        x, y = rnd.uniform(34, 94), rnd.uniform(44, 92)
        d.ellipse(sc([(x - 2.6, y - 2.2), (x + 2.6, y + 2.2)]), outline=(110, 180, 70, 255), width=int(1.2 * S))
    d.polygon(sc([(96, 30), (124, 10), (126, 14), (100, 36)]), fill=(236, 230, 220, 255), outline=OL)        # a spoon
    d.ellipse(sc([(84, 28), (102, 44)]), fill=(236, 230, 220, 255), outline=OL)
    dsave(im, 'SignatureShroudNoodles')


save_all('Fish_Pit_Shroud', shroud_side(), shroud_top())
statolith().save(os.path.join(T, 'Cesspit', 'PitShroudStatolith.png'))
jelly_salad()
curtain_noodles()
print('ok')
