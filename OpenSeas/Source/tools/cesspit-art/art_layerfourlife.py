# Layer four's new life (PitLayerFourLife.cs): four creatures, one for each of the fourth layer's seasons.
#   Fish_Pit_SarcasticFringehead  a finger-long mottled brown blenny with two blue eyespots on its long dorsal fin,
#                                 cirri over a red eye, and its mouth gaping open in a frilled fan wider than its body,
#                                 yellow inside with a red rim
#   Fish_Pit_MarineIguana         a black lizard mottled dusky red and green, a crest of spines down its back, salt
#                                 crusted white on its blunt head and a puff of salt spray from its nose
#   Fish_Pit_Hagfish              a pink-grey jawless eel with barbels round its mouth, a row of slime pores, a paddle
#                                 tail and slime about it; from above it is tied in a knot, sliding out of it
#   Fish_Pit_TorpedoRay           a round soft ray the colour of sulphur mud, the electric organs pale and honeycombed
#                                 either side of its head, a crackle of blue round its rim (from above in both views)
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layerfourlife.py "<mod>/Textures/OpenSeas"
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


def save_all(name, east, north):
    e, n = fit(east), fit(north)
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


# ---------------------------------------------------------------- the dumbo octopus
DP, DP2, DP3 = (240, 186, 190, 255), (214, 140, 156, 255), (250, 222, 220, 255)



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


# ---------------------------------------------------------------- the sarcastic fringehead
FB, FB2, FBL = (120, 92, 60, 255), (78, 58, 40, 255), (176, 150, 110, 255)
GAPE, GAPE2, GRIM = (252, 214, 70, 255), (236, 140, 40, 255), (200, 40, 70, 255)


def fringe_side():
    rnd = random.Random(4)
    im = new(); d = ImageDraw.Draw(im)
    # the gape first, behind the head: a huge frilled fan of a mouth opened forward, wider than the fish is deep
    corner = (150, 116)
    up = curve(corner, (164, 70), (196, 66), 16)
    lo = curve(corner, (166, 162), (196, 166), 16)
    rim = curve((196, 66), (222, 116), (196, 166), 20)
    d.polygon(sc(up + rim + lo[::-1]), fill=GRIM)
    inner_up = curve((154, 116), (166, 76), (193, 72), 16)
    inner_lo = curve((154, 116), (168, 156), (193, 160), 16)
    inner_rim = curve((193, 72), (215, 116), (193, 160), 20)
    d.polygon(sc(inner_up + inner_rim + inner_lo[::-1]), fill=GAPE)
    shade(im, mask_of(inner_up + inner_rim + inner_lo[::-1]), GAPE2[:3] + (0,), 1)
    th = new(); ImageDraw.Draw(th).ellipse(sc([(146, 100), (186, 132)]), fill=GAPE2[:3] + (230,))
    th = th.filter(ImageFilter.GaussianBlur(6 * S))
    th.putalpha(ImageChops.multiply(th.split()[3], mask_of(inner_up + inner_rim + inner_lo[::-1])))
    im.alpha_composite(th)
    d = ImageDraw.Draw(im)
    # the frilled rim: scallops round the edge of the gape
    for k in range(0, len(rim) - 1, 2):
        x, y = rim[k]
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=GRIM, outline=OL)
    # the jaws' skin along the top and bottom of the fan, little teeth along them
    for side in (up, lo):
        d.line(sc(side), fill=FB2, width=int(5 * S))
        for k in range(3, len(side) - 1, 2):
            x, y = side[k]
            d.polygon(sc([(x - 1, y), (x + 1, y), (x + 0.2, y + (2.4 if side is up else -2.4))]), fill=(250, 246, 230, 255))
    # the body: a long blenny-like fish, mottled brown
    spine = [(8, 122), (30, 122), (60, 120), (96, 118), (128, 116), (150, 116)]
    widths = [14, 16, 26, 32, 34, 30]
    top, bot = tube(spine, widths)
    body = smooth(top) + [(158, 116)] + smooth(bot)[::-1]
    d.polygon(sc(body), fill=FB)
    mottle(im, body, rnd, 22, [FB2[:3] + (200,), FBL[:3] + (160,)], 3, 7)
    shade(im, mask_of(smooth([(p[0], p[1] - 6) for p in bot]) + smooth(bot)[::-1]), FBL[:3] + (200,), 2)
    d = ImageDraw.Draw(im)
    # the long dorsal fin with its two blue eyespots
    dors = [(30, 112)] + smooth([(30, 104), (70, 96), (110, 94), (140, 98)]) + [(140, 104)]
    fin = new(); ImageDraw.Draw(fin).polygon(sc(dors), fill=(150, 110, 66, 230))
    im.alpha_composite(fin)
    d = ImageDraw.Draw(im)
    for x in range(36, 140, 7):
        d.line(sc([(x, 112), (x + 2, 97)]), fill=(60, 44, 30, 200), width=int(0.8 * S))
    for (x, y) in ((62, 101), (108, 98)):
        d.ellipse(sc([(x - 4.5, y - 3.6), (x + 4.5, y + 3.6)]), fill=(250, 220, 90, 255), outline=OL)
        d.ellipse(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), fill=(40, 110, 200, 255))
        d.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=(10, 20, 40, 255))
    d.polygon(sc(dors), outline=OL)
    # the tail fin, rounded; the pectoral fin
    d.polygon(sc(smooth([(14, 118), (2, 106), (-4, 122), (2, 138), (14, 126)])), fill=(140, 104, 64, 240), outline=OL)
    d.polygon(sc(smooth([(124, 124), (110, 136), (104, 146), (116, 144), (130, 130)])), fill=(160, 120, 76, 240), outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the cirri over the eye, and the eye, glaring
    for (x0, y0, x1, y1) in ((136, 104, 132, 92), (140, 104, 140, 90), (144, 105, 148, 93)):
        feeler(d, [(x0, y0), ((x0 + x1) / 2 + 1, (y0 + y1) / 2), (x1, y1)], FBL, 1.4)
    eye(d, 140, 110, 4.4, iris=(160, 40, 20, 255))
    return outlined(im, 1.4)


def fringe_top():
    rnd = random.Random(9)
    im = new(); d = ImageDraw.Draw(im)
    # from above, head up: the gape flared out in front like a trumpet
    fan = [(112, 70)] + curve((112, 70), (66, 50), (64, 22), 12) + curve((64, 22), (112, 0), (160, 22), 16) + curve((160, 22), (158, 50), (112, 70), 12)
    d.polygon(sc(fan), fill=GRIM)
    inner = [(112, 66)] + curve((112, 66), (72, 48), (70, 26), 12) + curve((70, 26), (112, 6), (154, 26), 16) + curve((154, 26), (152, 48), (112, 66), 12)
    d.polygon(sc(inner), fill=GAPE)
    th = new(); ImageDraw.Draw(th).ellipse(sc([(92, 30), (132, 70)]), fill=GAPE2[:3] + (220,))
    th = th.filter(ImageFilter.GaussianBlur(6 * S))
    th.putalpha(ImageChops.multiply(th.split()[3], mask_of(inner)))
    im.alpha_composite(th)
    d = ImageDraw.Draw(im)
    rimc = curve((64, 22), (112, 0), (160, 22), 16)
    for (x, y) in rimc[::2]:
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=GRIM, outline=OL)
    spine = [(112, 66), (112, 100), (112, 140), (112, 180), (112, 210)]
    widths = [26, 28, 22, 12, 6]
    top, bot = tube(spine, widths)
    body = smooth(top) + smooth(bot)[::-1]
    d.polygon(sc(body), fill=FB)
    mottle(im, body, rnd, 16, [FB2[:3] + (200,), FBL[:3] + (150,)], 3, 6)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 84), (112, 190)]), fill=(150, 110, 66, 255), width=int(3 * S))
    for (x, y) in ((112, 110), (112, 150)):
        d.ellipse(sc([(x - 3, y - 3.6), (x + 3, y + 3.6)]), fill=(40, 110, 200, 255), outline=(250, 220, 90, 255))
    for s in (1, -1):
        d.polygon(sc(smooth([(112 + s * 12, 92), (112 + s * 28, 104), (112 + s * 30, 116), (112 + s * 12, 108)])), fill=(160, 120, 76, 240), outline=OL)
        eye(d, 112 + s * 9, 76, 3.2, iris=(160, 40, 20, 255))
    d.polygon(sc(smooth([(108, 206), (98, 222), (112, 218), (126, 222), (116, 206)])), fill=(140, 104, 64, 240), outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the marine iguana
IG, IG2, IGR, SALT = (40, 40, 44, 255), (72, 70, 72, 255), (120, 60, 50, 255), (236, 236, 228, 255)


def leg(d, hip, knee, foot, w, col):
    feeler(d, [hip, knee, foot], col, w)
    fx, fy = foot
    for k in range(5):
        a = math.radians(-60 + k * 30)
        d.line(sc([(fx, fy), (fx + math.cos(a) * 6, fy + 2 + math.sin(a) * 3)]), fill=OL, width=int(1.6 * S))
        d.line(sc([(fx, fy), (fx + math.cos(a) * 5.4, fy + 2 + math.sin(a) * 2.7)]), fill=col, width=int(0.8 * S))


def iguana_side():
    rnd = random.Random(12)
    im = new(); d = ImageDraw.Draw(im)
    leg(d, (150, 122), (160, 140), (170, 150), 5, IG2)
    leg(d, (74, 124), (62, 142), (54, 152), 5, IG2)
    spine = [(4, 150), (20, 142), (40, 132), (64, 122), (96, 116), (130, 114), (158, 112), (176, 108), (196, 108)]
    widths = [3, 6, 10, 18, 28, 30, 24, 18, 20]
    top, bot = tube(spine, widths)
    body = smooth(top) + [(210, 112)] + smooth(bot)[::-1]
    d.polygon(sc(body), fill=IG)
    mottle(im, body, rnd, 26, [IG2[:3] + (200,), IGR[:3] + (150,), (60, 80, 60, 140)], 3, 8)
    d = ImageDraw.Draw(im)
    # the crest of spines down the back to the tail
    for i in range(2, len(top) - 1):
        for t in (0.0, 0.33, 0.66):
            x = top[i][0] + (top[i + 1][0] - top[i][0]) * t; y = top[i][1] + (top[i + 1][1] - top[i][1]) * t
            h = 7 if i in (4, 5, 6) else 4.5
            d.polygon(sc([(x - 2.2, y + 1), (x + 0.6, y - h), (x + 2.2, y + 1)]), fill=IG2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the blunt head, knobbly, with salt crusted white on top
    for (x, y, r) in ((186, 102, 2.6), (194, 101, 2.2), (200, 104, 2.0), (180, 104, 2.0), (190, 98, 1.6)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT, outline=(160, 160, 150, 255))
    d.line(sc(curve((182, 116), (196, 118), (210, 113), 8)), fill=OL, width=int(1.0 * S))
    eye(d, 184, 107, 2.6, iris=(140, 90, 30, 255))
    # a puff of salt spray from the nose
    for k in range(9):
        x, y = 214 + rnd.uniform(0, 8), 108 + rnd.uniform(-5, 4)
        r = rnd.uniform(0.6, 1.3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT)
    leg(d, (148, 126), (140, 144), (150, 154), 6, IG)
    leg(d, (78, 128), (88, 146), (78, 156), 6, IG)
    return outlined(im, 1.4)


def iguana_top():
    rnd = random.Random(13)
    im = new(); d = ImageDraw.Draw(im)
    for s in (1, -1):
        leg(d, (112 + s * 12, 70), (112 + s * 28, 64), (112 + s * 36, 76), 5, IG)
        leg(d, (112 + s * 12, 128), (112 + s * 28, 138), (112 + s * 34, 124), 5, IG)
    spine = [(112, 16), (112, 34), (112, 60), (112, 96), (112, 130), (110, 152), (104, 176), (110, 196), (118, 214)]
    widths = [12, 18, 18, 30, 26, 14, 8, 5, 2]
    top, bot = tube(spine, widths)
    body = smooth(top) + smooth(bot)[::-1]
    d.polygon(sc(body), fill=IG)
    mottle(im, body, rnd, 24, [IG2[:3] + (200,), IGR[:3] + (140,)], 3, 7)
    d = ImageDraw.Draw(im)
    for y in range(36, 190, 6):
        d.polygon(sc([(110, y), (112, y - 4), (114, y)]), fill=IG2, outline=OL)
    for (x, y, r) in ((112, 22, 2.6), (106, 26, 2), (118, 26, 2), (112, 30, 1.6)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SALT, outline=(160, 160, 150, 255))
    for s in (1, -1):
        eye(d, 112 + s * 6, 32, 2.0, iris=(140, 90, 30, 255))
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the hagfish
HG, HG2, HGP = (214, 160, 160, 255), (170, 116, 122, 255), (250, 230, 226, 255)
SLIME = (226, 240, 220)


def slime(im, pts, rnd):
    s = new(); sd = ImageDraw.Draw(s)
    for (x, y) in pts:
        for _ in range(3):
            r = rnd.uniform(3, 7)
            ox, oy = rnd.uniform(-4, 4), rnd.uniform(-4, 4)
            sd.ellipse(sc([(x + ox - r, y + oy - r), (x + ox + r, y + oy + r)]), fill=SLIME + (70,))
    s = s.filter(ImageFilter.GaussianBlur(1.6 * S))
    im.alpha_composite(s)
    hl = new(); hd = ImageDraw.Draw(hl)
    for (x, y) in pts[::2]:
        hd.arc(sc([(x - 5, y - 5), (x + 5, y + 5)]), 200, 280, fill=(255, 255, 255, 170), width=int(1 * S))
    im.alpha_composite(hl)


def hag_body(d, im, spine, widths, rnd):
    top, bot = tube(spine, widths)
    body = smooth(top) + smooth(bot)[::-1]
    d.polygon(sc(body), fill=HG)
    shade(im, mask_of(smooth([(p[0], p[1] + 4) for p in top]) + smooth(top)[::-1]), HG2[:3] + (200,), 2)
    d = ImageDraw.Draw(im)
    # the row of slime pores down the flank
    for i in range(2, len(spine) - 2):
        x, y = spine[i][0], spine[i][1] + widths[i] * 0.18
        d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=HGP, outline=HG2)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    return top, bot


def hag_head(d, x, y, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    for k, (l, o) in enumerate(((9, -4), (11, -1.5), (11, 1.5), (9, 4))):
        bx, by = x + ca * 2 - sa * o, y + sa * 2 + ca * o
        tx, ty = bx + ca * l - sa * o * 0.6, by + sa * l + ca * o * 0.6
        feeler(d, [(bx, by), ((bx + tx) / 2, (by + ty) / 2 + 0.6), (tx, ty)], HGP, 1.3)
    # the eyespots, little pale smudges under the skin
    ex, ey = x - ca * 8 - sa * 4, y - sa * 8 + ca * 4
    d.ellipse(sc([(ex - 2, ey - 1.6), (ex + 2, ey + 1.6)]), fill=(240, 210, 206, 255))


def hag_side():
    rnd = random.Random(21)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(8, 118), (30, 108), (56, 104), (82, 112), (108, 124), (134, 128), (160, 120), (184, 110), (204, 108)]
    widths = [10, 14, 18, 20, 20, 20, 18, 16, 14]
    # the paddle of a tail fin
    d.polygon(sc(smooth([(20, 110), (4, 102), (-2, 118), (6, 132), (20, 124)])), fill=HG2, outline=OL)
    hag_body(d, im, spine, widths, rnd)
    d = ImageDraw.Draw(im)
    hag_head(d, 206, 108, 0.0)
    out = outlined(im, 1.3)
    slime(out, [(70, 96), (90, 132), (118, 140), (150, 132), (176, 98), (40, 124)], rnd)
    return out


def hag_top():
    rnd = random.Random(22)
    im = new(); d = ImageDraw.Draw(im)
    # from above: tied in a knot, sliding out of it, head up
    loop = [(112, 214), (116, 190), (118, 166), (100, 146), (78, 132), (76, 108), (96, 94), (122, 100), (136, 120),
            (128, 144), (108, 150), (92, 138), (98, 116), (116, 96), (124, 70), (120, 44), (112, 22)]
    widths = [6, 10, 14, 18, 20, 20, 20, 20, 20, 20, 20, 20, 20, 18, 16, 14, 12]
    # draw it in two passes so the crossing shows: the back half of the loop, then the front
    hag_body(d, im, loop[:10], widths[:10], rnd)
    d = ImageDraw.Draw(im)
    hag_body(d, im, loop[9:], widths[9:], rnd)
    d = ImageDraw.Draw(im)
    hag_head(d, 112, 18, -math.pi / 2)
    d.polygon(sc(smooth([(106, 208), (100, 224), (112, 220), (124, 224), (118, 208)])), fill=HG2, outline=OL)
    out = outlined(im, 1.3)
    slime(out, [(70, 120), (140, 112), (130, 160), (84, 156), (96, 70)], rnd)
    return out


# ---------------------------------------------------------------- the torpedo ray
TR, TR2, TRL = (178, 150, 72, 255), (128, 104, 50, 255), (220, 200, 130, 255)
ZAPC = (150, 220, 255)


def torpedo(facing_right):
    rnd = random.Random(31)
    im = new(); d = ImageDraw.Draw(im)
    # drawn head up; turned at the end for the side view
    cx, cy = 112, 86
    disc = blob(cx, cy, 64, 60, 120, lambda a: 1 - 0.06 * math.sin(a) ** 8)
    # the tail and its fins
    tail = [(96, 130), (103, 176), (106, 196), (118, 196), (121, 176), (128, 130)]
    d.polygon(sc(tail), fill=TR)
    d.polygon(sc(smooth([(104, 192), (92, 212), (112, 206), (132, 212), (120, 192)])), fill=TR2, outline=OL)
    for y in (150, 170):
        d.polygon(sc([(112, y), (106, y + 12), (118, y + 12)]), fill=TR2, outline=OL)
    d.polygon(sc(disc), fill=TR)
    mottle(im, disc, rnd, 40, [TR2[:3] + (170,), TRL[:3] + (140,)], 3, 8, 1.6)
    # the electric organs: two paler kidneys either side of the head, honeycombed
    for s in (1, -1):
        org = blob(cx + s * 30, cy - 6, 15, 24, 60)
        shade(im, mask_of(org), TRL[:3] + (180,), 2)
        hx = new(); hd = ImageDraw.Draw(hx)
        for i in range(-3, 4):
            for j in range(-5, 6):
                x, y = cx + s * 30 + i * 6 + (j % 2) * 3, cy - 6 + j * 5
                hd.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), outline=TR2[:3] + (110,), width=int(0.6 * S))
        hx.putalpha(ImageChops.multiply(hx.split()[3], mask_of(org)))
        im.alpha_composite(hx)
    d = ImageDraw.Draw(im)
    d.polygon(sc(disc), outline=OL, width=int(1.0 * S))
    # small eyes and spiracles near the front
    for s in (1, -1):
        eye(d, cx + s * 9, cy - 34, 2.4, iris=(40, 30, 10, 255))
        d.ellipse(sc([(cx + s * 10 - 2.6, cy - 26 - 1.6), (cx + s * 10 + 2.6, cy - 26 + 1.6)]), fill=TR2, outline=OL)
    # a crackle of blue round the rim
    z = new(); zd = ImageDraw.Draw(z)
    for a0 in (0.4, 2.2, 3.9, 5.3):
        pts = []
        for k in range(6):
            a = a0 + k * 0.07
            r = 68 + (4 if k % 2 else -1)
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.94))
        zd.line(sc(pts), fill=ZAPC + (255,), width=int(2.4 * S))
    z = z.filter(ImageFilter.GaussianBlur(0.6 * S))
    glow = z.filter(ImageFilter.GaussianBlur(3 * S))
    out = outlined(im, 1.4)
    out.alpha_composite(glow); out.alpha_composite(z)
    if facing_right:
        out = out.rotate(-90, resample=Image.BICUBIC)
    return out


save_all('Fish_Pit_SarcasticFringehead', fringe_side(), fringe_top())
save_all('Fish_Pit_MarineIguana', iguana_side(), iguana_top())
save_all('Fish_Pit_Hagfish', hag_side(), hag_top())
save_all('Fish_Pit_TorpedoRay', torpedo(True), torpedo(False))
