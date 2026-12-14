# The stratum's new life, LIII (PitStratumLifeLIII.cs): the franked remora of the sea's post office (a slim remora with
# the ribbed sucker on its head, cancellation marks and a round postmark stamped down its side, a parcel tied with string
# stuck to its sucker), the strongman grouper of the drowned fairground (a great mottled grouper with thick lips and a
# red and white striped band like a strongman's leotard), the zebra shark of the drowned menagerie (pale tan with dark
# spots, ridges down its back and a tail as long as its body) and the signalman jack of the drowned railway station (a
# steep-headed silver trevally with a yellow tail, its scutes in a dark row like sleepers, red and green lamps in its eyes).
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


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


# ---------------- the franked remora
RM, RMB, RML = (150, 138, 120, 255), (80, 72, 62, 255), (214, 206, 190, 255)


def remora_side():
    rnd = random.Random(5301)
    spine = [(30 + t * 5.6, 116) for t in range(30)]
    ws = [6, 14, 20, 24, 24, 22, 16]
    top0, bot0 = nosed(spine, ws, 0.18)
    fins = [fpoly([at(top0, 60), at(top0, 110)], [(104, at(top0, 104)[1] - 14), (64, at(top0, 64)[1] - 12)]),
            fpoly([at(bot0, 110), at(bot0, 60)], [(64, at(bot0, 64)[1] + 12), (104, at(bot0, 104)[1] + 14)]),
            [(36, 112), (14, 92), (8, 96), (20, 116), (8, 136), (14, 140), (36, 120)],
            [(at(bot0, 150)[0], at(bot0, 150)[1] - 2), (at(bot0, 136)[0], at(bot0, 136)[1] - 2), (128, at(bot0, 136)[1] + 12)]]
    im, top, bot, body = side_fish(spine, ws, RM, RMB, RML, fins, (130, 118, 102, 240), nose=0.18)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(40, 116), (186, 116)]), fill=(70, 60, 50, 200), width=int(3 * S))        # the dark side stripe
    for k in range(5):                                                    # the cancellation's wavy lines
        y = 104 + k * 5
        sd.line(sc([(70 + j * 4, y + math.sin(j * 0.9) * 1.6) for j in range(14)]), fill=(40, 40, 60, 170), width=max(1, int(0.9 * S)))
    sd.ellipse(sc([(118, 102), (144, 128)]), outline=(40, 40, 60, 200), width=max(1, int(1.2 * S)))       # the round postmark
    sd.ellipse(sc([(122, 106), (140, 124)]), outline=(40, 40, 60, 160), width=max(1, int(0.7 * S)))
    sd.line(sc([(124, 115), (138, 115)]), fill=(40, 40, 60, 170), width=max(1, int(0.8 * S)))
    im.alpha_composite(clip_to(st, body))
    d = ImageDraw.Draw(im)
    tp = [q for q in top if 150 < q[0] < 190]                              # the ribbed sucker on top of its head
    if tp:
        d.polygon(sc([(q[0], q[1] - 4) for q in tp] + [(q[0], q[1] + 1) for q in reversed(tp)]), fill=(120, 110, 96, 255), outline=OL)
        for q in tp[::2]: d.line(sc([(q[0], q[1] - 4), (q[0], q[1] + 1)]), fill=OL, width=max(1, int(0.7 * S)))
    px, py = 168, (tp[len(tp) // 2][1] if tp else 100) - 4               # the parcel stuck to it, tied with string
    d.rectangle(sc([(px - 12, py - 16), (px + 12, py)]), fill=(196, 160, 110, 255), outline=OL)
    d.line(sc([(px, py - 16), (px, py)]), fill=(240, 230, 200, 255), width=int(1.2 * S))
    d.line(sc([(px - 12, py - 8), (px + 12, py - 8)]), fill=(240, 230, 200, 255), width=int(1.2 * S))
    d.rectangle(sc([(px + 4, py - 14), (px + 10, py - 10)]), fill=(200, 60, 60, 255))      # a stamp
    d.line(sc([(196, 120), (204, 118)]), fill=OL, width=int(1.4 * S))
    eye(d, 186, 112, 3.6, iris=(200, 160, 60, 255))
    return im


def remora_top(rnd):
    L = 160
    fins = [[(108, 186), (94, 206), (112, 200), (130, 206), (116, 186)],
            [(102, 74), (84, 90), (100, 94)], [(122, 74), (140, 90), (124, 94)]]
    im = top_fish(L, [10, 14, 13, 11, 8, 4], RM, (130, 118, 102, 255), fins, rnd, eyes=[(103, 44, 3.2), (121, 44, 3.2)], eyecol=(200, 160, 60, 255))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(104, 34), (120, 70)]), fill=(120, 110, 96, 255), outline=OL)       # the sucker, from above
    for k in range(8):
        d.line(sc([(106, 38 + k * 4), (118, 38 + k * 4)]), fill=OL, width=max(1, int(0.7 * S)))
    d.rectangle(sc([(100, 44), (124, 62)]), fill=(196, 160, 110, 255), outline=OL)
    d.line(sc([(112, 44), (112, 62)]), fill=(240, 230, 200, 255), width=int(1.2 * S))
    return im


# ---------------- the strongman grouper
GR, GRB, GRL = (140, 110, 80, 255), (80, 60, 44, 255), (210, 190, 160, 255)


def grouper_side():
    rnd = random.Random(5302)
    spine = [(34 + t * 5.6, 114) for t in range(30)]
    ws = [16, 32, 46, 54, 56, 54, 40]
    top0, bot0 = nosed(spine, ws, 0.22)
    fins = [fpoly([at(top0, 70), at(top0, 150)], [(146, at(top0, 146)[1] - 14), (100, at(top0, 100)[1] - 18), (72, at(top0, 72)[1] - 14)]),
            fpoly([at(bot0, 100), at(bot0, 70)], [(70, at(bot0, 70)[1] + 14), (96, at(bot0, 96)[1] + 16)]),
            [(40, 104), (14, 84), (10, 114), (14, 144), (40, 124)],
            [(at(bot0, 154)[0], at(bot0, 154)[1] - 6), (at(bot0, 136)[0], at(bot0, 136)[1] - 6), (124, at(bot0, 136)[1] + 18)]]
    im, top, bot, body = side_fish(spine, ws, GR, GRB, GRL, fins, (120, 92, 64, 240), nose=0.22)
    mottle(im, body, rnd, 50, [(90, 66, 46, 170), (170, 140, 104, 140)], 3, 7)
    bd = new(); bdd = ImageDraw.Draw(bd)                                  # the strongman's striped band
    for k in range(6):
        x = 110 + k * 7
        bdd.polygon(sc([(x, 50), (x + 7, 50), (x + 3, 190), (x - 4, 190)]), fill=(210, 50, 50, 230) if k % 2 == 0 else (244, 240, 230, 230))
    im.alpha_composite(clip_to(bd, body))
    d = ImageDraw.Draw(im)
    for k in range(12):                                                   # spines in the dorsal
        x = 74 + k * 6.6
        y0 = at(top0, x)[1]
        d.line(sc([(x, y0), (x - 2, y0 - 14 - math.sin(k / 11 * math.pi) * 4)]), fill=OL, width=max(1, int(1 * S)))
    fx = max(q[0] for q in top0)
    d.polygon(sc([(fx - 22, 120), (fx + 2, 116), (fx + 6, 124), (fx - 18, 132)]), fill=(196, 150, 120, 255), outline=OL)     # the thick lips
    d.line(sc([(fx - 20, 124), (fx + 4, 122)]), fill=OL, width=int(1.4 * S))
    eye(d, fx - 30, 100, 5, iris=(140, 100, 30, 255))
    d.ellipse(sc([(fx - 32, 98), (fx - 29, 101)]), fill=(255, 255, 255, 230))
    return im


def grouper_top(rnd):
    L = 170
    fins = [[(104, 192), (88, 214), (112, 206), (136, 214), (120, 192)],
            [(92, 80), (62, 104), (70, 112), (94, 98)], [(132, 80), (162, 104), (154, 112), (130, 98)]]
    im = top_fish(L, [34, 42, 40, 32, 20, 10], GR, (120, 92, 64, 255), fins, rnd, eyes=[(96, 52, 4.2), (128, 52, 4.2)], eyecol=(140, 100, 30, 255))
    d = ImageDraw.Draw(im)
    for k in range(4):
        d.line(sc([(84, 108 + k * 6), (140, 108 + k * 6)]), fill=(210, 50, 50, 230) if k % 2 == 0 else (244, 240, 230, 230), width=int(5 * S))
    return outlined(im, 0.2)


# ---------------- the zebra shark
ZS, ZSB, ZSL = (214, 196, 160, 255), (150, 132, 100, 255), (236, 226, 204, 255)


def zebra_side():
    rnd = random.Random(5303)
    spine = [(10 + t * 6.6, 118 + math.sin(t / 29 * math.pi) * -2) for t in range(30)]
    ws = [6, 9, 12, 18, 26, 30, 28, 18]
    top0, bot0 = nosed(spine, ws, 0.18)
    fins = [fpoly([at(top0, 120), at(top0, 140)], [(134, at(top0, 134)[1] - 18), (120, at(top0, 120)[1] - 14)]),
            fpoly([at(top0, 92), at(top0, 104)], [(100, at(top0, 100)[1] - 10), (92, at(top0, 92)[1] - 8)]),
            [(at(bot0, 170)[0], at(bot0, 170)[1] - 4), (at(bot0, 154)[0], at(bot0, 154)[1] - 4), (140, at(bot0, 154)[1] + 18), (156, at(bot0, 164)[1] + 14)],
            [(at(bot0, 118)[0], at(bot0, 118)[1] - 3), (at(bot0, 106)[0], at(bot0, 106)[1] - 3), (102, at(bot0, 106)[1] + 10)],
            fpoly([at(bot0, 70), at(bot0, 10)], [(14, at(bot0, 14)[1] + 8), (60, at(bot0, 60)[1] + 6)])]       # the long low tail fin
    im, top, bot, body = side_fish(spine, ws, ZS, ZSB, ZSL, fins, (196, 176, 140, 240), nose=0.18)
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(70):                                                   # dark spots all over
        x, y = rnd.uniform(14, 200), rnd.uniform(90, 146)
        r = rnd.uniform(1.4, 3.2)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(70, 50, 34, 230))
    im.alpha_composite(clip_to(sp, body))
    rd = new(); rdd = ImageDraw.Draw(rd)                                  # the ridges along its back and sides
    for off in (0, 6):
        rdd.line(sc([(q[0], q[1] + 3 + off) for q in top if q[0] < 190]), fill=(170, 150, 116, 220), width=max(1, int(1.2 * S)))
    im.alpha_composite(clip_to(rd, body))
    d = ImageDraw.Draw(im)
    fx = max(q[0] for q in top0)
    d.line(sc([(fx - 8, 126), (fx - 2, 124)]), fill=OL, width=int(1.4 * S))
    d.line(sc([(fx - 6, 128), (fx - 4, 134)]), fill=OL, width=int(1.2 * S))     # a little barbel
    for k in range(5):
        d.line(sc([(fx - 30 + k * 3.4, 108), (fx - 31 + k * 3.4, 128)]), fill=ZSB, width=max(1, int(0.9 * S)))
    eye(d, fx - 14, 112, 3.2, iris=(60, 40, 30, 255))
    return im


def zebra_top(rnd):
    L = 200
    fins = [[(110, 210), (100, 220), (112, 222), (124, 220), (114, 210)],
            [(98, 70), (64, 100), (72, 108), (100, 88)], [(126, 70), (160, 100), (152, 108), (124, 88)]]
    im = top_fish(L, [20, 28, 22, 12, 8, 6, 5], ZS, (196, 176, 140, 255), fins, rnd, eyes=[(100, 30, 3.0), (124, 30, 3.0)], eyecol=(60, 40, 30, 255))
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(60):
        x, y = 112 + rnd.uniform(-26, 26), rnd.uniform(20, 210)
        r = rnd.uniform(1.2, 2.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(70, 50, 34, 230))
    a = ImageChops.multiply(sp.split()[3], im.split()[3]); sp.putalpha(a); im.alpha_composite(sp)
    return im


# ---------------- the signalman jack
JK, JKB, JKL = (190, 200, 206, 255), (70, 90, 110, 255), (240, 244, 246, 255)


def jack_side():
    rnd = random.Random(5304)
    spine = [(40 + t * 5.0, 114) for t in range(30)]
    ws = [6, 14, 30, 44, 52, 54, 44]
    top0, bot0 = nosed(spine, ws, 0.3)
    fins = [fpoly([at(top0, 80), at(top0, 140)], [(118, at(top0, 118)[1] - 26), (86, at(top0, 86)[1] - 8)]),        # the sickle dorsal
            fpoly([at(bot0, 140), at(bot0, 80)], [(86, at(bot0, 86)[1] + 8), (118, at(bot0, 118)[1] + 24)]),
            [(46, 108), (16, 74), (10, 78), (28, 114), (10, 150), (16, 154), (46, 120)],                                # the forked yellow tail
            [(at(bot0, 160)[0], at(bot0, 160)[1] - 10), (at(bot0, 146)[0], at(bot0, 146)[1] - 10), (112, at(bot0, 146)[1] - 2)]]
    im, top, bot, body = side_fish(spine, ws, JK, JKB, JKL, fins, (190, 196, 200, 240), nose=0.3)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(46, 108), (16, 74), (10, 78), (28, 114), (10, 150), (16, 154), (46, 120)]), fill=(240, 200, 50, 255), outline=OL)
    sc_l = new(); sd = ImageDraw.Draw(sc_l)
    for k in range(14):                                                   # the scutes along the tail, a row like sleepers
        x = 46 + k * 4.6
        sd.rectangle(sc([(x, 112), (x + 3, 118)]), fill=(50, 60, 70, 230))
    sd.line(sc(spline([(100, 114), (140, 104), (170, 96)], 6)), fill=(60, 80, 100, 200), width=max(1, int(1 * S)))
    im.alpha_composite(clip_to(sc_l, body))
    d = ImageDraw.Draw(im)
    fx = max(q[0] for q in top0)
    d.line(sc([(fx - 14, 126), (fx, 122)]), fill=OL, width=int(1.6 * S))
    d.ellipse(sc([(fx - 30, 106), (fx - 26, 110)]), fill=OL)            # the dark spot on the gill cover
    eye(d, fx - 16, 104, 5.4, iris=(30, 30, 30, 255))
    glowdot(im, fx - 18, 102, 3, (255, 70, 60, 200), 1.4)                 # a red lamp in one eye
    glowdot(im, fx - 14, 106, 3, (80, 255, 120, 200), 1.4)                # and a green
    return im


def jack_top(rnd):
    L = 160
    fins = [[(104, 186), (84, 214), (112, 200), (140, 214), (120, 186)],
            [(102, 80), (82, 96), (100, 100)], [(122, 80), (142, 96), (124, 100)]]
    im = top_fish(L, [14, 20, 18, 12, 7, 4], JK, (240, 200, 50, 255), fins, rnd, eyes=[(102, 50, 4.0), (122, 50, 4.0)], eyecol=(30, 30, 30, 255))
    glowdot(im, 102, 50, 3, (255, 70, 60, 200), 1.4)
    glowdot(im, 122, 50, 3, (80, 255, 120, 200), 1.4)
    return im


r = random.Random(5300)
save_all('Fish_Pit_FrankedRemora', remora_side(), remora_top(r))
save_all('Fish_Pit_StrongmanGrouper', grouper_side(), grouper_top(r))
save_all('Fish_Pit_ZebraShark', zebra_side(), zebra_top(r))
save_all('Fish_Pit_SignalmanJack', jack_side(), jack_top(r))
print('ok')
