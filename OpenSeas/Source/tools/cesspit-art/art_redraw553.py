# Redraw 553: four of the plainest early creatures, drawn again from their descriptions: the firefly squid of the
# drowned garden (was a few blue dots: now a finger-long squid, its mantle studded with blue lights and three bright
# lamps on each long arm), the megalodon of the whale fall (was a small grey shape: now the great shark, jaws open on
# rows of teeth, scarred all over), the rime serpent of the brinicle field (was a white line: now a banded white serpent
# in coils, a pale crest frosted with rime, red eyes) and the dunkleosteus under the ice (was a grey block: now armoured
# over head and shoulders in sutured plates of bone, its jaws two shearing blades).
#   python art_redraw553.py <OpenSeas Textures>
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





def disc(cx, cy, rx, ry, n=90):
    return [(cx + math.cos(t) * rx, cy + math.sin(t) * ry) for t in [i * 2 * math.pi / n for i in range(n)]]


# ---------------- the firefly squid
def firefly_side():
    rnd = random.Random(5531)
    im = new()
    # the mantle, pointing back (left), with its two fins
    spine = [(40 + t * 3.2, 112) for t in range(30)]
    top, bot = nosed(spine, [4, 14, 22, 26, 26, 24, 22], 0.3)
    mantle = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(44, 112), (60, 86), (78, 98), (70, 112), (78, 126), (60, 138)]), fill=(120, 60, 90, 200))
    im.alpha_composite(outlined(fl, 0.8))
    # the arms, forward (right), the two long ones with three lamps each
    arms = new(); ad = ImageDraw.Draw(arms)
    ends = []
    for k in range(6):
        a = (k - 2.5) * 0.12
        L = 54 + rnd.uniform(-6, 6)
        pts = spline([(140, 112 + (k - 2.5) * 3), (160, 112 + (k - 2.5) * 6 + math.sin(k) * 3), (140 + math.cos(a) * L, 112 + math.sin(a) * L * 1.6)], 8)
        ad.line(sc(pts), fill=(150, 70, 100, 255), width=int(3.4 * S))
        ends.append(pts)
    for side in (-1, 1):
        pts = spline([(140, 112), (170, 112 + side * 10), (200, 112 + side * 22), (214, 112 + side * 34)], 8)
        ad.line(sc(pts), fill=(150, 70, 100, 255), width=int(2.6 * S))
        ends.append(pts)
    im.alpha_composite(outlined(arms, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(mantle), fill=(150, 70, 100, 230))
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=(90, 40, 70, 255), width=int(10 * S)); sd.line(sc(bot), fill=(220, 160, 180, 255), width=int(8 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), mantle))
    hd = new(); ImageDraw.Draw(hd).ellipse(sc([(126, 96), (150, 128)]), fill=(160, 80, 108, 255))      # the head
    im.alpha_composite(outlined(hd, 1.0))
    # the lights: hundreds of tiny blue photophores all over, and the bright lamps at the arm tips
    for k in range(70):
        x, y = rnd.uniform(46, 146), rnd.uniform(90, 134)
        if not (abs(y - 112) < 26 * min(1, (x - 40) / 30)): continue
        glowdot(im, x, y, 1.4, (120, 200, 255, 230), 0.7)
    for pts in ends[-2:]:
        for t in (len(pts) - 1, len(pts) - 4, len(pts) - 7):
            x, y = pts[t]
            glowdot(im, x, y, 7, (80, 170, 255, 120), 4)
            glowdot(im, x, y, 2.6, (210, 240, 255, 255), 0.8)
    d = ImageDraw.Draw(im)
    eye(d, 140, 106, 6, iris=(20, 30, 60, 255))
    d.ellipse(sc([(137, 103), (140, 106)]), fill=(255, 255, 255, 230))
    return im


def firefly_top(rnd):
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(112, 196), (84, 176), (98, 160), (112, 168), (126, 160), (140, 176)]), fill=(120, 60, 90, 200))
    im.alpha_composite(outlined(fl, 0.8))
    arms = new(); ad = ImageDraw.Draw(arms)
    ends = []
    for k in range(8):
        a = -math.pi / 2 + (k - 3.5) * (0.22 if k not in (0, 7) else 0.34)
        L = 60 if k not in (0, 7) else 90
        pts = spline([(112, 70), (112 + math.cos(a) * L * 0.5, 70 + math.sin(a) * L * 0.5), (112 + math.cos(a) * L, 70 + math.sin(a) * L)], 8)
        ad.line(sc(pts), fill=(150, 70, 100, 255), width=int((3.4 if k not in (0, 7) else 2.6) * S))
        if k in (0, 7): ends.append(pts)
    im.alpha_composite(outlined(arms, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(disc(112, 128, 22, 64)), fill=(150, 70, 100, 230))
    im.alpha_composite(outlined(b, 1.0))
    for k in range(60):
        x, y = 112 + rnd.uniform(-20, 20), rnd.uniform(70, 188)
        if ((x - 112) / 22) ** 2 + ((y - 128) / 64) ** 2 > 0.9: continue
        glowdot(im, x, y, 1.4, (120, 200, 255, 230), 0.7)
    for pts in ends:
        for t in (len(pts) - 1, len(pts) - 4, len(pts) - 7):
            x, y = pts[t]
            glowdot(im, x, y, 7, (80, 170, 255, 120), 4)
            glowdot(im, x, y, 2.6, (210, 240, 255, 255), 0.8)
    d = ImageDraw.Draw(im)
    for ex in (98, 126):
        eye(d, ex, 74, 5, iris=(20, 30, 60, 255))
    return im


# ---------------- the megalodon
MG, MGB, MGL = (120, 128, 136, 255), (66, 74, 84, 255), (230, 230, 226, 255)


def mega_side():
    rnd = random.Random(5532)
    spine = [(26 + t * 6.0, 112 + math.sin(t / 29 * math.pi) * 2) for t in range(30)]
    ws = [10, 26, 44, 54, 56, 50, 34]
    top0, bot0 = nosed(spine, ws, 0.2)
    def at(line, x): return min(line, key=lambda q: abs(q[0] - x))
    t1, t2 = at(top0, 108), at(top0, 136)
    p1, p2 = at(bot0, 150), at(bot0, 130)
    a1, a2 = at(bot0, 64), at(bot0, 74)
    fins = [[(t1[0], t1[1] + 3), (t2[0], t2[1] + 3), (t1[0] + 2, t1[1] - 36)],                                          # the great dorsal
            [(36, 110), (10, 60), (2, 62), (18, 108), (8, 150), (16, 152), (36, 120)],                                   # the crescent tail
            [(p1[0], p1[1] - 4), (p2[0], p2[1] - 4), (p2[0] - 26, p2[1] + 30)],                                        # the long pectoral
            [(a1[0], a1[1] - 3), (a2[0], a2[1] - 3), (a1[0] - 4, a1[1] + 10)],
            [(at(top0, 56)[0], at(top0, 56)[1] + 2), (at(top0, 64)[0], at(top0, 64)[1] + 2), (54, at(top0, 56)[1] - 8)]]
    im, top, bot, body = side_fish(spine, ws, MG, MGB, MGL, fins, (100, 108, 118, 245), nose=0.2)
    cs = new(); ImageDraw.Draw(cs).polygon(sc([(30, 118)] + [(x, y + 8) for (x, y) in spine[::3]] + [(200, 124), (200, 180), (30, 180)]), fill=MGL)   # the white belly line
    im.alpha_composite(clip_to(cs.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    sl = new(); sd = ImageDraw.Draw(sl)                                   # scars from all it has fought
    for k in range(18):
        x, y = rnd.uniform(50, 170), rnd.uniform(80, 128)
        a = rnd.uniform(-0.5, 0.5)
        L = rnd.uniform(8, 20)
        sd.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=(214, 210, 204, 200), width=max(1, int(1.2 * S)))
        if rnd.random() < 0.3:
            for j in range(3): sd.line(sc([(x + j * 3, y - 3), (x + j * 3 + 2, y + 4)]), fill=(214, 210, 204, 180), width=max(1, int(0.8 * S)))
    im.alpha_composite(clip_to(sl, body))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # gill slits
        x = 150 + k * 5
        d.line(sc([(x, 98 + k), (x - 3, 124 - k)]), fill=MGB, width=max(1, int(1.2 * S)))
    # the jaws, open: a dark gape and rows of triangular teeth
    gape = [(170, 122), (204, 108), (208, 116), (204, 134), (178, 132)]
    d.polygon(sc(gape), fill=(90, 30, 40, 255), outline=OL)
    for k in range(7):
        x = 178 + k * 4
        d.polygon(sc([(x, 122 - k * 1.6 + 2), (x + 3.6, 122 - k * 1.6 + 1), (x + 1.8, 129 - k * 1.6)]), fill=(250, 248, 236, 255), outline=OL)     # upper teeth
        d.polygon(sc([(x - 2, 132), (x + 1.6, 132), (x, 126)]), fill=(250, 248, 236, 255), outline=OL)                                             # lower teeth
    eye(d, 184, 102, 4.4, iris=(10, 10, 10, 255))
    d.ellipse(sc([(182, 100), (184, 102)]), fill=(255, 255, 255, 230))
    return im


def mega_top(rnd):
    L = 196
    fins = [[(106, 196), (80, 220), (112, 210), (144, 220), (118, 196)],
            [(100, 80), (48, 124), (58, 130), (100, 100)], [(124, 80), (176, 124), (166, 130), (124, 100)]]
    im = top_fish(L, [24, 34, 32, 24, 14, 6], MG, (100, 108, 118, 255), fins, rnd, eyes=[(98, 40, 4.0), (126, 40, 4.0)], eyecol=(10, 10, 10, 255))
    d = ImageDraw.Draw(im)
    for k in range(10):
        x, y = rnd.uniform(94, 130), rnd.uniform(50, 180)
        d.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(4, 10))]), fill=(214, 210, 204, 200), width=max(1, int(1 * S)))
    d.line(sc([(112, 100), (112, 150)]), fill=MGB, width=int(2 * S))   # the dorsal, seen from above
    return im


# ---------------- the rime serpent
RS, RSB = (236, 242, 246, 255), (60, 70, 92, 255)


def serpent_side():
    rnd = random.Random(5533)
    spine = [(18 + t * 6.0, 120 + math.sin(t / 29 * math.pi * 2.4) * 30 * (0.4 + 0.6 * t / 29)) for t in range(31)]
    ws = [4, 10, 15, 18, 20, 20, 19, 17]
    top, bot = nosed(spine[::-1], ws[::-1], 0.08)
    top, bot = top[::-1], bot[::-1]
    if sum(q[1] for q in top) > sum(q[1] for q in bot): top, bot = bot, top      # top is the upper edge
    body = poly(top, bot)
    im = new()
    cr = new(); cd = ImageDraw.Draw(cr)                                   # the pale crest down its back, frosted with rime
    for i in range(3, len(top) - 4):
        x, y = top[i]; px, py = top[i - 1]
        a = math.atan2(y - py, x - px) - math.pi / 2
        if math.sin(a) > 0: a += math.pi
        h = 16 * (0.4 + 0.6 * i / len(top))
        cd.polygon(sc([(px, py), (x + math.cos(a) * h - math.cos(a + math.pi / 2) * 3, y + math.sin(a) * h - math.sin(a + math.pi / 2) * 3), (x, y)]), fill=(196, 218, 236, 240))
    im.alpha_composite(outlined(cr, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=RS)
    im.alpha_composite(outlined(b, 1.0))
    bd = new(); bdd = ImageDraw.Draw(bd)                                  # dark bands round it
    for i in range(2, len(spine) - 2, 2):
        x, y = spine[i]; nx, ny = spine[i + 1]
        a = math.atan2(ny - y, nx - x) + math.pi / 2
        bdd.line(sc([(x + math.cos(a) * 30, y + math.sin(a) * 30), (x - math.cos(a) * 30, y - math.sin(a) * 30)]), fill=RSB, width=int(6 * S))
    im.alpha_composite(clip_to(bd, body))
    sh = new(); sd = ImageDraw.Draw(sh); sd.line(sc(bot), fill=(150, 176, 200, 200), width=int(6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    d = ImageDraw.Draw(im)
    for k in range(30):                                                   # rime crystals glinting on the crest
        i = rnd.randrange(4, len(top) - 4)
        x, y = top[i]
        x += rnd.uniform(-2, 2); y -= rnd.uniform(2, 8)
        d.line(sc([(x - 1.6, y), (x + 1.6, y)]), fill=(255, 255, 255, 230), width=max(1, int(0.6 * S)))
        d.line(sc([(x, y - 1.6), (x, y + 1.6)]), fill=(255, 255, 255, 230), width=max(1, int(0.6 * S)))
    hx, hy = spine[-1]
    hd = new(); ImageDraw.Draw(hd).polygon(sc(spline([(hx - 14, hy - 14), (hx + 4, hy - 13), (hx + 20, hy - 4), (hx + 24, hy + 2), (hx + 8, hy + 12), (hx - 14, hy + 14)], 6)), fill=RS)   # the head
    im.alpha_composite(outlined(hd, 1.0))
    d = ImageDraw.Draw(im)
    d.line(sc([(hx, hy + 3), (hx + 22, hy + 2)]), fill=OL, width=int(1.2 * S))
    for k in range(5):
        d.polygon(sc([(hx + 4 + k * 3.4, hy + 3), (hx + 6.4 + k * 3.4, hy + 3), (hx + 5.2 + k * 3.4, hy + 7)]), fill=(255, 255, 255, 255), outline=OL)
    eye(d, hx + 6, hy - 5, 4, iris=(220, 30, 30, 255))
    for k in range(3):                                                    # frost spines over the brow
        d.line(sc([(hx - 4 + k * 4, hy - 10), (hx - 10 + k * 4, hy - 22)]), fill=OL, width=int(2 * S))
        d.line(sc([(hx - 4 + k * 4, hy - 10), (hx - 10 + k * 4, hy - 22)]), fill=(214, 232, 246, 255), width=int(1 * S))
    return im


def serpent_top(rnd):
    im = new()
    spine = [(112 + math.sin(t / 30 * math.pi * 3) * 30 * (t / 30), 210 - t * 6.0) for t in range(31)]
    ws = [3, 7, 10, 12, 13, 13, 12, 11]
    top, bot = nosed(spine[::-1], ws[::-1], 0.08)
    body = poly(top, bot)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=RS)
    im.alpha_composite(outlined(b, 1.0))
    bd = new(); bdd = ImageDraw.Draw(bd)
    for i in range(2, len(spine) - 2, 2):
        x, y = spine[i]
        bdd.line(sc([(x - 20, y), (x + 20, y)]), fill=RSB, width=int(4.4 * S))
    im.alpha_composite(clip_to(bd, body))
    d = ImageDraw.Draw(im)
    d.line(sc(spine[2:-2]), fill=(206, 226, 240, 255), width=int(2 * S))
    hx, hy = spine[-1]
    d.polygon(sc([(hx - 10, hy + 6), (hx - 8, hy - 8), (hx, hy - 16), (hx + 8, hy - 8), (hx + 10, hy + 6)]), fill=RS, outline=OL)
    for ex in (hx - 6, hx + 6):
        eye(d, ex, hy - 4, 2.6, iris=(220, 30, 30, 255))
    return im


# ---------------- the dunkleosteus
DK, DKB, DKL = (110, 120, 96, 255), (60, 68, 54, 255), (196, 196, 168, 255)
PL, PLD = (150, 120, 84, 255), (92, 70, 48, 255)


def dunkle_side():
    rnd = random.Random(5534)
    spine = [(26 + t * 6.0, 114) for t in range(30)]
    ws = [8, 20, 34, 46, 54, 56, 50, 30]
    top0, bot0 = nosed(spine, ws, 0.2)
    def at(line, x): return min(line, key=lambda q: abs(q[0] - x))
    t1, t2 = at(top0, 92), at(top0, 112)
    p1, p2 = at(bot0, 124), at(bot0, 108)
    fins = [[(t1[0], t1[1] + 3), (t2[0], t2[1] + 3), (t1[0] - 2, t1[1] - 24)],
            [(36, 108), (12, 68), (4, 70), (20, 112), (14, 136), (22, 138), (36, 120)],                                  # the shark-like tail
            [(p1[0], p1[1] - 4), (p2[0], p2[1] - 4), (p2[0] - 20, p2[1] + 22)]]
    im, top, bot, body = side_fish(spine, ws, DK, DKB, DKL, fins, (90, 100, 80, 245), nose=0.2)
    mottle(im, body, rnd, 26, [(80, 92, 70, 140), (140, 150, 120, 120)], 3, 7)
    # the armour: sutured plates of bone over the head and shoulders, the front of the body from 128 on
    pl = new(); pd = ImageDraw.Draw(pl)
    pd.polygon(sc([(128, 40), (230, 40), (230, 190), (128, 190)]), fill=PL)
    im.alpha_composite(clip_to(pl, body))
    sh2 = new(); ImageDraw.Draw(sh2).line(sc([q for q in top if q[0] > 128]), fill=PLD, width=int(8 * S))
    im.alpha_composite(clip_to(sh2.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    edge = [at(top0, 128), (126, 114), at(bot0, 128)]
    d.line(sc(edge), fill=OL, width=int(1.6 * S))
    ttop, tbot = at(top0, 160)[1], at(bot0, 160)[1]
    for (a, b) in (((152, at(top0, 152)[1]), (150, at(bot0, 150)[1])), ((176, at(top0, 176)[1]), (178, 118)), ((150, 112), (178, 118)), ((178, 118), (190, at(bot0, 190)[1]))):   # the sutures between the plates
        pts = [(a[0] + (b[0] - a[0]) * t / 8 + (1.2 if t % 2 else -1.2), a[1] + (b[1] - a[1]) * t / 8) for t in range(9)]
        d.line(sc(pts), fill=PLD, width=max(1, int(1 * S)))
    for k in range(40):                                                   # the bone's pitted texture
        x, y = rnd.uniform(132, 200), rnd.uniform(ttop + 4, tbot - 4)
        d.point(sc([(x, y)]), fill=(110, 86, 58, 255))
    # the jaws: two bone blades, upper and lower, shearing, at the front of the head
    fx = max(q[0] for q in top0)
    d.polygon(sc([(fx - 26, 118), (fx - 2, 116), (fx + 4, 122), (fx - 22, 124)]), fill=(232, 222, 196, 255), outline=OL)
    d.polygon(sc([(fx, 116), (fx + 5, 111), (fx + 4, 122)]), fill=(232, 222, 196, 255), outline=OL)      # the fang-point of the upper blade
    d.polygon(sc([(fx - 30, 126), (fx - 4, 126), (fx + 3, 132), (fx - 24, 134)]), fill=(222, 212, 184, 255), outline=OL)
    d.polygon(sc([(fx - 4, 126), (fx + 3, 121), (fx + 3, 132)]), fill=(222, 212, 184, 255), outline=OL)
    d.ellipse(sc([(fx - 26, 98), (fx - 12, 112)]), fill=PLD, outline=OL)        # the eye in its bony ring
    eye(d, fx - 19, 105, 4.2, iris=(200, 140, 40, 255))
    return im


def dunkle_top(rnd):
    L = 186
    fins = [[(106, 192), (86, 218), (112, 206), (138, 218), (118, 192)],
            [(98, 92), (60, 116), (66, 124), (100, 106)], [(126, 92), (164, 116), (158, 124), (124, 106)]]
    im = top_fish(L, [44, 46, 38, 28, 16, 8], DK, (90, 100, 80, 255), fins, rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(84, 92), (78, 56), (92, 26), (112, 18), (132, 26), (146, 56), (140, 92)], 6)), fill=PL, outline=OL)    # the head shield from above
    d.line(sc([(112, 30), (112, 92)]), fill=PLD, width=int(1 * S))
    d.line(sc([(82, 64), (142, 64)]), fill=PLD, width=int(1 * S))
    for ex in (94, 130):
        d.ellipse(sc([(ex - 6, 38), (ex + 6, 50)]), fill=PLD, outline=OL)
        eye(d, ex, 44, 3.4, iris=(200, 140, 40, 255))
    d.polygon(sc([(100, 24), (124, 24), (118, 10), (106, 10)]), fill=(232, 222, 196, 255), outline=OL)
    return im


r = random.Random(5530)
save_all('Fish_Pit_FireflySquid', firefly_side(), firefly_top(r))
save_all('Fish_Pit_Megalodon', mega_side(), mega_top(r))
save_all('Fish_Pit_RimeSerpent', serpent_side(), serpent_top(r))
save_all('Fish_Pit_Dunkleosteus', dunkle_side(), dunkle_top(r))
print('ok')
