# The stratum's new life, XLIX (PitStratumLifeXLIX.cs): the frieze wrasse of the drowned hall (a slim blue cleaner
# wrasse with a black stripe and a mosaic down its back), the catalogue blenny of the drowned library (stubby, brown,
# big-eyed, with feathered eyebrows), the glass comb of the glass garden (a clear comb jelly with eight comb rows
# running with rainbows), and the bell drum of the field of bells (a big humped silver drum fish with a chin barbel).
#   python art_stratumlife49.py <OpenSeas Textures>
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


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


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))



def fpoly(base, tip): return list(base) + list(tip)   # a fin: along its base, then back along its edge


def side_fish(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.14):
    """A fish side view, head to the right: fins under the body, the body shaded dark on the back and pale below."""
    im = new()
    top, bot = nosed(spine, ws, nose)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=finc)
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(10 * S)); sd.line(sc(bot), fill=belly, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return im, top, bot, body


def fin_rays(d, base, tip_pts, col):
    for (a, b) in zip(base, tip_pts):
        d.line(sc([a, b]), fill=col, width=max(1, int(0.5 * S)))


# ---------------- the frieze wrasse
WB, WBL, WBD, STRIPE = (60, 130, 230, 255), (150, 205, 255, 255), (30, 70, 160, 255), (14, 16, 30, 255)
MOS = [(200, 150, 90, 255), (220, 196, 140, 255), (170, 90, 60, 255), (240, 232, 210, 255)]


def wrasse_side():
    rnd = random.Random(4901)
    spine = [(40 + t * 5.4, 112) for t in range(30)]
    ws = [10, 16, 26, 34, 38, 36, 28]
    top, bot, _ = side_body(spine, ws)
    fins = [fpoly(spline([(70, 108), (110, 102), (160, 102)], 6), [(160, 92), (140, 84), (100, 84), (72, 94)]),        # the long low dorsal
            fpoly([(70, 116), (130, 120)], [(126, 134), (90, 136), (72, 130)]),                                            # the anal
            [(50, 112), (22, 92), (12, 94), (26, 112), (12, 130), (22, 132)],                                             # the tail, a shallow fork
            [(150, 122), (140, 138), (134, 134), (140, 120)]]                                                                         # the pelvic
    im, top, bot, body = side_fish(spine, ws, WB, WBD, WBL, fins, (110, 170, 245, 230))
    d = ImageDraw.Draw(im)
    # the mosaic down the back: little square tesserae in the hall's colours, in rows
    m = new(); md = ImageDraw.Draw(m)
    for row in range(4):
        y = 94 + row * 3.6
        for x in range(56 + row * 2, 176, 4):
            md.rectangle(sc([(x, y), (x + 3, y + 3)]), fill=rnd.choice(MOS))
    im.alpha_composite(clip_to(m, body))
    # the black stripe snout to tail
    st = new(); ImageDraw.Draw(st).polygon(sc([(40, 111), (120, 109), (196, 110), (200, 113), (120, 116), (40, 116)]), fill=STRIPE)
    im.alpha_composite(clip_to(st, body))
    d = ImageDraw.Draw(im)
    d.line(sc([(44, 112), (18, 112)]), fill=STRIPE, width=int(2 * S))     # the stripe runs out into the tail
    fin_rays(d, [(80 + k * 10, 100) for k in range(8)], [(80 + k * 10, 87) for k in range(8)], WBD)
    # the pectoral, small and clear, with a dark base
    d.polygon(sc([(170, 116), (152, 108), (150, 124)]), fill=(150, 200, 255, 200), outline=OL)
    eye(d, 186, 108, 3.2, iris=(30, 20, 60, 255))
    d.line(sc([(201, 112), (196, 114)]), fill=OL, width=int(1 * S))   # the little pointed mouth
    return im


def wrasse_top(rnd):
    L = 150
    fins = [[(112 - 4, 112 + L / 2 - 6), (90, 112 + L / 2 + 16), (112, 112 + L / 2 + 6), (134, 112 + L / 2 + 16), (116, 112 + L / 2 - 6)],
            [(104, 82), (82, 100), (100, 98)], [(120, 82), (142, 100), (124, 98)]]
    im = top_fish(L, [8, 16, 20, 18, 12, 6], WB, (110, 170, 245, 255), fins, rnd, eyes=[(103, 52, 2.6), (121, 52, 2.6)], eyecol=(30, 20, 60, 255))
    d = ImageDraw.Draw(im)
    for y in range(58, 170, 4):                                            # the mosaic down the middle of the back
        w = 4 if y < 150 else 2
        for x in range(112 - w, 112 + w, 4):
            d.rectangle(sc([(x, y), (x + 3, y + 3)]), fill=rnd.choice(MOS))
    for s in (-1, 1):                                                      # the stripe along each flank
        d.line(sc([(112 + s * 7, 50), (112 + s * 9, 110), (112 + s * 4, 180)]), fill=STRIPE, width=int(1.6 * S))
    return im


# ---------------- the catalogue blenny
BL, BLL, BLD = (140, 104, 66, 255), (206, 176, 128, 255), (70, 48, 30, 255)


def cirri(d, x, y, h, col):
    # the feathered eyebrow: a little branching tuft
    for a in (-0.5, 0, 0.5):
        ex, ey = x + math.sin(a) * h * 0.4, y - h
        d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(1.6 * S)); d.line(sc([(x, y), (ex, ey)]), fill=col, width=int(0.9 * S))
        for k in (0.45, 0.75):
            mx, my = x + (ex - x) * k, y + (ey - y) * k
            d.line(sc([(mx, my), (mx - 2.2, my - 1.4)]), fill=col, width=max(1, int(0.6 * S)))
            d.line(sc([(mx, my), (mx + 2.2, my - 1.4)]), fill=col, width=max(1, int(0.6 * S)))


def blenny_side():
    rnd = random.Random(4902)
    spine = [(36 + t * 5.2, 116 + (2 if t > 24 else 0) * 0) for t in range(30)]
    ws = [14, 20, 26, 32, 38, 42, 40]
    fins = [fpoly(spline([(50, 110), (110, 104), (176, 100)], 6), [(172, 90), (150, 82), (120, 84), (90, 84), (60, 92)]),     # the long dorsal down the whole back
            fpoly([(50, 122), (140, 128)], [(138, 140), (100, 141), (58, 134)]),                                             # the anal
            blob(30, 116, 14, 13),                                                                                          # the round tail
            [(164, 128), (156, 150), (150, 146), (152, 128)]]                                                               # the pelvic, a little prop
    im, top, bot, body = side_fish(spine, ws, BL, BLD, BLL, fins, (176, 140, 96, 235), nose=0.3)
    mottle(im, body, rnd, 30, [(90, 60, 36, 160), (200, 170, 120, 140), (60, 40, 24, 150)], 2, 5)
    d = ImageDraw.Draw(im)
    fin_rays(d, [(64 + k * 12, 100) for k in range(9)], [(64 + k * 12, 86) for k in range(9)], BLD)
    for k in range(6):                                                     # dark saddles on the dorsal
        x = 70 + k * 18
        d.ellipse(sc([(x - 3, 86), (x + 3, 93)]), fill=(80, 50, 30, 200))
    d.polygon(sc([(176, 122), (150, 112), (146, 138)]), fill=(196, 160, 110, 230), outline=OL)   # the fan of a pectoral
    fin_rays(d, [(172, 122)] * 5, [(150, 114 + k * 5) for k in range(5)], BLD)
    eye(d, 184, 100, 5.4, iris=(30, 24, 18, 255))                         # the big eye high on the head
    cirri(d, 182, 96, 14, (220, 120, 80, 255))
    d.arc(sc([(186, 116), (200, 126)]), 90, 200, fill=OL, width=int(1.2 * S))   # the mouth, a thick-lipped smile
    return im


def blenny_top(rnd):
    L = 140
    fins = [blob(112, 112 + L / 2 + 4, 12, 10),
            [(100, 74), (68, 96), (74, 108), (100, 92)], [(124, 74), (156, 96), (150, 108), (124, 92)]]
    im = top_fish(L, [22, 26, 22, 16, 12, 8], BL, (176, 140, 96, 255), fins, rnd, eyes=[(102, 52, 4.2), (122, 52, 4.2)], eyecol=(30, 24, 18, 255))
    d = ImageDraw.Draw(im)
    for y in range(66, 176, 10):                                           # saddles across the back
        d.ellipse(sc([(106, y), (118, y + 6)]), fill=(80, 50, 30, 220))
    cirri(d, 100, 48, 9, (220, 120, 80, 255)); cirri(d, 124, 48, 9, (220, 120, 80, 255))
    return im


# ---------------- the glass comb
def rainbow_row(im, pts, phase):
    g = new(); gd = ImageDraw.Draw(g)
    for i, (x, y) in enumerate(pts):
        c = hue(phase + i * 0.06, 255, 0.85, 1.0)
        gd.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=c)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.4 * S)))
    im.alpha_composite(g)


def comb_side():
    im = new()
    body = blob(112, 112, 62, 40, 120, wob=lambda a: 1.0 + 0.06 * math.cos(2 * a))
    b = new(); bd = ImageDraw.Draw(b)
    bd.polygon(sc(body), fill=(200, 230, 245, 110))
    im.alpha_composite(b)
    o = new(); ImageDraw.Draw(o).line(sc(body + [body[0]]), fill=(120, 170, 200, 230), width=int(1.4 * S))
    im.alpha_composite(o)
    d = ImageDraw.Draw(im)
    # the gut down the middle, faintly pink, and the mouth at the right end
    d.line(sc([(70, 112), (172, 112)]), fill=(240, 180, 200, 140), width=int(5 * S))
    d.ellipse(sc([(170, 106), (178, 118)]), fill=(240, 180, 200, 200), outline=(150, 90, 120, 255))
    # the statocyst, the balance-organ, at the far end
    d.ellipse(sc([(48, 109), (54, 115)]), fill=(255, 250, 220, 255), outline=(150, 140, 100, 255))
    # four of the eight comb rows show, running end to end, with the rainbows travelling down them
    for k, off in enumerate((-30, -12, 12, 30)):
        pts = []
        for t in range(22):
            x = 60 + t * 5.4
            y = 112 + off * math.sin(math.pi * (x - 50) / 124)
            pts.append((x, y))
        d.line(sc(pts), fill=(170, 210, 230, 200), width=int(1 * S))
        rainbow_row(im, pts[1:-1], k * 0.18)
    # the two long trailing tentacles with their side-threads
    for s in (-1, 1):
        p = spline([(64, 112 + s * 14), (36, 112 + s * 30), (18, 112 + s * 20), (6, 112 + s * 36)], 8)
        d.line(sc(p), fill=(220, 200, 230, 220), width=int(1 * S))
        for q in p[4::4]:
            d.line(sc([q, (q[0] - 3, q[1] + s * 5)]), fill=(220, 200, 230, 180), width=max(1, int(0.5 * S)))
    return im


def comb_top(rnd):
    im = new()
    body = blob(112, 112, 46, 44, 120)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=(200, 230, 245, 110))
    im.alpha_composite(b)
    d = ImageDraw.Draw(im)
    d.line(sc(body + [body[0]]), fill=(120, 170, 200, 230), width=int(1.4 * S))
    d.ellipse(sc([(102, 104), (122, 120)]), fill=(240, 180, 200, 150), outline=(150, 90, 120, 255))     # the mouth seen end on
    for k in range(8):                                                     # all eight comb rows, from the pole outwards
        a = 2 * math.pi * k / 8 + 0.2
        pts = [(112 + math.cos(a) * r, 112 + math.sin(a) * r * 0.96) for r in range(16, 44, 3)]
        d.line(sc(pts), fill=(170, 210, 230, 200), width=int(1 * S))
        rainbow_row(im, pts, k * 0.125)
    return im


# ---------------- the bell drum
DR, DRL, DRD = (176, 184, 194, 255), (232, 236, 240, 255), (84, 92, 108, 255)


def drum_side():
    rnd = random.Random(4904)
    spine = [(30 + t * 5.6, 116 - 10 * math.sin(math.pi * t / 29) ** 1.5) for t in range(30)]
    ws = [16, 28, 46, 60, 64, 58, 44]
    fins = [[(96, 82), (100, 54), (108, 52), (116, 56), (124, 60), (134, 72), (138, 82)],          # the spiny first dorsal, tall
            fpoly(spline([(62, 92), (78, 88), (94, 86)], 6), [(94, 74), (80, 72), (64, 80)]),       # the soft second dorsal
            [(36, 104), (12, 92), (6, 116), (12, 140), (36, 128)],                                 # the square tail
            [(80, 130), (60, 154), (54, 150), (60, 128)],                                          # the anal, with its spine
            [(152, 134), (140, 162), (134, 158), (140, 132)]]                                      # the pelvic
    im, top, bot, body = side_fish(spine, ws, DR, DRD, DRL, fins, (150, 160, 176, 235), blur=8)
    d = ImageDraw.Draw(im)
    for k in range(8):                                                     # the spines of the first dorsal
        x = 100 + k * 4.6
        d.line(sc([(x, 84), (x + 1, 56 + abs(k - 2) * 3)]), fill=DRD, width=max(1, int(0.7 * S)))
    for k in range(5):                                                     # faint dark bars
        x = 70 + k * 22
        st = new(); ImageDraw.Draw(st).polygon(sc([(x, 70), (x + 8, 70), (x + 4, 150), (x - 4, 150)]), fill=(70, 78, 92, 70))
        im.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(2 * S)), body))
    sp = new(); spd = ImageDraw.Draw(sp)                                   # a silver sheen of scales
    for k in range(160):
        x, y = rnd.uniform(40, 186), rnd.uniform(70, 150)
        spd.arc(sc([(x - 2.4, y - 2), (x + 2.4, y + 2)]), 200, 340, fill=(250, 252, 255, 120), width=max(1, int(0.5 * S)))
    im.alpha_composite(clip_to(sp, body))
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(40, 112), (100, 92), (170, 100)], 8)), fill=(110, 118, 132, 255), width=int(1 * S))   # the lateral line, arched with the back
    d.polygon(sc([(164, 118), (138, 110), (140, 132)]), fill=(196, 204, 214, 230), outline=OL)                  # the pectoral
    d.arc(sc([(166, 96), (190, 138)]), 290, 70, fill=DRD, width=int(1.2 * S))                                  # the gill cover
    eye(d, 184, 104, 3.6, iris=(30, 30, 40, 255))
    d.line(sc([(196, 128), (200, 136), (198, 142)]), fill=OL, width=int(1.6 * S))                               # the chin barbel
    d.line(sc([(196, 128), (200, 136), (198, 142)]), fill=(230, 220, 200, 255), width=int(0.8 * S))
    d.line(sc([(200, 122), (192, 126)]), fill=OL, width=int(1.2 * S))                                           # the low mouth
    return im


def drum_top(rnd):
    L = 170
    fins = [[(104, 112 + L / 2 - 6), (94, 112 + L / 2 + 14), (130, 112 + L / 2 + 14), (120, 112 + L / 2 - 6)],
            [(96, 70), (64, 96), (70, 104), (98, 86)], [(128, 70), (160, 96), (154, 104), (126, 86)]]
    im = top_fish(L, [24, 40, 44, 36, 22, 10], DR, (150, 160, 176, 255), fins, rnd, eyes=[(100, 46, 3.0), (124, 46, 3.0)], eyecol=(30, 30, 40, 255))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 60), (112, 170)]), fill=DRD, width=int(1.6 * S))      # the dorsal fins seen edge on down the back
    for k in range(9): d.line(sc([(109, 64 + k * 4), (115, 64 + k * 4)]), fill=DRD, width=max(1, int(0.6 * S)))
    return im


r = random.Random(4900)
save_all('Fish_Pit_FriezeWrasse', wrasse_side(), wrasse_top(r))
save_all('Fish_Pit_CatalogueBlenny', blenny_side(), blenny_top(r))
save_all('Fish_Pit_GlassComb', comb_side(), comb_top(r))
save_all('Fish_Pit_BellDrum', drum_side(), drum_top(r))
print('ok')
