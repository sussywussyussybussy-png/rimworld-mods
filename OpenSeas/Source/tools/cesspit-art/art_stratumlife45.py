# The stratum's new life, XLV (PitStratumLifeXLV.cs): four creatures by day.
#   Fish_Pit_Whipnose      an anglerfish swimming upside down, dark brown, trailing a lure line four times its length
#                          with a blue light at the end
#   Fish_Pit_Tubeshoulder  a little blunt slate-dark fish with a big eye and a pale tube on its shoulder puffing blue light
#   Fish_Pit_CuskEel       a pale soft pinkish eel-shaped fish, one long fin round the tail, a beard of feelers
#   Fish_Pit_Eurypterid    a sea scorpion from above: a rounded head shield, twelve segments, two broad paddles, a tail spike
#   python art_stratumlife45.py <OpenSeas Textures>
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


# ---- the whipnose: drawn upside down, belly to the top, the lure trailing down and back along the floor
WN, WNL, WND = (84, 58, 46, 255), (130, 96, 76, 255), (44, 30, 26, 255)


def whip_side():
    im = new()
    spine = spline([(214, 70), (196, 66), (176, 68), (156, 72), (138, 76)], 8)
    top, bot, body = side_body(spine, [22, 30, 26, 16, 6])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(140, 76), (118, 62), (122, 90)]), fill=WND)                                   # the tail
    fd.polygon(sc(spline([(166, 82), (156, 98), (146, 96), (150, 82)], 6)), fill=WND)             # the dorsal, hanging down
    fd.polygon(sc(spline([(166, 60), (158, 46), (150, 50), (152, 62)], 6)), fill=WND)             # the anal fin, pointing up
    fd.polygon(sc(spline([(186, 72), (176, 58), (170, 62), (176, 74)], 6)), fill=WN)              # pectoral
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=WN)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=WNL, width=int(8 * S))      # the belly, up, catching what light there is
    gd.line(sc(bot), fill=WND, width=int(8 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the mouth, a long jaw of needle teeth, on the lower side because it is upside down
    od.polygon(sc([(222, 72), (204, 80), (194, 76), (206, 70)]), fill=(30, 18, 18, 255), outline=OL)
    for k in range(5):
        x = 218 - k * 4.5
        od.line(sc([(x, 73 + k * 1.2), (x - 1, 78 + k * 1.2)]), fill=(236, 230, 214, 255), width=int(0.8 * S))
    eye(od, 206, 78, 2.6, iris=(30, 30, 40, 255))
    # the lure: from the snout down to the floor, then all along it
    line = spline([(212, 84), (206, 112), (196, 134), (170, 148), (130, 154), (100, 156), (78, 152)], 14)
    od.line(sc(line), fill=OL, width=int(3.0 * S))
    od.line(sc(line), fill=(170, 136, 110, 255), width=int(1.4 * S))
    glowdot(out, 72, 152, 16, (80, 160, 255, 220), 6)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(66, 146), (78, 158)]), fill=(210, 240, 255, 255), outline=OL)
    for a in (-0.7, 0, 0.7):
        od.line(sc([(67, 152), (67 - 8 * math.cos(a), 152 + 8 * math.sin(a))]), fill=(150, 200, 255, 255), width=int(1.0 * S))
    return out


def whip_top(rnd):
    fins = [spline([(112 - 12, 54), (112 - 28, 70), (112 - 20, 76), (112 - 10, 66)], 6), spline([(112 + 12, 54), (112 + 28, 70), (112 + 20, 76), (112 + 10, 66)], 6), [(112, 104), (112 - 12, 124), (112 + 12, 124)]]
    im = new()
    out = top_fish(84, [26, 32, 26, 16, 8, 3], WN, WND, fins, rnd, eyes=[(112 - 8, 76, 2.2), (112 + 8, 76, 2.2)], eyecol=(30, 30, 40, 255))
    od = ImageDraw.Draw(out)
    line = spline([(112, 70), (120, 50), (106, 24), (116, 4)], 12)
    line = [(x, y + 0) for x, y in line]
    # the lure trails behind it from above, back past the tail and on
    line = spline([(112, 72), (100, 110), (122, 150), (104, 190), (112, 220)], 14)
    od.line(sc(line), fill=OL, width=int(2.2 * S)); od.line(sc(line), fill=(150, 120, 100, 255), width=int(1.0 * S))
    glowdot(out, 112, 218, 9, (80, 160, 255, 200), 4)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(108, 214), (116, 222)]), fill=(200, 236, 255, 255), outline=OL)
    return out


# ---- the tubeshoulder
TS, TSL, TSD = (58, 66, 84, 255), (110, 122, 146, 255), (28, 32, 44, 255)


def tube_side():
    im = new()
    spine = spline([(196, 108), (170, 106), (140, 108), (110, 110), (84, 112)], 8)
    top, bot, body = side_body(spine, [44, 46, 38, 24, 12])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(88, 112), (58, 92), (64, 112), (58, 132)]), fill=TSD)                         # the tail
    fd.polygon(sc(spline([(124, 90), (108, 82), (94, 98), (114, 98)], 6)), fill=TSD)               # dorsal, far back
    fd.polygon(sc(spline([(124, 128), (108, 138), (94, 124), (114, 124)], 6)), fill=TSD)           # anal fin, opposite it
    fd.polygon(sc(spline([(162, 116), (148, 132), (138, 130), (150, 114)], 6)), fill=TS)           # pectoral
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=TS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=TSD, width=int(10 * S)); gd.line(sc(bot), fill=TSL, width=int(8 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for x in range(96, 186, 7):
        for y in range(88, 132, 7):
            sd.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 90, 270, fill=(30, 36, 50, 150), width=int(0.6 * S))
    im.alpha_composite(clip_to(sc_, body))
    out = outlined(im, 1.0)
    # the cloud of blue light from the shoulder tube, puffing up and back
    cl = new(); cd = ImageDraw.Draw(cl)
    for (x, y, r) in [(150, 74, 10), (136, 62, 13), (118, 52, 14), (100, 46, 11)]:
        cd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(90, 170, 255, 150))
    out.alpha_composite(cl.filter(ImageFilter.GaussianBlur(4 * S)))
    dots = new(); dd = ImageDraw.Draw(dots); rnd = random.Random(4552)
    for k in range(40):
        x, y = rnd.uniform(92, 158), rnd.uniform(38, 82)
        rr = rnd.uniform(0.6, 1.5)
        dd.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(200, 236, 255, 230))
    out.alpha_composite(dots)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(156, 96), (162, 84), (158, 80), (152, 92)]), fill=(196, 206, 220, 255), outline=OL)     # the shoulder tube
    od.ellipse(sc([(156, 77), (162, 83)]), fill=(150, 210, 255, 255), outline=OL)
    od.line(sc(spline([(204, 112), (196, 116), (188, 114)], 6)), fill=OL, width=int(1.2 * S))                # the mouth
    eye(od, 184, 102, 9, iris=(20, 30, 50, 255))
    return out


def tube_top(rnd):
    fins = [spline([(112 - 18, 84), (112 - 40, 104), (112 - 32, 112), (112 - 16, 98)], 6), spline([(112 + 18, 84), (112 + 40, 104), (112 + 32, 112), (112 + 16, 98)], 6), [(112, 160), (112 - 18, 184), (112 + 18, 184)]]
    out = top_fish(120, [40, 44, 38, 26, 14, 6], TS, TSD, fins, rnd, eyes=[(112 - 14, 64, 6), (112 + 14, 64, 6)], eyecol=(20, 30, 50, 255))
    for sx in (-1, 1):
        glowdot(out, 112 + sx * 26, 86, 9, (90, 170, 255, 170), 4)
        od = ImageDraw.Draw(out)
        od.ellipse(sc([(112 + sx * 22 - 3, 82), (112 + sx * 22 + 3, 88)]), fill=(196, 206, 220, 255), outline=OL)
    return out


# ---- the cusk eel
CE, CEL, CED = (226, 196, 186, 255), (246, 230, 222, 255), (180, 140, 134, 255)


def cusk_side():
    im = new()
    spine = spline([(206, 108), (180, 104), (150, 106), (116, 112), (80, 116), (46, 116), (14, 112)], 8)
    top, bot, body = side_body(spine, [30, 34, 30, 24, 16, 8, 1.5])
    fl = new(); fd = ImageDraw.Draw(fl)
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top     # make sure top is the upper side
    ftop = [(x, y - 7) for x, y in top[int(len(top) * 0.25):]]
    fbot = [(x, y + 6) for x, y in bot[int(len(bot) * 0.45):]]
    fd.polygon(sc(ftop + [(8, 112)] + top[int(len(top) * 0.25):][::-1]), fill=CED)                 # one long fin over the back
    fd.polygon(sc(fbot + [(8, 112)] + bot[int(len(bot) * 0.45):][::-1]), fill=CED)                 # and under, meeting at the tail
    fd.polygon(sc(spline([(176, 112), (164, 124), (156, 120), (166, 110)], 6)), fill=CE)
    im.alpha_composite(outlined(fl, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=CE)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=CED, width=int(8 * S)); gd.line(sc(bot), fill=CEL, width=int(8 * S))
    gd.line(sc(spline([(196, 106), (140, 108), (60, 116), (20, 113)], 8)), fill=(200, 160, 160, 200), width=int(1.2 * S))   # the lateral line
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for (dx, dy) in [(0, 0), (-4, 2)]:                       # the beard: the pelvic fins, two feelers each, under the chin
        od.line(sc(spline([(196 + dx, 120), (194 + dx, 132 + dy), (188 + dx, 140 + dy)], 6)), fill=OL, width=int(1.6 * S))
        od.line(sc(spline([(196 + dx, 120), (194 + dx, 132 + dy), (188 + dx, 140 + dy)], 6)), fill=CEL, width=int(0.7 * S))
    od.line(sc(spline([(218, 110), (210, 114), (202, 113)], 6)), fill=OL, width=int(1.2 * S))
    eye(od, 206, 102, 2.6, iris=(60, 40, 50, 255))
    return out


def cusk_top(rnd):
    fins = [spline([(112 - 14, 50), (112 - 30, 64), (112 - 22, 70), (112 - 12, 62)], 6), spline([(112 + 14, 50), (112 + 30, 64), (112 + 22, 70), (112 + 12, 62)], 6)]
    out = top_fish(200, [24, 28, 24, 20, 16, 12, 8, 4, 1], CE, CED, fins, rnd, eyes=[(112 - 8, 22, 2.2), (112 + 8, 22, 2.2)], eyecol=(60, 40, 50, 255))
    return out


# ---- the sea scorpion, from above, head at the top
EU, EUL, EUD = (122, 104, 70, 255), (176, 156, 112, 255), (66, 54, 36, 255)


def scorp_top(rnd):
    im = new()
    legs = new(); ld = ImageDraw.Draw(legs)
    for sx in (-1, 1):
        for k, (y, l) in enumerate([(30, 26), (40, 30), (50, 28), (58, 24)]):     # the spiny walking legs, forward
            pts = [(112 + sx * 14, y), (112 + sx * (14 + l * 0.6), y - 6 - k), (112 + sx * (14 + l), y - 2 - k * 3)]
            ld.line(sc(pts), fill=OL, width=int(4 * S)); ld.line(sc(pts), fill=EUD, width=int(2.2 * S))
            for t in (0.4, 0.7):
                x = pts[1][0] + (pts[2][0] - pts[1][0]) * t; yy = pts[1][1] + (pts[2][1] - pts[1][1]) * t
                ld.line(sc([(x, yy), (x + sx * 2, yy - 4)]), fill=OL, width=int(1 * S))
        pad = spline([(112 + sx * 18, 66), (112 + sx * 42, 80), (112 + sx * 60, 102), (112 + sx * 54, 114), (112 + sx * 34, 100), (112 + sx * 18, 76)], 8)
        ld.polygon(sc(pad), fill=EU, outline=OL)                                     # the broad paddles
        ld.line(sc([(112 + sx * 40, 86), (112 + sx * 54, 106)]), fill=EUD, width=int(1 * S))
    im.alpha_composite(outlined(legs, 0.6))
    d = ImageDraw.Draw(im)
    # the body: the head shield, then the segments widening then narrowing, then the spike
    shield = spline([(112, 8), (128, 12), (134, 30), (132, 64), (112, 68), (92, 64), (90, 30), (96, 12)], 8)
    widths = [44, 48, 50, 48, 44, 38, 30, 22, 18, 16, 14, 12]
    y = 66; segs = []
    for w in widths:
        h = 8 if w > 20 else 10
        segs.append([(112 - w / 2, y), (112 + w / 2, y), (112 + w / 2 - 1.5, y + h), (112 - w / 2 + 1.5, y + h)])
        y += h - 0.5
    spike = [(112 - 5, y), (112 + 5, y), (112, y + 28)]
    for s in segs[::-1]:
        d.polygon(sc(s), fill=EU, outline=OL)
    d.polygon(sc(spike), fill=EUD, outline=OL)
    d.polygon(sc(shield), fill=EU, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for s in segs: gd.line(sc([s[0], s[1]]), fill=EUL, width=int(2 * S))
    gd.line(sc([(112, 14), (112, y)]), fill=EUD, width=int(6 * S))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.5 * S)))
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(60):
        x, yy = rnd.uniform(90, 134), rnd.uniform(10, y)
        r = rnd.uniform(0.5, 1.3)
        spd.ellipse(sc([(x - r, yy - r), (x + r, yy + r)]), fill=(60, 48, 32, 170))
    m = new(); md = ImageDraw.Draw(m); md.polygon(sc(shield), fill=(255, 255, 255, 255))
    for s in segs: md.polygon(sc(s), fill=(255, 255, 255, 255))
    im.alpha_composite(clip_to(sp, [] if False else shield))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for sx in (-1, 1):
        od.ellipse(sc([(112 + sx * 12 - 4, 22), (112 + sx * 12 + 4, 32)]), fill=(30, 26, 20, 255), outline=OL)       # the crescent eyes
        od.ellipse(sc([(112 + sx * 12 - 1.5, 24), (112 + sx * 12 + 0.5, 27)]), fill=(220, 210, 180, 255))
    return out


r = random.Random(545)
save_all('Fish_Pit_Whipnose', whip_side(), whip_top(r))
save_all('Fish_Pit_Tubeshoulder', tube_side(), tube_top(r))
save_all('Fish_Pit_CuskEel', cusk_side(), cusk_top(r))
st = scorp_top(r)
save_all('Fish_Pit_Eurypterid', st.rotate(-90, resample=Image.BICUBIC), st)
print('ok')
