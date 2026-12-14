# The stratum's new life, XLIV (PitStratumLifeXLIV.cs): four creatures by day. (The sabretooth fish is drawn by
# art_redraw589.py since redraw 589.)
#   Fish_Pit_Ratfish         a chimaera of the fallen stars: silver-brown, white-spotted, a rabbit snout, huge green eyes,
#                            wing pectorals, a tall first dorsal with its venom spine, a whip tail
#   Fish_Pit_TripodFish      a pale slim fish standing on three long fin rays, its pectoral rays held forward like feelers
#   Fish_Pit_SabretoothFish  a little dark fish with a big head, an upturned silver eye and fangs too long for its face
#   Fish_Pit_Wolffish        a long grey banded fish with an old dog's face and crushing teeth, a dorsal all down its back
#   python art_stratumlife44.py <OpenSeas Textures>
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


# ---- the ratfish
RF, RFL, RFD = (150, 140, 128, 255), (206, 200, 190, 255), (96, 80, 66, 255)


def ratfish_side():
    im = new(); rnd = random.Random(5441)
    spine = spline([(196, 100), (170, 98), (130, 104), (90, 112), (56, 118), (28, 122), (8, 126)], 8)
    top, bot, body = side_body(spine, [36, 38, 30, 20, 10, 4, 1.2])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(150, 84), (138, 44), (128, 46), (122, 86)], 6)), fill=RFD)                     # the tall first dorsal
    fd.polygon(sc(spline([(112, 92), (90, 82), (40, 104), (30, 114), (60, 112)], 6)), fill=RFD)           # the long low second dorsal
    fd.polygon(sc(spline([(150, 112), (126, 150), (96, 162), (108, 140), (128, 118)], 6)), fill=RF)       # the wing pectoral
    fd.polygon(sc(spline([(70, 124), (56, 140), (44, 132), (58, 122)], 6)), fill=RFD)                     # pelvic
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=RF)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=RFD, width=int(12 * S))
    gd.line(sc(bot), fill=RFL, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(34):
        x, y = rnd.uniform(40, 180), rnd.uniform(86, 126)
        r = rnd.uniform(1.2, 2.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 236, 228, 210))
    im.alpha_composite(clip_to(sp, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(146, 86), (150, 40)]), fill=(232, 220, 200, 255), width=int(1.6 * S))                     # the venom spine
    od.line(sc(spline([(172, 92), (160, 102), (176, 118)], 6)), fill=RFD, width=int(0.9 * S))              # the lateral canals on the head
    od.line(sc([(208, 104), (214, 112), (204, 114)]), fill=OL, width=int(1 * S))                           # the rabbit snout
    od.polygon(sc([(198, 112), (204, 112), (203, 116), (199, 116)]), fill=(236, 230, 210, 255), outline=OL)   # tooth plates
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(170, 84), (196, 108)]), fill=(120, 255, 160, 120))
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    od = ImageDraw.Draw(out)
    eye(od, 182, 96, 9, iris=(40, 170, 90, 255))
    return out


def ratfish_top(rnd):
    fins = [spline([(112 - 14, 70), (112 - 58, 110), (112 - 50, 122), (112 - 12, 96)], 6), spline([(112 + 14, 70), (112 + 58, 110), (112 + 50, 122), (112 + 12, 96)], 6)]
    out = top_fish(190, [24, 30, 28, 20, 12, 6, 2, 0.8], RF, RFD, fins, rnd, eyes=[(112 - 11, 34, 6), (112 + 11, 34, 6)], eyecol=(40, 170, 90, 255))
    return out


# ---- the tripod fish
TP, TPD = (214, 210, 200, 255), (150, 146, 140, 255)


def tripod_side():
    im = new(); rnd = random.Random(5442)
    d = ImageDraw.Draw(im)
    for (a, b) in (((120, 110), (110, 196)), ((112, 110), (128, 196)), ((40, 104), (30, 196))):             # the three legs, standing
        d.line(sc([a, b]), fill=OL, width=int(2.8 * S)); d.line(sc([a, b]), fill=TPD, width=int(1.6 * S))
    for k in range(2):                                                                                      # the pectoral rays held forward
        d.line(sc(spline([(160, 92), (186, 70 - k * 8), (214, 64 - k * 10)], 8)), fill=OL, width=int(1.8 * S))
        d.line(sc(spline([(160, 92), (186, 70 - k * 8), (214, 64 - k * 10)], 8)), fill=TP, width=int(0.9 * S))
    spine = spline([(186, 92), (150, 94), (110, 100), (70, 102), (40, 100)], 8)
    top, bot, body = side_body(spine, [16, 22, 18, 12, 6])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(126, 88), (118, 70), (104, 72), (100, 92)], 6)), fill=TPD)
    fd.polygon(sc([(44, 100), (22, 84), (30, 100), (22, 116)]), fill=TPD)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=TP)
    g = new(); ImageDraw.Draw(g).line(sc(top), fill=TPD, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(184, 96), (190, 94)]), fill=OL, width=int(1 * S))
    eye(od, 176, 90, 2.4, iris=(80, 80, 90, 255))
    return out


def tripod_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        d.line(sc(spline([(cx + s * 4, 40), (cx + s * 18, 18), (cx + s * 30, 6)], 8)), fill=OL, width=int(1.8 * S))
        d.line(sc(spline([(cx + s * 4, 40), (cx + s * 18, 18), (cx + s * 30, 6)], 8)), fill=TP, width=int(0.9 * S))
        d.line(sc([(cx + s * 4, 100), (cx + s * 22, 118)]), fill=OL, width=int(2.6 * S)); d.line(sc([(cx + s * 4, 100), (cx + s * 22, 118)]), fill=TPD, width=int(1.4 * S))
    out = top_fish(150, [10, 14, 13, 11, 8, 5, 2], TP, TPD, [[(cx, 180), (cx - 14, 196), (cx + 14, 196)]], rnd, eyes=[(cx - 4, 46, 2), (cx + 4, 46, 2)])
    im.alpha_composite(out)
    return im


# ---- the sabretooth fish
SB, SBL = (52, 50, 62, 255), (110, 108, 124, 255)


def sabre_side():
    im = new(); rnd = random.Random(5443)
    spine = spline([(190, 100), (160, 98), (120, 104), (80, 110), (44, 114)], 8)
    top, bot, body = side_body(spine, [44, 46, 34, 20, 10])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(48, 114), (14, 88), (24, 114), (14, 140)]), fill=SB)
    fd.polygon(sc(spline([(120, 84), (108, 68), (90, 74), (86, 92)], 6)), fill=SB)
    fd.polygon(sc(spline([(96, 126), (84, 142), (70, 136), (74, 122)], 6)), fill=SB)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SB)
    g = new(); ImageDraw.Draw(g).line(sc(bot), fill=SBL, width=int(12 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(212, 102), (186, 106), (190, 116), (208, 110)]), fill=(30, 20, 26, 255), outline=OL)      # the gape
    for (x0, y0, x1, y1) in ((206, 100, 200, 126), (196, 102, 192, 122), (204, 118, 206, 92)):             # the fangs, too long to close over
        od.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(2.4 * S)); od.line(sc([(x0, y0), (x1, y1)]), fill=(240, 236, 226, 255), width=int(1.4 * S))
    eye(od, 180, 88, 7, iris=(180, 190, 210, 255))
    od.ellipse(sc([(177, 82), (183, 88)]), fill=OL)
    return out


def sabre_top(rnd):
    fins = [[(112 - 20, 90), (112 - 36, 104), (112 - 18, 104)], [(112 + 20, 90), (112 + 36, 104), (112 + 18, 104)], [(112, 170), (112 - 20, 196), (112 + 20, 196)]]
    return top_fish(150, [30, 36, 34, 28, 20, 12, 5], SB, SBL, fins, rnd, eyes=[(112 - 12, 64, 5), (112 + 12, 64, 5)], eyecol=(180, 190, 210, 255))


# ---- the wolffish
WF, WFL, WFD = (128, 132, 136, 255), (196, 198, 196, 255), (70, 72, 78, 255)


def wolf_side():
    im = new(); rnd = random.Random(5444)
    spine = spline([(200, 104), (170, 100), (130, 102), (90, 106), (50, 110), (14, 112)], 8)
    top, bot, body = side_body(spine, [34, 38, 32, 26, 18, 8])
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(168, 86), (140, 76), (90, 80), (40, 90), (16, 104), (40, 96), (90, 92), (140, 88)], 6)), fill=WFD)   # the long dorsal
    fd.polygon(sc(spline([(130, 120), (90, 130), (40, 126), (18, 118), (60, 120)], 6)), fill=WFD)
    fd.polygon(sc([(18, 112), (2, 100), (4, 124)]), fill=WFD)
    fd.polygon(sc(spline([(160, 112), (146, 134), (132, 132), (144, 112)], 6)), fill=WF)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=WF)
    bands = new(); bd = ImageDraw.Draw(bands)
    for x in range(36, 170, 16):
        bd.line(sc([(x, 84), (x - 6, 130)]), fill=(56, 58, 66, 190), width=int(6 * S))
    im.alpha_composite(clip_to(bands.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    g = new(); ImageDraw.Draw(g).line(sc(bot), fill=WFL, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(216, 104), (206, 116), (190, 118), (198, 108)], 6)), fill=(60, 40, 44, 255), outline=OL)   # the old dog's mouth
    for x in (204, 209):
        od.polygon(sc([(x, 104), (x + 2.5, 104), (x + 1.2, 111)]), fill=(240, 232, 210, 255), outline=OL)
    od.line(sc(spline([(190, 98), (198, 92), (210, 96)], 6)), fill=WFD, width=int(1.2 * S))                    # the heavy brow
    eye(od, 196, 98, 4.4, iris=(70, 60, 40, 255))
    return out


def wolf_top(rnd):
    fins = [spline([(112 - 18, 64), (112 - 36, 82), (112 - 26, 90), (112 - 16, 78)], 6), spline([(112 + 18, 64), (112 + 36, 82), (112 + 26, 90), (112 + 16, 78)], 6), [(112, 196), (112 - 10, 212), (112 + 10, 212)]]
    out = top_fish(196, [30, 34, 30, 26, 22, 18, 12, 6], WF, WFD, fins, rnd, eyes=[(112 - 12, 24, 3.6), (112 + 12, 24, 3.6)], eyecol=(70, 60, 40, 255))
    od = ImageDraw.Draw(out)
    for y in range(40, 196, 16): od.line(sc([(112 - 12, y), (112 + 12, y + 4)]), fill=(56, 58, 66, 200), width=int(4 * S))
    return out


r = random.Random(544)
save_all('Fish_Pit_Ratfish', ratfish_side(), ratfish_top(r))
save_all('Fish_Pit_TripodFish', tripod_side(), tripod_top(r))
# save_all('Fish_Pit_SabretoothFish', sabre_side(), sabre_top(r))   # redrawn by art_redraw589.py
save_all('Fish_Pit_Wolffish', wolf_side(), wolf_top(r))
print('ok')
