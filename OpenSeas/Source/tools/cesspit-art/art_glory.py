# The Glory (PitGlory.cs), the prism caves' leviathan: a comb jelly as big as a chapel, clear as crystal, a bell of a body
# with a mouth across one end, eight rows of comb plates down its sides running with every colour, and two long sticky
# tentacles trailing; its comb row (OS_PitGloryComb, a curved strip of glassy paddles on a driftwood stand), and its two
# dishes, glory tokoroten (clear cold noodles in a dark bowl, mustard, nori) and glory nikogori (cubes of clear amber
# jelly with the flesh set in them, yuzu peel).
#   python art_glory.py <OpenSeas Textures>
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




def clip_im(layer, shape):
    layer.putalpha(ImageChops.multiply(layer.split()[3], shape.split()[3]))
    return layer


def soft(im, layer, blur, gain=1.0):
    im.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur * S)))



CLEAR = (190, 236, 252, 150)
EDGE = (120, 170, 200, 255)


def egg(cx, cy, L, H, n=120, blunt=0.18):
    # a comb jelly's bell lying along x, mouth end (right) a little broader and flattened
    pts = []
    for i in range(n):
        t = i * 2 * math.pi / n
        x = math.cos(t); y = math.sin(t)
        w = 1.0 + blunt * x
        pts.append((cx + x * L, cy + y * H * w))
    return pts


def comb_row(im, pts, rnd, k0, size=3.2, step=2):
    # a row of little comb plates along pts, each a short bar across the row, every colour in turn
    d = ImageDraw.Draw(im)
    for i in range(1, len(pts) - 1, step):
        x, y = pts[i]; px, py = pts[i - 1]; nx, ny = pts[i + 1]
        a = math.atan2(ny - py, nx - px) + math.pi / 2
        c = hue(k0 + i * 0.035, 255, 0.7, 1.0)
        dx, dy = math.cos(a) * size, math.sin(a) * size
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=OL, width=int(2.4 * S))
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=c, width=int(1.4 * S))
    gl = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(gl)
    for i in range(1, len(pts) - 1, step):
        x, y = pts[i]
        gd.ellipse(sc([(x - 4.5, y - 4.5), (x + 4.5, y + 4.5)]), fill=hue(k0 + i * 0.035, 170, 0.65, 1.0))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2 * S)))


def tentacle(d, pts, col, fil):
    d.line(sc(pts), fill=OL, width=int(2.6 * S))
    d.line(sc(pts), fill=col, width=int(1.3 * S))
    for i in range(2, len(pts) - 1, 2):                                   # the side filaments, sticky
        x, y = pts[i]; px, py = pts[i - 1]
        a = math.atan2(y - py, x - px)
        for side in (-1, 1):
            q = (x + math.cos(a + side * 1.2) * 5, y + math.sin(a + side * 1.2) * 5)
            d.line(sc([(x, y), q]), fill=fil, width=max(1, int(0.7 * S)))


def glory_side(rnd):
    im = new()
    cx, cy, L, H = 110, 108, 74, 52
    body = egg(cx, cy, L, H)
    # the tentacles trail back from the sides, under the body
    tl = new(); td = ImageDraw.Draw(tl)
    for side in (-1, 1):
        pts = spline([(cx - 10, cy + side * 30), (cx - 60, cy + side * 46), (cx - 96, cy + side * 34), (cx - 106, cy + side * 60), (cx - 100, cy + side * 80)], 6)
        tentacle(td, pts, (236, 200, 220, 255), (250, 230, 240, 220))
    im.alpha_composite(tl)
    # the bell, clear
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=CLEAR)
    im.alpha_composite(outlined(b, 1.0).filter(ImageFilter.GaussianBlur(0.3 * S)))
    inner = new(); idd = ImageDraw.Draw(inner)
    idd.ellipse(sc([(cx - L * 0.9, cy - H * 0.9), (cx + L * 0.3, cy + H * 0.2)]), fill=(245, 252, 255, 120))   # a sheen on the upper back
    idd.ellipse(sc([(cx - L * 0.2, cy + H * 0.1), (cx + L * 0.9, cy + H * 0.9)]), fill=(160, 120, 240, 60))    # a violet cast below
    im.alpha_composite(clip_to(inner.filter(ImageFilter.GaussianBlur(10 * S)), body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=EDGE)
    # the gut and its canals, faint pink
    gut = new(); gd = ImageDraw.Draw(gut)
    gd.line(sc([(cx + L * 0.9, cy), (cx - L * 0.4, cy)]), fill=(240, 160, 190, 140), width=int(5 * S))
    for side in (-1, 1):
        gd.line(sc(spline([(cx - L * 0.4, cy), (cx - L * 0.55, cy + side * H * 0.4), (cx - L * 0.2, cy + side * H * 0.7)], 6)), fill=(240, 170, 200, 110), width=int(2 * S))
    im.alpha_composite(clip_to(gut.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    # the four comb rows on this side, meridians from the far end to the mouth
    for k, f in enumerate((-0.82, -0.36, 0.2, 0.7)):
        pts = []
        for i in range(40):
            t = -math.pi * 0.86 + i * (math.pi * 1.72 / 39)
            x = cx - math.cos(t) * L * 0.92
            y = cy + f * H * math.sin(t) * (1.0 + 0.18 * math.cos(t)) * -1 * (1 if f < 0 else 1)
            y = cy + f * H * abs(math.sin(t)) ** 0.9 * (1.0 + 0.18 * -math.cos(t))
            pts.append((x, y))
        comb_row(im, pts, rnd, 0.1 * k + rnd.random() * 0.2)
    d = ImageDraw.Draw(im)
    # the mouth, across the whole of the right end, lips a little apart
    mx = cx + L + 2
    d.line(sc(spline([(mx - 6, cy - H * 0.6), (mx + 2, cy - H * 0.2), (mx + 3, cy + H * 0.2), (mx - 6, cy + H * 0.6)], 6)), fill=OL, width=int(2.4 * S))
    d.line(sc(spline([(mx - 6, cy - H * 0.6), (mx + 2, cy - H * 0.2), (mx + 3, cy + H * 0.2), (mx - 6, cy + H * 0.6)], 6)), fill=(250, 190, 210, 255), width=int(1.2 * S))
    # the statocyst at the far end, a little bright knot
    glowdot(im, cx - L - 1, cy, 5, (255, 255, 230, 200), 3)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - L - 4, cy - 3), (cx - L + 2, cy + 3)]), fill=(255, 250, 220, 255), outline=OL)
    for k in range(14):                                                   # rainbow glints in the clear
        x, y = rnd.uniform(cx - L * 0.7, cx + L * 0.7), rnd.uniform(cy - H * 0.7, cy + H * 0.7)
        if not inside(body, x, y): continue
        glowdot(im, x, y, 2.4, hue(rnd.random(), 160, 0.5, 1.0), 1.4)
    return im


def inside(poly_, x, y):
    c = False
    n = len(poly_)
    for i in range(n):
        x1, y1 = poly_[i]; x2, y2 = poly_[(i + 1) % n]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1 + 1e-9) + x1: c = not c
    return c


def glory_top(rnd):
    im = new()
    cx, cy, L, H = 112, 116, 60, 76
    body = [(cx + math.sin(t) * L * (1.0 + 0.15 * -math.cos(t)), cy + math.cos(t) * H) for t in [i * 2 * math.pi / 120 for i in range(120)]]
    tl = new(); td = ImageDraw.Draw(tl)
    for side in (-1, 1):
        pts = spline([(cx + side * 34, cy + 20), (cx + side * 52, cy + 70), (cx + side * 34, cy + 100), (cx + side * 54, cy + 116)], 6)
        tentacle(td, pts, (236, 200, 220, 255), (250, 230, 240, 220))
    im.alpha_composite(tl)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=CLEAR)
    im.alpha_composite(outlined(b, 1.0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=EDGE)
    gut = new(); ImageDraw.Draw(gut).line(sc([(cx, cy - H * 0.95), (cx, cy + H * 0.4)]), fill=(240, 160, 190, 140), width=int(5 * S))
    im.alpha_composite(clip_to(gut.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    for k, f in enumerate((-0.86, -0.42, 0.42, 0.86)):
        pts = []
        for i in range(40):
            t = -math.pi * 0.86 + i * (math.pi * 1.72 / 39)
            y = cy - math.cos(t) * H * 0.92
            x = cx + f * L * abs(math.sin(t)) ** 0.9 * (1.0 + 0.15 * math.cos(t))
            pts.append((x, y))
        comb_row(im, pts, rnd, 0.15 * k + rnd.random() * 0.2)
    d = ImageDraw.Draw(im)
    my = cy - H - 2
    d.line(sc(spline([(cx - L * 0.55, my + 8), (cx - L * 0.2, my), (cx + L * 0.2, my), (cx + L * 0.55, my + 8)], 6)), fill=OL, width=int(2.4 * S))
    d.line(sc(spline([(cx - L * 0.55, my + 8), (cx - L * 0.2, my), (cx + L * 0.2, my), (cx + L * 0.55, my + 8)], 6)), fill=(250, 190, 210, 255), width=int(1.2 * S))
    glowdot(im, cx, cy + H, 5, (255, 255, 230, 200), 3)
    return im


def comb_trophy():
    R = 128
    rnd = random.Random(7701)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(12, 98), (116, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(22, 104), (106, 104), (100, 114), (28, 114)]), fill=(120, 92, 64, 255), outline=OL)   # the driftwood stand
    for k in range(5):
        d.line(sc([(30 + k * 16, 106), (36 + k * 16, 112)]), fill=(90, 68, 46, 255), width=max(1, int(0.8 * S)))
    d.line(sc([(64, 104), (64, 70)]), fill=OL, width=int(4 * S)); d.line(sc([(64, 104), (64, 70)]), fill=(140, 108, 76, 255), width=int(2.2 * S))
    # the row: a curved strip of glassy paddles
    arc = [(64 + math.cos(t) * 50, 74 - math.sin(t) * 46) for t in [math.pi * (0.06 + i * 0.88 / 30) for i in range(31)]]
    st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
    sd.line(sc(arc), fill=(200, 230, 244, 150), width=int(6 * S))
    im.alpha_composite(outlined(st, 0.8))
    for i in range(1, len(arc) - 1):
        x, y = arc[i]; px, py = arc[i - 1]
        a = math.atan2(y - py, x - px) - math.pi / 2
        c = hue(i * 0.045, 255, 0.7, 1.0)
        tip = (x + math.cos(a) * 9, y + math.sin(a) * 9)
        pp = Image.new('RGBA', im.size, (0, 0, 0, 0)); pd = ImageDraw.Draw(pp)
        pd.polygon(sc([(x + math.cos(a + 1.57) * 1.6, y + math.sin(a + 1.57) * 1.6), (tip[0] + math.cos(a + 1.57) * 2.2, tip[1] + math.sin(a + 1.57) * 2.2),
                        (tip[0] - math.cos(a + 1.57) * 2.2, tip[1] - math.sin(a + 1.57) * 2.2), (x - math.cos(a + 1.57) * 1.6, y - math.sin(a + 1.57) * 1.6)]), fill=c[:3] + (200,))
        im.alpha_composite(outlined(pp, 0.5))
    gl = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(gl)
    for i in range(1, len(arc) - 1, 2):
        x, y = arc[i]
        gd.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), fill=hue(i * 0.045, 70, 0.6, 1.0))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(4 * S)))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def tokoroten():
    rnd = random.Random(7702)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 26), (116, 116)]), fill=(34, 30, 40, 255), outline=OL, width=int(1.2 * S))     # the dark bowl
    d.ellipse(sc([(20, 32), (108, 106)]), fill=(52, 42, 36, 255))                                      # the vinegar and soy
    nd = Image.new('RGBA', im.size, (0, 0, 0, 0)); ndd = ImageDraw.Draw(nd)
    for k in range(34):                                                    # the clear noodles, heaped
        x0, y0 = 64 + rnd.gauss(0, 10), 70 + rnd.gauss(0, 7)
        a = rnd.uniform(0, math.pi)
        pts = [(x0 + math.cos(a) * t * 2.4 + math.sin(t * 0.8 + k) * 3, y0 + math.sin(a) * t * 2.2 + math.cos(t * 0.7 + k) * 2) for t in range(-6, 7)]
        ndd.line(sc(pts), fill=(120, 150, 170, 255), width=int(2.6 * S))
        ndd.line(sc(pts), fill=(214, 236, 246, 230), width=int(1.6 * S))
        ndd.line(sc(pts[2:6]), fill=(255, 255, 255, 255), width=max(1, int(0.6 * S)))
    im.alpha_composite(nd)
    for k in range(10):                                                    # rainbow glints where the light goes through
        x, y = 64 + rnd.gauss(0, 14), 68 + rnd.gauss(0, 10)
        glowdot(im, x, y, 2, hue(rnd.random(), 200, 0.6, 1.0), 1.2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(84, 40), (96, 50)]), fill=(232, 196, 60, 255), outline=OL)      # a dab of hot mustard
    for k in range(10):                                                    # a scatter of nori
        x, y = rnd.uniform(40, 88), rnd.uniform(52, 84)
        d.rectangle(sc([(x, y), (x + 3, y + 1.4)]), fill=(30, 50, 34, 255))
    dsave(im, 'SignatureGlory')


def nikogori():
    rnd = random.Random(7703)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 30), (124, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(10, 34), (118, 110)]), radius=10 * S, fill=(214, 226, 230, 255), outline=OL, width=int(1.2 * S))   # a cold pale plate
    d.rounded_rectangle(sc([(16, 40), (112, 104)]), radius=8 * S, outline=(170, 190, 200, 255), width=int(0.8 * S))
    for (x, y) in ((22, 48), (48, 44), (74, 48), (26, 74), (52, 72), (78, 76)):
        s = 20 + rnd.uniform(-1, 1)
        cu = Image.new('RGBA', im.size, (0, 0, 0, 0)); cd = ImageDraw.Draw(cu)
        cd.polygon(sc([(x, y + 5), (x + s, y + 5), (x + s, y + s + 3), (x, y + s + 3)]), fill=(230, 150, 40, 140))                     # the front face
        cd.polygon(sc([(x, y + 5), (x + 5, y), (x + s + 5, y), (x + s, y + 5)]), fill=(246, 196, 90, 160))                              # the top
        cd.polygon(sc([(x + s, y + 5), (x + s + 5, y), (x + s + 5, y + s - 2), (x + s, y + s + 3)]), fill=(200, 120, 30, 150))           # the side
        im.alpha_composite(cu)
        d = ImageDraw.Draw(im)
        for face in ([(x, y + 5), (x + s, y + 5), (x + s, y + s + 3), (x, y + s + 3)], [(x, y + 5), (x + 5, y), (x + s + 5, y), (x + s, y + 5)], [(x + s, y + 5), (x + s + 5, y), (x + s + 5, y + s - 2), (x + s, y + s + 3)]):
            d.polygon(sc(face), outline=(120, 80, 30, 255), width=max(1, int(0.9 * S)))
        for j in range(2):                                                 # the clear flesh hanging in it
            fx, fy = x + rnd.uniform(4, s - 6), y + rnd.uniform(9, s - 4)
            d.ellipse(sc([(fx - 3, fy - 2), (fx + 3, fy + 2)]), fill=(250, 240, 236, 220))
        d.line(sc([(x + 2, y + 7), (x + s * 0.5, y + 7)]), fill=(255, 250, 220, 220), width=max(1, int(0.8 * S)))
    d.line(sc(spline([(100, 50), (106, 58), (100, 66), (106, 74)], 6)), fill=OL, width=int(3 * S))       # a twist of yuzu peel
    d.line(sc(spline([(100, 50), (106, 58), (100, 66), (106, 74)], 6)), fill=(250, 214, 60, 255), width=int(1.8 * S))
    dsave(im, 'SignatureGloryNikogori')


save_all('Fish_Pit_Glory', glory_side(random.Random(7700)), glory_top(random.Random(7700)))
comb_trophy().save(os.path.join(T, 'Cesspit', 'PitGloryComb.png'))
tokoroten()
nikogori()
print('ok')
