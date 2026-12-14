# The Undertaker (PitUndertaker.cs), the whale fall's leviathan: a sleeper shark as long as a whale, thick, slow and
# grey-brown, its hide a map of white scars and stuck with old harpoons, blind, a pale glowing worm hanging from each
# eye, a lower jaw of slanting saw teeth; its harpoons (OS_PitUndertakerHarpoons, a dozen of every make bound on a
# whalebone rack), and its two dishes, undertaker hakarl (pale cured cubes on toothpicks, a glass of clear spirit) and
# thrice-boiled undertaker (white chunks in a bowl of clear broth with dill).
#   python art_undertaker.py <OpenSeas Textures>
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



UB, UBD, UBL = (118, 104, 88, 255), (70, 62, 54, 255), (170, 160, 146, 255)


def scars(im, body, rnd, n, box):
    sl = new(); sd = ImageDraw.Draw(sl)
    for k in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        a = rnd.uniform(-0.6, 0.6) + (math.pi if rnd.random() < 0.5 else 0)
        L = rnd.uniform(6, 18)
        pts = [(x + math.cos(a) * t * L / 6 + math.sin(t) * 1.2, y + math.sin(a) * t * L / 6) for t in range(7)]
        sd.line(sc(pts), fill=(226, 220, 204, 210), width=max(1, int(rnd.uniform(0.8, 1.6) * S)))
        if rnd.random() < 0.3:                                             # a round bite scar
            r = rnd.uniform(3, 6)
            sd.arc(sc([(x - r, y - r), (x + r, y + r)]), 200, 340, fill=(226, 220, 204, 190), width=max(1, int(0.9 * S)))
    im.alpha_composite(clip_to(sl, body))


def harpoon(d, base, ang, L, kind, rust):
    ca, sa = math.cos(ang), math.sin(ang)
    tip = (base[0] + ca * L, base[1] + sa * L)
    shaft = (60, 44, 30, 255) if kind == 0 else (150, 140, 130, 255)
    d.line(sc([base, tip]), fill=OL, width=int(3 * S))
    d.line(sc([base, tip]), fill=shaft, width=int(1.6 * S))
    if rust: d.line(sc([base, (base[0] + ca * L * 0.4, base[1] + sa * L * 0.4)]), fill=(150, 80, 40, 255), width=int(1.6 * S))
    return tip


def undertaker_side(rnd):
    spine = [(30 + t * 5.8, 116) for t in range(30)]
    ws = [16, 40, 58, 66, 66, 58, 40]
    top0, bot0 = nosed(spine, ws, 0.22)
    def at(line, x): return min(line, key=lambda q: abs(q[0] - x))
    t1, t2 = at(top0, 104), at(top0, 120)
    s1, s2 = at(top0, 66), at(top0, 78)
    b1, b2 = at(bot0, 150), at(bot0, 132)
    a1, a2 = at(bot0, 72), at(bot0, 86)
    fins = [[(t1[0], t1[1] + 3), (t2[0], t2[1] + 3), (t2[0] - 6, t2[1] - 16), (t1[0] - 4, t1[1] - 12)],                    # the small first dorsal
            [(s1[0], s1[1] + 3), (s2[0], s2[1] + 3), (s2[0] - 6, s2[1] - 11), (s1[0] - 3, s1[1] - 8)],                    # the small second
            [(36, 108), (12, 66), (4, 70), (16, 112), (8, 140), (16, 144), (36, 124)],                                    # the tail, nearly even
            [(b1[0], b1[1] - 4), (b2[0], b2[1] - 4), (b2[0] - 16, b2[1] + 22), (b1[0] - 8, b1[1] + 18)],                  # the pectoral
            [(a1[0], a1[1] - 3), (a2[0], a2[1] - 3), (a2[0] - 6, a2[1] + 10), (a1[0] - 2, a1[1] + 9)]]
    im, top, bot, body = side_fish(spine, ws, UB, UBD, UBL, fins, (96, 84, 72, 240), nose=0.22)
    mottle(im, body, rnd, 40, [(90, 78, 66, 140), (140, 126, 110, 120)], 3, 8)
    scars(im, body, rnd, 34, (30, 70, 196, 166))
    d = ImageDraw.Draw(im)
    for (x, y, a, L, kind) in ((92, 84, -2.3, 26, 0), (126, 84, -1.9, 20, 1), (70, 96, -2.6, 22, 0), (146, 92, -1.7, 16, 1), (60, 136, 2.5, 18, 0)):   # old harpoons in its hide
        tip = harpoon(d, (x, y), a, L, kind, kind == 0)
        if kind == 1:
            d.line(sc([tip, (tip[0] + math.cos(a + 2.6) * 7, tip[1] + math.sin(a + 2.6) * 7)]), fill=(150, 140, 130, 255), width=int(1.2 * S))
        d.line(sc([tip, (tip[0] + math.cos(a + 0.6) * 10, tip[1] + math.sin(a + 0.6) * 10 + 4)]), fill=(150, 140, 120, 200), width=max(1, int(0.6 * S)))   # a trailing line
    # the blunt head: the mouth, and the lower jaw's slanting teeth
    d.line(sc(spline([(178, 130), (192, 134), (200, 128)], 6)), fill=OL, width=int(1.8 * S))
    for k in range(6):
        x = 178 + k * 3.6
        d.polygon(sc([(x, 132), (x + 3.4, 132), (x + 0.6, 137)]), fill=(232, 226, 210, 255), outline=OL)
    for k in range(5):
        d.ellipse(sc([(158 + k * 4, 102 + k * 0.6), (160 + k * 4, 126 - k * 0.6)]), outline=UBD, width=max(1, int(0.9 * S)))   # gill slits
    # the blind eye, milky, and the pale worm hanging from it, glowing
    ex, ey = 188, 108
    d.ellipse(sc([(ex - 3.4, ey - 3.4), (ex + 3.4, ey + 3.4)]), fill=(196, 206, 210, 255), outline=OL)
    worm = spline([(ex, ey + 2), (ex + 3, ey + 12), (ex - 1, ey + 22), (ex + 2, ey + 30)], 6)
    glowdot(im, ex + 1, ey + 18, 9, (180, 255, 220, 110), 4)
    d = ImageDraw.Draw(im)
    d.line(sc(worm), fill=OL, width=int(3.2 * S))
    d.line(sc(worm), fill=(214, 240, 224, 255), width=int(2 * S))
    for j in range(2):
        d.line(sc([worm[-1], (worm[-1][0] + (j * 2 - 1) * 3, worm[-1][1] + 4)]), fill=(214, 240, 224, 255), width=max(1, int(0.9 * S)))
    return im


def undertaker_top(rnd):
    L = 190
    fins = [[(108, 196), (92, 218), (112, 212), (132, 218), (116, 196)],
            [(100, 74), (64, 104), (70, 112), (100, 92)], [(124, 74), (160, 104), (154, 112), (124, 92)]]
    im = top_fish(L, [26, 36, 34, 26, 16, 8], UB, (96, 84, 72, 255), fins, rnd)
    d = ImageDraw.Draw(im)
    body = [(112 + (36 if i < 16 else -36), 30 + i * 6) for i in range(32)]
    sc_l = new(); sd = ImageDraw.Draw(sc_l)
    for k in range(22):
        x, y = rnd.uniform(86, 138), rnd.uniform(40, 190)
        a = rnd.uniform(0, math.pi)
        sd.line(sc([(x, y), (x + math.cos(a) * 9, y + math.sin(a) * 9)]), fill=(226, 220, 204, 210), width=max(1, int(1 * S)))
    a = ImageChops.multiply(sc_l.split()[3], im.split()[3]); sc_l.putalpha(a); im.alpha_composite(sc_l)
    d = ImageDraw.Draw(im)
    for (x, y, ang) in ((104, 90, 2.6), (122, 120, 0.4), (108, 150, 2.9)):
        harpoon(d, (x, y), ang, 26, 0, True)
    for ex in (98, 126):                                                   # the worms hanging from its eyes, seen from above
        glowdot(im, ex, 30, 6, (180, 255, 220, 110), 3)
        d = ImageDraw.Draw(im)
        d.line(sc(spline([(ex, 38), (ex + (ex - 112) * 0.2, 26), (ex, 16)], 6)), fill=OL, width=int(3 * S))
        d.line(sc(spline([(ex, 38), (ex + (ex - 112) * 0.2, 26), (ex, 16)], 6)), fill=(214, 240, 224, 255), width=int(1.8 * S))
    return im


def harpoon_trophy():
    R = 128
    rnd = random.Random(7801)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(10, 100), (118, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for x in (24, 104):                                                   # the whalebone uprights
        d.polygon(sc([(x - 5, 112), (x + 5, 112), (x + 3, 30), (x - 3, 30)]), fill=(226, 214, 186, 255), outline=OL)
        for y in range(40, 110, 12):
            d.line(sc([(x - 3, y), (x + 3, y + 2)]), fill=(186, 172, 140, 255), width=max(1, int(0.8 * S)))
    d.polygon(sc([(14, 112), (114, 112), (110, 118), (18, 118)]), fill=(200, 186, 156, 255), outline=OL)
    for y in (46, 92):                                                    # the cross bars, lashed
        d.rectangle(sc([(20, y - 2.6), (108, y + 2.6)]), fill=(200, 186, 156, 255), outline=OL)
    kinds = [(0, (70, 46, 28)), (0, (60, 40, 26)), (1, (150, 140, 130)), (0, (84, 60, 36)), (2, (170, 166, 160)), (1, (140, 130, 120)), (0, (52, 36, 22)), (2, (180, 176, 170)), (1, (130, 120, 110))]
    for k, (kind, col) in enumerate(kinds):                               # the harpoons, a dozen makes, leaned in the rack
        x0 = 28 + k * 9.4
        a = -math.pi / 2 + (k - 4) * 0.035
        L = 92 + rnd.uniform(-6, 6)
        base = (x0, 114)
        tip = (x0 + math.cos(a) * L, 114 + math.sin(a) * L)
        d.line(sc([base, tip]), fill=OL, width=int(3.4 * S))
        d.line(sc([base, tip]), fill=col + (255,), width=int(2 * S))
        hx, hy = tip
        if kind == 0:                                                     # a hand-hammered iron barb, rusted black
            d.polygon(sc([(hx - 4, hy + 6), (hx, hy - 8), (hx + 4, hy + 6), (hx, hy + 2)]), fill=(60, 44, 36, 255), outline=OL)
            d.line(sc([(hx - 4, hy + 6), (hx - 6, hy + 12)]), fill=(120, 60, 30, 255), width=int(1 * S))
        elif kind == 1:                                                   # a toggle head
            d.polygon(sc([(hx - 2, hy + 4), (hx, hy - 9), (hx + 2, hy + 4)]), fill=(130, 120, 112, 255), outline=OL)
            d.line(sc([(hx - 5, hy + 2), (hx + 5, hy - 1)]), fill=OL, width=int(1.6 * S))
        else:                                                             # a modern steel head, still bright under the rust
            d.polygon(sc([(hx - 3.4, hy + 4), (hx, hy - 10), (hx + 3.4, hy + 4)]), fill=(214, 220, 226, 255), outline=OL)
            d.ellipse(sc([(hx - 1.4, hy - 2), (hx + 1.4, hy + 1)]), fill=(150, 80, 40, 255))
        d.line(sc([(x0 - 2, 92), (x0 + 2, 94)]), fill=(150, 130, 90, 255), width=int(1.2 * S))      # the lashing
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def hakarl():
    rnd = random.Random(7802)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).polygon(sc([(12, 76), (88, 58), (108, 98), (30, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(10, 70), (86, 52), (104, 92), (28, 112)]), fill=(120, 84, 54, 255), outline=OL)     # a wooden board
    for k in range(4):
        d.line(sc([(16 + k * 3, 78 + k * 8), (90 + k * 3, 60 + k * 8)]), fill=(100, 70, 44, 255), width=max(1, int(0.8 * S)))
    for (x, y) in ((30, 76), (48, 70), (66, 64), (36, 92), (54, 86), (72, 80)):
        s = 12
        d.polygon(sc([(x, y + 4), (x + s, y + 4), (x + s, y + s + 2), (x, y + s + 2)]), fill=(226, 214, 176, 255), outline=OL)   # pale cured cubes
        d.polygon(sc([(x, y + 4), (x + 4, y), (x + s + 4, y), (x + s, y + 4)]), fill=(244, 236, 206, 255), outline=OL)
        d.polygon(sc([(x + s, y + 4), (x + s + 4, y), (x + s + 4, y + s - 2), (x + s, y + s + 2)]), fill=(196, 178, 136, 255), outline=OL)
        d.line(sc([(x + 1, y + 6), (x + s - 1, y + 6)]), fill=(176, 140, 90, 255), width=max(1, int(0.8 * S)))       # the crust
        d.line(sc([(x + s / 2 + 2, y + 2), (x + s / 2 + 4, y - 10)]), fill=OL, width=int(1.6 * S))                     # a toothpick
        d.line(sc([(x + s / 2 + 2, y + 2), (x + s / 2 + 4, y - 10)]), fill=(230, 210, 160, 255), width=max(1, int(0.8 * S)))
    d.polygon(sc([(98, 40), (116, 40), (114, 70), (100, 70)]), fill=(214, 232, 240, 150), outline=OL)   # the glass of clear spirit
    d.line(sc([(100, 50), (114, 50)]), fill=(240, 250, 255, 220), width=max(1, int(0.8 * S)))
    d.line(sc([(102, 44), (102, 66)]), fill=(255, 255, 255, 200), width=max(1, int(0.8 * S)))
    dsave(im, 'SignatureUndertaker')


def boiled():
    rnd = random.Random(7803)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 32), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 28), (116, 116)]), fill=(70, 80, 92, 255), outline=OL, width=int(1.2 * S))      # a deep grey bowl
    d.ellipse(sc([(20, 34), (108, 106)]), fill=(206, 214, 210, 255))                                   # the clear third water
    d.ellipse(sc([(24, 38), (104, 102)]), fill=(222, 228, 222, 255))
    for (x, y, r) in ((48, 62, 11), (70, 58, 12), (58, 80, 12), (82, 78, 10), (40, 82, 9)):        # the white chunks
        d.rounded_rectangle(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), radius=4 * S, fill=(246, 244, 236, 255), outline=OL)
        for j in range(3):
            d.line(sc([(x - r * 0.7, y - r * 0.4 + j * r * 0.4), (x + r * 0.7, y - r * 0.5 + j * r * 0.4)]), fill=(214, 208, 196, 255), width=max(1, int(0.8 * S)))
    for k in range(14):                                                   # dill
        x, y = rnd.uniform(34, 94), rnd.uniform(46, 92)
        for j in range(3):
            a = rnd.uniform(0, math.pi * 2)
            d.line(sc([(x, y), (x + math.cos(a) * 4, y + math.sin(a) * 4)]), fill=(70, 130, 60, 255), width=max(1, int(0.8 * S)))
    st = dnew(); std = ImageDraw.Draw(st)                                 # steam
    for k in range(3):
        x0 = 46 + k * 18
        std.line(sc([(x0 + math.sin(j * 0.7 + k) * 3, 40 - j * 4) for j in range(8)]), fill=(255, 255, 255, 120), width=int(2.4 * S))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.4 * S)))
    dsave(im, 'SignatureUndertakerBoiled')


save_all('Fish_Pit_Undertaker', undertaker_side(random.Random(7800)), undertaker_top(random.Random(7800)))
harpoon_trophy().save(os.path.join(T, 'Cesspit', 'PitUndertakerHarpoons.png'))
hakarl()
boiled()
print('ok')
