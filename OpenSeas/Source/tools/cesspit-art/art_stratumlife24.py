# The stratum's new life, XXIV (13 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_SeaToad         a sea toad of the brine lake: a round pink-orange anglerfish furred with tiny spines,
#                            walking on hand-like pectoral fins, a small lure folded on its brow; side on, and from above
#   Fish_Pit_SeaSapphire     a sea sapphire of the prism: a flat oval copepod whose back of crystal plates flashes blue,
#                            gold and violet; from above, and side on, edge-thin
#   Fish_Pit_SeaFirefly      a sea firefly of starfall: a seed-shrimp in a bean-shaped amber shell, feelers out of the
#                            crack, a puff of blue light behind it; side on, and from above
#   Fish_Pit_Flounder        a peacock flounder of the hollow: a flat oval fish, sandy, dappled with pale blue rings,
#                            both eyes on top on turrets, the fin fringe all round; from above, head east and head north
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife24.py "<mod>/Textures/OpenSeas"
#   python art_stratumlife23.py "<mod>/Textures/OpenSeas"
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



ST, STD, STL, STB = (226, 128, 104, 255), (176, 84, 70, 255), (246, 178, 150, 255), (240, 200, 176, 255)


def toad_side():
    rnd = random.Random(4701)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 116, 112
    # the far hand-fin and the pelvic feet, behind
    d.polygon(sc([(132, 140), (150, 176), (170, 182), (160, 170), (146, 140)]), fill=STD)
    d.polygon(sc([(96, 150), (92, 178), (108, 184), (104, 150)]), fill=STD)
    # the tail, short
    d.polygon(sc([(46, 108), (16, 88), (22, 112), (14, 136), (48, 120)]), fill=STD)
    body = spline([(44, 112), (60, 80), (100, 58), (150, 60), (184, 82), (196, 112), (184, 140), (140, 158), (90, 156), (56, 140), (44, 112)], 10)
    d.polygon(sc(body), fill=ST)
    mottle(im, body, rnd, 500, [(236, 150, 120, 220), (200, 104, 86, 220), (250, 196, 170, 200)], 0.8, 2.0, 0.3)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(70, 144), (110, 154), (160, 150), (184, 134), (150, 140), (100, 142)], 10)), fill=STB)   # pale belly
    for k in range(160):                                                                # the tiny spines
        x, y = rnd.uniform(56, 190), rnd.uniform(64, 150)
        if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
            d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=STD)
    # the near hand-fin, down to the ground like an arm
    d.polygon(sc([(118, 130), (128, 168), (146, 184), (152, 178), (140, 164), (134, 128)]), fill=STL, outline=STD)
    for k in range(4): d.line(sc([(146 + k * 1.5, 184), (148 + k * 2, 189)]), fill=STD, width=max(1, int(1 * S)))
    shade(im, mask_of(blob(120, 80, 50, 16)), (255, 220, 200, 255), 10)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    # the wide mouth, upturned, and the eye high on the head
    od.line(sc(spline([(196, 108), (186, 118), (170, 122)], 8)), fill=OL, width=int(2.2 * S))
    eye(od, 164, 84, 6, iris=(30, 24, 20, 255))
    # the lure, folded on the brow
    feeler(od, [(176, 70), (190, 54), (200, 56)], STD, 1.6)
    od.ellipse(sc([(197, 52), (205, 60)]), fill=(255, 200, 150, 255), outline=OL)
    return out


def toad_top():
    rnd = random.Random(4702)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 186), (cx - 20, 214), (cx, 204), (cx + 20, 214)]), fill=STD)                # tail
    for s in (-1, 1):                                                                   # hand-fins out to the sides
        d.polygon(sc([(cx + s * 50, 110), (cx + s * 86, 128), (cx + s * 96, 142), (cx + s * 82, 140), (cx + s * 50, 130)]), fill=STL)
        d.polygon(sc([(cx + s * 30, 156), (cx + s * 54, 172), (cx + s * 40, 176), (cx + s * 26, 164)]), fill=STD)
    body = blob(cx, 112, 64, 80)
    d.polygon(sc(body), fill=ST)
    mottle(im, body, rnd, 500, [(236, 150, 120, 220), (200, 104, 86, 220), (250, 196, 170, 200)], 0.8, 2.0, 0.3)
    d = ImageDraw.Draw(im)
    for k in range(200):
        x, y = rnd.uniform(52, 172), rnd.uniform(36, 190)
        if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
            d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=STD)
    shade(im, mask_of(blob(cx - 18, 90, 30, 40)), (255, 220, 200, 255), 12)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 24, 58, 5, iris=(30, 24, 20, 255))
    feeler(od, [(cx, 46), (cx + 4, 34), (cx, 24)], STD, 1.6)
    od.ellipse(sc([(cx - 4, 18), (cx + 4, 26)]), fill=(255, 200, 150, 255), outline=OL)
    return out


def iris_fill(im, body, a0):
    # the crystal plates: bands of blue, gold, violet across the back, with a bright sheen
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    cols = [(60, 110, 240), (40, 200, 230), (240, 200, 70), (180, 90, 230), (70, 120, 250)]
    for k in range(W):
        t = (k / W * 2.2 + a0) % 1.0
        i = int(t * (len(cols) - 1)); f = t * (len(cols) - 1) - i
        c = tuple(int(cols[i][j] + (cols[i + 1][j] - cols[i][j]) * f) for j in range(3))
        d.line([(k * S, 0), (k * S - W * S * 0.3, W * S)], fill=c + (255,), width=S + 1)
    m = mask_of(body)
    im.paste(lay, (0, 0), m)


def sapphire_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):                                                                   # the feelers, long, and the tail fork
        feeler(d, [(cx + s * 8, 52), (cx + s * 40, 40), (cx + s * 80, 46), (cx + s * 96, 58)], (150, 170, 210, 255), 1.6)
        feeler(d, [(cx + s * 6, 176), (cx + s * 14, 200), (cx + s * 20, 214)], (150, 170, 210, 255), 1.6)
        for k in range(4): d.line(sc([(cx + s * (40 + k * 12), 42 + k * 1.5), (cx + s * (44 + k * 12), 34 + k)]), fill=(150, 170, 210, 255), width=max(1, int(0.6 * S)))
    body = blob(cx, 112, 46, 70)
    d.polygon(sc(body), fill=(80, 120, 230, 255))
    iris_fill(im, body, 0.1)
    d = ImageDraw.Draw(im)
    for k, y in enumerate((70, 96, 122, 146, 166)):                                     # the plate seams
        w = 46 * math.sqrt(max(0.0, 1 - ((y - 112) / 70.0) ** 2))
        d.line(sc(spline([(cx - w, y + 4), (cx, y - 2), (cx + w, y + 4)], 8)), fill=(30, 40, 90, 200), width=max(1, int(1 * S)))
    shade(im, mask_of(blob(cx - 14, 80, 18, 30)), (255, 255, 255, 255), 8)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 4, 46), (cx + 4, 54)]), fill=(240, 60, 60, 255), outline=OL)    # the one red eye
    for k in range(6):                                                                  # sparkles
        x, y = cx + random.Random(4703 + k).uniform(-36, 36), random.Random(4713 + k).uniform(60, 170)
        od.line(sc([(x - 4, y), (x + 4, y)]), fill=(255, 255, 255, 255), width=max(1, int(0.8 * S)))
        od.line(sc([(x, y - 4), (x, y + 4)]), fill=(255, 255, 255, 255), width=max(1, int(0.8 * S)))
    glow = glow_of(out, (120, 170, 255, 255), 10, 0.6)
    glow.alpha_composite(out)
    return glow


def sapphire_side():
    im = new(); d = ImageDraw.Draw(im)
    feeler(d, [(170, 106), (196, 86), (216, 80)], (150, 170, 210, 255), 1.6)
    feeler(d, [(56, 114), (30, 120), (12, 126)], (150, 170, 210, 255), 1.6)
    for k in range(5):                                                                  # the swimming legs under
        d.line(sc([(80 + k * 18, 120), (74 + k * 18, 136)]), fill=(150, 170, 210, 255), width=max(1, int(1.2 * S)))
    body = spline([(54, 114), (80, 100), (130, 96), (170, 102), (180, 110), (170, 120), (130, 124), (80, 122), (54, 114)], 10)
    d.polygon(sc(body), fill=(80, 120, 230, 255))
    iris_fill(im, body, 0.45)
    shade(im, mask_of(blob(120, 104, 50, 4)), (255, 255, 255, 255), 3)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(166, 104), (172, 110)]), fill=(240, 60, 60, 255), outline=OL)
    glow = glow_of(out, (120, 170, 255, 255), 10, 0.6)
    glow.alpha_composite(out)
    return glow


SH, SHD, SHL = (214, 170, 96, 255), (160, 118, 60, 255), (240, 214, 160, 255)


def blue_puff(im, pts):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    for (x, y, r) in pts:
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(90, 170, 255, 255))
    lay = lay.filter(ImageFilter.GaussianBlur(5 * S))
    core = Image.new('RGBA', im.size, (0, 0, 0, 0)); dc = ImageDraw.Draw(core)
    for (x, y, r) in pts:
        dc.ellipse(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), fill=(200, 235, 255, 255))
    core = core.filter(ImageFilter.GaussianBlur(2.5 * S))
    im.alpha_composite(lay); im.alpha_composite(core)


def firefly_side():
    im = new()
    blue_puff(im, [(70, 118, 22), (44, 112, 16), (24, 104, 11)])
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(3):                                                                  # the feathery feelers out of the crack
        y0 = 108 + k * 8
        pts = [(182, y0), (200, y0 - 10 + k * 6), (214, y0 - 16 + k * 10)]
        feeler(d, pts, SHL, 1.4)
        for j in range(4): d.line(sc([(196 + j * 4, y0 - 6 + k * 6), (198 + j * 4, y0 - 12 + k * 6)]), fill=SHL, width=max(1, int(0.6 * S)))
    shell = spline([(92, 120), (100, 90), (130, 78), (166, 84), (186, 106), (182, 130), (156, 148), (120, 150), (98, 140), (92, 120)], 10)
    d.polygon(sc(shell), fill=SH)
    lay2 = outlined(lay, 1.2)
    sd = ImageDraw.Draw(lay2)
    sd.line(sc(spline([(104, 132), (140, 140), (176, 124)], 8)), fill=SHD, width=int(1.4 * S))     # the gape
    sd.line(sc(spline([(108, 104), (136, 92), (168, 96)], 8)), fill=SHL, width=int(2 * S))         # the sheen
    sd.ellipse(sc([(162, 104), (172, 114)]), fill=(30, 20, 20, 255))                                # the eye through the shell
    im.alpha_composite(lay2)
    return im


def firefly_top():
    im = new()
    blue_puff(im, [(112, 170, 22), (108, 196, 16), (114, 216, 10)])
    lay = new(); d = ImageDraw.Draw(lay)
    for s in (-1, 1):
        for k in range(2):
            feeler(d, [(112 + s * 4, 66), (112 + s * (14 + k * 10), 44), (112 + s * (22 + k * 14), 26)], SHL, 1.4)
    shell = blob(112, 112, 34, 54)
    d.polygon(sc(shell), fill=SH)
    out = outlined(lay, 1.2)
    od = ImageDraw.Draw(out)
    od.line(sc([(112, 60), (112, 166)]), fill=SHD, width=int(1.6 * S))                              # the hinge seam
    for s in (-1, 1): od.line(sc(spline([(112 + s * 10, 72), (112 + s * 24, 100), (112 + s * 20, 140)], 8)), fill=SHL, width=int(1.6 * S))
    for s in (-1, 1): od.ellipse(sc([(112 + s * 10 - 4, 76), (112 + s * 10 + 4, 84)]), fill=(30, 20, 20, 255))
    im.alpha_composite(out)
    return im


FL, FLD, FLL, RING = (200, 174, 130, 255), (138, 112, 80, 255), (222, 202, 164, 255), (110, 186, 246, 255)


def flounder_east():
    rnd = random.Random(4704)
    im = new(); d = ImageDraw.Draw(im)
    cy = 112
    # the fin fringe all round, and the tail at the west
    d.polygon(sc([(36, cy), (8, cy - 26), (14, cy), (8, cy + 26)]), fill=FLD)
    fringe = blob(118, cy, 86, 66)
    d.polygon(sc(fringe), fill=FLD)
    for k in range(70):
        a = k * 6.283 / 70
        x0, y0 = 118 + math.cos(a) * 70, cy + math.sin(a) * 52
        x1, y1 = 118 + math.cos(a) * 86, cy + math.sin(a) * 66
        d.line(sc([(x0, y0), (x1, y1)]), fill=(100, 80, 56, 255), width=max(1, int(0.7 * S)))
    body = blob(120, cy, 72, 52)
    d.polygon(sc(body), fill=FL)
    mottle(im, body, rnd, 700, [(214, 190, 148, 220), (168, 142, 104, 220), (230, 214, 180, 200)], 1.0, 2.6, 0.4)
    d = ImageDraw.Draw(im)
    for k in range(26):                                                                 # the pale blue rings
        x, y = rnd.uniform(60, 180), rnd.uniform(74, 150)
        if ((x - 120) / 70.0) ** 2 + ((y - cy) / 50.0) ** 2 > 0.85: continue
        r = rnd.uniform(3, 6.5)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=RING, width=max(1, int(2.0 * S)))
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(90, 120, 160, 255))
    d.line(sc(spline([(60, cy), (120, cy - 4), (176, cy - 10)], 8)), fill=FLD, width=max(1, int(1 * S)))   # the lateral line
    shade(im, mask_of(blob(110, cy - 24, 50, 18)), (230, 220, 200, 255), 12)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for (x, y) in ((178, cy - 24), (186, cy - 6)):                                      # both eyes on top, on turrets
        od.ellipse(sc([(x - 7, y - 7), (x + 7, y + 7)]), fill=FLL, outline=OL)
        eye(od, x, y, 4, iris=(40, 34, 24, 255))
    od.line(sc(spline([(200, cy + 8), (194, cy + 14), (186, cy + 14)], 6)), fill=OL, width=int(1.8 * S))      # the crooked mouth
    return out


save_all('Fish_Pit_SeaToad', toad_side(), toad_top())
save_all('Fish_Pit_SeaSapphire', sapphire_side(), sapphire_top())
save_all('Fish_Pit_SeaFirefly', firefly_side(), firefly_top())
fe = flounder_east()
save_all('Fish_Pit_Flounder', fe, rot90(fe))
print('ok')
