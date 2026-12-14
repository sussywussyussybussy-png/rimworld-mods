# The stratum's new life, LII (PitStratumLifeLII.cs): the matinee idol of the drowned theatre (a Moorish idol, banded
# white, black and yellow, its dorsal streamer trailing like a scarf, an orange saddle on its long snout), the metronome
# squirrelfish of the drowned clockworks (red with silver stripes, a great black eye, white-tipped spines), the star
# puffer of the drowned observatory (round, pale, freckled black, with faint lines between the spots like constellations)
# and the nurse discus of the drowned nursery (a round brown-orange disc wormed with turquoise, its fry clinging to it).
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




def coin(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(214, 170, 60, 255), outline=OL, width=max(1, int(0.8 * S)))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), outline=(250, 220, 120, 255), width=max(1, int(0.7 * S)))
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 200, 260, fill=(255, 250, 220, 255), width=max(1, int(0.8 * S)))



def disc(cx, cy, rx, ry, n=90, pinch=0.0):
    return [(cx + math.cos(t) * rx * (1.0 + pinch * math.cos(t)), cy + math.sin(t) * ry) for t in [i * 2 * math.pi / n for i in range(n)]]


# ---------------- the matinee idol
def idol_side():
    rnd = random.Random(5201)
    cx, cy = 104, 116
    body = disc(cx, cy, 46, 50, pinch=-0.08)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(62, 108), (40, 94), (30, 98), (36, 116), (30, 134), (40, 138), (62, 124)]), fill=(20, 20, 22, 255))      # the black tail
    fd.polygon(sc([(84, 70), (100, 50), (116, 56), (140, 82), (110, 76)]), fill=(240, 240, 232, 255))                          # the dorsal, rising
    fd.polygon(sc([(84, 160), (104, 186), (126, 178), (138, 150), (110, 158)]), fill=(250, 210, 60, 255))                     # the anal fin
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    streamer = spline([(102, 52), (86, 34), (62, 30), (36, 40), (18, 56)], 10)                                                 # the long streamer, a scarf
    d.line(sc(streamer), fill=OL, width=int(4.4 * S))
    d.line(sc(streamer), fill=(246, 246, 240, 255), width=int(2.6 * S))
    d.line(sc([(30, 98), (36, 116), (30, 134)]), fill=(240, 240, 232, 255), width=int(1.6 * S))                                # the tail's white edge
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=(244, 242, 232, 255))
    im.alpha_composite(outlined(b, 1.0))
    bd = new(); bdd = ImageDraw.Draw(bd)
    bdd.polygon(sc([(118, 50), (138, 50), (134, 190), (114, 190)]), fill=(20, 20, 22, 255))                                   # the black band through the eye
    bdd.polygon(sc([(70, 50), (92, 50), (88, 190), (66, 190)]), fill=(20, 20, 22, 255))                                       # the rear black band
    bdd.polygon(sc([(50, 50), (70, 50), (66, 190), (46, 190)]), fill=(250, 210, 60, 255))                                     # yellow at the tail end
    bdd.polygon(sc([(92, 50), (118, 50), (114, 190), (88, 190)]), fill=(250, 226, 120, 140))                                  # a yellow wash in the middle
    im.alpha_composite(clip_to(bd.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 50, cy + 20), (cx + 50, cy + 70)]), fill=(150, 150, 140, 120))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(8 * S)), body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(144, 106), (168, 113), (169, 119), (144, 126)]), fill=(240, 240, 232, 255), outline=OL)                    # the long snout
    d.polygon(sc([(144, 106), (158, 110), (158, 122), (144, 126)]), fill=(240, 130, 40, 255), outline=OL)                     # the orange saddle on it
    d.line(sc([(160, 116), (169, 116)]), fill=OL, width=int(1 * S))
    d.polygon(sc([(122, 128), (104, 140), (124, 138)]), fill=(240, 240, 232, 230), outline=OL)                                 # the pectoral
    eye(d, 134, 104, 5, iris=(200, 160, 40, 255))
    d.ellipse(sc([(132, 102), (135, 105)]), fill=(255, 255, 255, 230))
    return im


def idol_top(rnd):
    L = 150
    fins = [[(108, 180), (94, 204), (112, 198), (130, 204), (116, 180)],
            [(106, 94), (84, 106), (104, 110)], [(118, 94), (140, 106), (120, 110)]]
    im = top_fish(L, [4, 8, 9, 8, 6, 3], (244, 242, 232, 255), (20, 20, 22, 255), fins, rnd, eyes=[(107, 60, 3.6), (117, 60, 3.6)], eyecol=(200, 160, 40, 255))
    d = ImageDraw.Draw(im)
    for y in (64, 120):
        d.line(sc([(104, y), (120, y)]), fill=(20, 20, 22, 255), width=int(7 * S))
    d.line(sc([(106, 150), (118, 150)]), fill=(250, 210, 60, 255), width=int(8 * S))
    d.polygon(sc([(109, 40), (115, 40), (114, 22), (110, 22)]), fill=(240, 130, 40, 255), outline=OL)
    d.line(sc(spline([(112, 84), (124, 120), (106, 160), (118, 200)], 8)), fill=OL, width=int(3.4 * S))      # the streamer trailing over its back
    d.line(sc(spline([(112, 84), (124, 120), (106, 160), (118, 200)], 8)), fill=(246, 246, 240, 255), width=int(2 * S))
    return im


# ---------------- the metronome squirrelfish
SQ, SQB, SQL = (214, 50, 44, 255), (130, 20, 22, 255), (250, 170, 150, 255)


def squirrel_side():
    rnd = random.Random(5202)
    spine = [(40 + t * 5.0, 114) for t in range(30)]
    ws = [12, 30, 44, 52, 50, 38, 18]
    fins = [fpoly(spline([(66, 100), (110, 90), (150, 92)], 8), [(146, 76), (120, 64), (96, 66), (72, 78), (58, 94)]),    # the spiny dorsal
            fpoly([(66, 130), (100, 138)], [(94, 154), (72, 150), (56, 136)]),                                            # the anal
            [(46, 108), (22, 86), (14, 90), (28, 114), (14, 138), (22, 142), (46, 120)]]                                 # the forked tail
    im, top, bot, body = side_fish(spine, ws, SQ, SQB, SQL, fins, (230, 80, 64, 235), nose=0.18)
    st = new(); std = ImageDraw.Draw(st)
    for k in range(5):                                                    # the silver stripes
        y = 88 + k * 10
        std.line(sc([(40, y + 2), (110, y), (186, y - 2)]), fill=(240, 220, 214, 170), width=int(2 * S))
    im.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    d = ImageDraw.Draw(im)
    for k in range(10):                                                   # white-tipped spines
        x = 66 + k * 9
        y0 = min(top, key=lambda q: abs(q[0] - x))[1] + 2
        tip = (x - 4, y0 - 22 - math.sin(k / 9 * math.pi) * 10)
        d.line(sc([(x, y0), tip]), fill=OL, width=int(1.8 * S))
        d.line(sc([(x, y0), tip]), fill=(250, 240, 236, 255), width=int(0.8 * S))
    d.polygon(sc([(142, 122), (124, 132), (128, 120)]), fill=(240, 120, 100, 230), outline=OL)
    d.line(sc([(160, 96), (156, 130)]), fill=SQB, width=int(1.4 * S))     # the gill cover's edge, with its spine
    d.line(sc([(158, 126), (148, 132)]), fill=OL, width=int(1.4 * S))
    eye(d, 174, 106, 9, iris=(20, 14, 14, 255))                           # the great black eye for the dark
    d.ellipse(sc([(169, 101), (174, 106)]), fill=(255, 255, 255, 230))
    d.line(sc([(186, 120), (192, 118)]), fill=OL, width=int(1.4 * S))
    for k in range(3):                                                    # its clicks, keeping time
        a = -0.6 + k * 0.6
        d.arc(sc([(194 - 6 - k * 5, 118 - 6 - k * 5), (194 + 6 + k * 5, 118 + 6 + k * 5)]), -30, 30, fill=(255, 230, 160, 220 - k * 50), width=max(1, int(1 * S)))
    return im


def squirrel_top(rnd):
    L = 150
    fins = [[(108, 178), (92, 206), (112, 196), (132, 206), (116, 178)],
            [(104, 84), (80, 100), (100, 104)], [(120, 84), (144, 100), (124, 104)]]
    im = top_fish(L, [10, 16, 16, 13, 9, 5], SQ, (230, 80, 64, 255), fins, rnd, eyes=[(102, 52, 6.0), (122, 52, 6.0)], eyecol=(20, 14, 14, 255))
    d = ImageDraw.Draw(im)
    for k in range(10):
        d.line(sc([(112, 70 + k * 8), (112 + (k % 2 * 2 - 1) * 6, 66 + k * 8)]), fill=(250, 240, 236, 255), width=max(1, int(0.9 * S)))
    return im


# ---------------- the star puffer
PU, PUL, PUD = (214, 212, 196, 255), (246, 244, 232, 255), (150, 146, 128, 255)


def puffer_side():
    rnd = random.Random(5203)
    cx, cy = 110, 114
    body = disc(cx, cy, 64, 52, pinch=0.1)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(50, 108), (26, 96), (20, 114), (26, 132), (50, 120)]), fill=(180, 176, 160, 235))                        # the rounded tail
    fd.polygon(sc([(66, 70), (58, 52), (78, 60), (82, 72)]), fill=(180, 176, 160, 235))                                      # the little dorsal, set far back
    fd.polygon(sc([(66, 158), (58, 176), (78, 168), (82, 156)]), fill=(180, 176, 160, 235))
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=PU)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 70, cy - 70), (cx + 70, cy - 20)]), fill=PUD)
    sd.ellipse(sc([(cx - 56, cy + 14), (cx + 56, cy + 70)]), fill=PUL)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(10 * S)), body))
    sp = new(); spd = ImageDraw.Draw(sp)
    stars = []
    for k in range(70):                                                   # black freckles all over
        a, rr = rnd.uniform(0, 2 * math.pi), math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * rr * 62, cy + math.sin(a) * rr * 50
        if x > 150 and abs(y - 104) < 10: continue                        # keep the eye clear
        r = rnd.uniform(1.4, 3.2)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(26, 24, 30, 255))
        stars.append((x, y))
    for (i, j) in ((0, 5), (5, 9), (9, 14), (30, 33), (33, 37), (37, 41)):    # and between some, the faint lines of constellations
        if j < len(stars): spd.line(sc([stars[i], stars[j]]), fill=(240, 240, 255, 150), width=max(1, int(0.7 * S)))
    im.alpha_composite(clip_to(sp, body))
    for (x, y) in stars[:6]:                                              # a few of them twinkle
        glowdot(im, x, y, 3, (220, 230, 255, 160), 2)
    d = ImageDraw.Draw(im)
    for k in range(14):                                                   # the little prickles of a puffer, laid flat
        a = -1.2 + k * 0.18
        x, y = cx + math.cos(a) * 64, cy + math.sin(a) * 52
        d.line(sc([(x, y), (x + math.cos(a) * 3, y + math.sin(a) * 3)]), fill=OL, width=max(1, int(0.8 * S)))
    d.polygon(sc([(138, 124), (124, 136), (128, 120)]), fill=(200, 196, 180, 230), outline=OL)                                # the pectoral
    d.chord(sc([(166, 112), (180, 124)]), 270, 90, fill=(236, 230, 210, 255), outline=OL)                                     # the beak
    d.line(sc([(173, 118), (180, 118)]), fill=OL, width=int(1 * S))
    eye(d, 156, 102, 6.4, iris=(60, 140, 120, 255))
    d.ellipse(sc([(153, 99), (157, 103)]), fill=(255, 255, 255, 230))
    return im


def puffer_top(rnd):
    L = 140
    fins = [[(104, 176), (92, 198), (112, 192), (132, 198), (120, 176)],
            [(94, 92), (72, 104), (92, 110)], [(130, 92), (152, 104), (132, 110)]]
    im = top_fish(L, [40, 58, 58, 46, 28, 12], PU, (180, 176, 160, 255), fins, rnd, eyes=[(96, 60, 5.0), (128, 60, 5.0)], eyecol=(60, 140, 120, 255))
    sp = new(); d = ImageDraw.Draw(sp)
    pts = []
    for k in range(50):
        x, y = 112 + rnd.uniform(-42, 42), rnd.uniform(70, 166)
        r = rnd.uniform(1.2, 2.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(26, 24, 30, 255))
        pts.append((x, y))
    for i in range(0, 12, 2):
        d.line(sc([pts[i], pts[i + 1]]), fill=(240, 240, 255, 150), width=max(1, int(0.6 * S)))
    mask = new(); ImageDraw.Draw(mask).ellipse(sc([(112 - 44, 50), (112 + 44, 170)]), fill=(255, 255, 255, 255))
    a = ImageChops.multiply(ImageChops.multiply(sp.split()[3], mask.split()[3]), im.split()[3])
    sp.putalpha(a)
    im.alpha_composite(sp)
    return im


# ---------------- the nurse discus
DI, DID, DIL = (196, 110, 52, 255), (130, 64, 30, 255), (236, 170, 110, 255)


def fry(d, x, y, s, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(x + (u * ca - v * sa) * s, y + (u * sa + v * ca) * s) for (u, v) in ((4, 0), (1.5, -1.6), (-2, -1.2), (-4, -2), (-3.4, 0), (-4, 2), (-2, 1.2), (1.5, 1.6))]
    d.polygon(sc(pts), fill=(200, 190, 170, 255), outline=OL)
    d.ellipse(sc([(x + (2 * ca) * s - 0.9 * s, y + (2 * sa) * s - 0.9 * s), (x + (2 * ca) * s + 0.9 * s, y + (2 * sa) * s + 0.9 * s)]), fill=(20, 20, 20, 255))


def discus_side():
    rnd = random.Random(5204)
    cx, cy = 112, 114
    body = disc(cx, cy, 58, 58)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(56, 108), (34, 96), (30, 114), (34, 132), (56, 120)]), fill=(170, 90, 44, 235))                           # the fan tail
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(disc(cx, cy, 62, 63)), fill=(160, 84, 40, 255))                                    # the fins round the disc, a rim
    im.alpha_composite(outlined(b, 1.0))
    b2 = new(); ImageDraw.Draw(b2).polygon(sc(body), fill=DI)
    im.alpha_composite(b2)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 70, cy - 76), (cx + 70, cy - 24)]), fill=DID)
    sd.ellipse(sc([(cx - 50, cy + 20), (cx + 50, cy + 70)]), fill=DIL)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(10 * S)), body))
    wl = new(); wd = ImageDraw.Draw(wl)
    for k in range(9):                                                    # wavy turquoise lines across the disc
        y = cy - 52 + k * 13
        wd.line(sc([(cx - 62 + j * 8, y + math.sin(j * 0.8 + k * 1.3) * 3.6) for j in range(17)]), fill=(60, 190, 200, 230), width=int(1.8 * S))
    for k in range(7):                                                    # and the faint dark bars
        x = cx - 46 + k * 15
        wd.line(sc([(x, cy - 60), (x, cy + 60)]), fill=(110, 50, 24, 90), width=int(4 * S))
    im.alpha_composite(clip_to(wl, body))
    d = ImageDraw.Draw(im)
    for k in range(22):                                                   # the rim fins' rays
        a = k * 2 * math.pi / 22
        if abs(math.cos(a) - 1) < 0.25: continue
        d.line(sc([(cx + math.cos(a) * 58, cy + math.sin(a) * 58), (cx + math.cos(a) * 62, cy + math.sin(a) * 63)]), fill=(100, 50, 24, 200), width=max(1, int(0.7 * S)))
    d.polygon(sc([(140, 124), (124, 136), (128, 120)]), fill=(220, 150, 90, 230), outline=OL)
    eye(d, 158, 104, 5.6, iris=(210, 40, 30, 255))                        # the red eye
    d.ellipse(sc([(156, 102), (159, 105)]), fill=(255, 255, 255, 230))
    d.line(sc([(166, 116), (171, 115)]), fill=OL, width=int(1.4 * S))
    for (x, y, a) in ((104, 92, 0.3), (92, 120, -0.2), (120, 134, 0.1), (78, 102, 0.4), (110, 112, -0.1)):    # its fry, grazing on its sides
        fry(d, x, y, 2.2, a + math.pi)
    return im


def discus_top(rnd):
    L = 140
    fins = [[(108, 176), (94, 198), (112, 192), (130, 198), (116, 176)],
            [(106, 88), (84, 102), (104, 106)], [(118, 88), (140, 102), (120, 106)]]
    im = top_fish(L, [6, 9, 10, 9, 7, 4], DI, (160, 84, 40, 255), fins, rnd, eyes=[(106, 52, 3.6), (118, 52, 3.6)], eyecol=(210, 40, 30, 255))
    d = ImageDraw.Draw(im)
    for k in range(6):
        y = 70 + k * 16
        d.line(sc([(106, y), (118, y + 3)]), fill=(60, 190, 200, 230), width=int(1.6 * S))
    for (x, y, a) in ((96, 96, 0.4), (128, 120, -0.3), (98, 140, 0.2)):
        fry(d, x, y, 2.2, a - math.pi / 2)
    return im


r = random.Random(5200)
save_all('Fish_Pit_MatineeIdol', idol_side(), idol_top(r))
save_all('Fish_Pit_MetronomeSquirrelfish', squirrel_side(), squirrel_top(r))
save_all('Fish_Pit_StarPuffer', puffer_side(), puffer_top(r))
save_all('Fish_Pit_NurseDiscus', discus_side(), discus_top(r))
print('ok')
