# Redraw: the quillfish of the drowned library (Fish_Pit_Quillfish). It was a plain blue needlefish with a yellow beak.
# Now it is a fountain pen of a fish: a long body of black lacquer with a deep blue sheen and two gold bands round it,
# like a pen's barrel and its cap ring; a beak that is a gold split nib, with its breather hole and slit, a drop of ink
# at the tip; a dorsal fin that is a white quill feather, vane and barbs; a forked tail like a quill's cut end; ink
# freckles along the flank.
#   python art_redraw_quillfish.py <OpenSeas Textures>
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





def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


INK, INKL, INKD = (24, 28, 44, 255), (70, 90, 150, 255), (8, 10, 18, 255)
GOLD, GOLDL, GOLDD = (214, 170, 70, 255), (250, 226, 140, 255), (140, 100, 30, 255)


def feather(d, base, tip, width, rnd):
    # a quill feather: a white vane either side of a shaft, the barbs combed back, one or two split
    bx, by = base; tx, ty = tip
    L = math.hypot(tx - bx, ty - by); a = math.atan2(ty - by, tx - bx)
    nx, ny = -math.sin(a), math.cos(a)
    up, dn = [], []
    for k in range(21):
        t = k / 20
        w = width * math.sin(math.pi * min(1, t * 1.1)) ** 0.7
        x, y = bx + (tx - bx) * t, by + (ty - by) * t
        up.append((x + nx * w, y + ny * w)); dn.append((x - nx * w * 0.55, y - ny * w * 0.55))
    d.polygon(sc(up + dn[::-1]), fill=(240, 240, 232, 255), outline=OL)
    for k in range(2, 20):
        t = k / 20
        x, y = bx + (tx - bx) * t, by + (ty - by) * t
        ux, uy = up[k]
        d.line(sc([(x, y), (ux - math.cos(a) * 4, uy - math.sin(a) * 4)]), fill=(196, 196, 190, 255), width=max(1, int(0.6 * S)))
    for k in (7, 13):
        ux, uy = up[k]
        d.line(sc([(ux, uy), (ux - nx * 3 - math.cos(a) * 2, uy - ny * 3)]), fill=(40, 60, 80, 255), width=int(1.4 * S))   # a split in the vane
    d.line(sc([base, tip]), fill=(210, 200, 170, 255), width=int(1.4 * S))


def quill_side():
    im = new(); rnd = random.Random(3141)
    spine = spline([(176, 112), (150, 110), (110, 110), (70, 112), (38, 114)], 8)
    top, bot = nosed(spine, [20, 24, 22, 16, 8], 0.08)
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(42, 114), (10, 96), (22, 114), (10, 132)]), fill=INK)                                      # the forked tail, a quill's cut end
    fd.polygon(sc(spline([(96, 120), (80, 132), (66, 128), (76, 118)], 6)), fill=INK)                         # anal fin
    fd.polygon(sc(spline([(150, 118), (140, 132), (130, 128), (140, 116)], 6)), fill=INK)                     # pectoral
    im.alpha_composite(outlined(fl, 0.9))
    fe = new(); fed = ImageDraw.Draw(fe)
    feather(fed, (118, 102), (50, 70), 9, rnd)                                                                # the quill dorsal, swept back
    im.alpha_composite(outlined(fe, 0.6))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=INK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y + 4) for x, y in top]), fill=INKL, width=int(3 * S))                                     # the lacquer's sheen
    gd.line(sc([(x, y + 3) for x, y in top][4:-8]), fill=(200, 214, 255, 255), width=int(1 * S))
    gd.line(sc(bot), fill=INKD, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    bd = new(); bdd = ImageDraw.Draw(bd)
    for x in (128, 72):                                                                                     # the gold bands
        bdd.rectangle(sc([(x - 2.4, 90), (x + 2.4, 140)]), fill=GOLD)
        bdd.line(sc([(x - 1.4, 90), (x - 1.4, 140)]), fill=GOLDL, width=int(0.9 * S))
    im.alpha_composite(clip_to(bd, body))
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(18):                                                                                     # ink freckles
        x, y = rnd.uniform(48, 160), rnd.uniform(108, 122)
        r = rnd.uniform(0.6, 1.4)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(60, 80, 160, 200))
    im.alpha_composite(clip_to(sp, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the beak: a gold split nib, its shoulders, breather hole and slit, a drop of ink at the tip
    nib = [(172, 104), (196, 106), (216, 111), (196, 116), (172, 120)]
    od.polygon(sc(nib), fill=GOLD, outline=OL)
    od.line(sc([(174, 107), (200, 108), (214, 111)]), fill=GOLDL, width=int(1 * S))
    od.line(sc([(178, 118), (200, 115)]), fill=GOLDD, width=int(1 * S))
    od.ellipse(sc([(188, 110), (192, 113.5)]), fill=OL)
    od.line(sc([(192, 111.7), (216, 111)]), fill=OL, width=int(0.8 * S))
    for k in range(3): od.arc(sc([(176 + k * 4, 106), (186 + k * 4, 118)]), 300, 60, fill=GOLDD, width=int(0.6 * S))   # the engraving
    od.ellipse(sc([(214, 111), (220, 118)]), fill=(40, 60, 150, 255), outline=OL)
    od.ellipse(sc([(215.5, 112), (217, 114)]), fill=(180, 200, 255, 255))
    eye(od, 166, 108, 3.6, iris=(30, 40, 90, 255))
    return out


def quill_top(rnd):
    im = new()
    cx = 112
    spine = [(cx, 26 + t * 5.6) for t in range(31)]
    top, bot = nosed(spine, [14, 18, 16, 12, 6], 0.08)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for s in (-1, 1): fd.polygon(sc(spline([(cx + s * 7, 70), (cx + s * 20, 84), (cx + s * 16, 90), (cx + s * 6, 80)], 6)), fill=INK)
    fd.polygon(sc([(cx, 190), (cx - 16, 214), (cx, 204), (cx + 16, 214)]), fill=INK)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=INK)
    g = new(); gd = ImageDraw.Draw(g); gd.line(sc([(cx - 2, 30), (cx - 2, 186)]), fill=INKL, width=int(3 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    bd = new(); bdd = ImageDraw.Draw(bd)
    for y in (70, 140): bdd.rectangle(sc([(cx - 14, y - 2.4), (cx + 14, y + 2.4)]), fill=GOLD)
    im.alpha_composite(clip_to(bd, body))
    fe = new(); feather(ImageDraw.Draw(fe), (cx, 100), (cx + 6, 168), 8, rnd)
    im.alpha_composite(outlined(fe, 0.6))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(cx - 6, 30), (cx, 4), (cx + 6, 30)]), fill=GOLD, outline=OL)                            # the nib
    od.line(sc([(cx, 6), (cx, 22)]), fill=OL, width=int(0.8 * S)); od.ellipse(sc([(cx - 1.6, 20), (cx + 1.6, 24)]), fill=OL)
    for s in (-1, 1): eye(od, cx + s * 6, 36, 2.6, iris=(30, 40, 90, 255))
    return out


save_all('Fish_Pit_Quillfish', quill_side(), quill_top(random.Random(3142)))
print('ok')
