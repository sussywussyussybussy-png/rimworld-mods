# Redraw: the tar beetle (Fish_Pit_TarBeetle) and the tiller monkey (Fish_Pit_TillerCuttle). Both were small in their
# canvases and nearly all one dark colour: the tar pits' diving beetle a black oval with thin legs, the canal lock's
# spider monkey a small black figure with a stroke of a tail.
#   Fish_Pit_TarBeetle     a great diving beetle as big as a hand, glossy black with a bronze-gold rim round its wing
#                          cases and thorax, the hind legs long flat oars fringed with gold hairs, a silver bubble of air
#                          held under the tip of its wing cases, and a smear of tar on its back
#   Fish_Pit_TillerCuttle  a lanky black spider monkey, long arms and a pale face, sitting up with its long gripping tail
#                          curled round the narrowboat's brass-capped tiller and a ladle in one hand
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_beetlemonkey.py "<mod>/Textures/OpenSeas"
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






BK, BK2, GOLD, HAIR = (24, 24, 30, 255), (44, 44, 56, 255), (176, 140, 60, 255), (214, 180, 100, 255)


def oar_leg(d, pts, w):
    P = spline(pts, 6)
    top, bot = tubei(P, [w * 0.6, w, w * 0.8, w * 0.5])
    # the fringe of swimming hairs along the trailing edge
    for i in range(2, len(P) - 1):
        x, y = bot[i]
        x0, y0 = P[i - 1]; x1, y1 = P[i + 1]
        a = math.atan2(y1 - y0, x1 - x0) + math.pi / 2
        d.line(sc([(x, y), (x + math.cos(a) * 3.4, y + math.sin(a) * 3.4)]), fill=HAIR, width=max(1, int(0.6 * S)))
    d.polygon(sc(top + bot[::-1]), fill=BK2, outline=OL)


def thin_leg(d, pts):
    d.line(sc(pts), fill=OL, width=int(3.0 * S), joint='curve')
    d.line(sc(pts), fill=BK2, width=int(1.8 * S), joint='curve')


def beetle_top():
    im = new(); d = ImageDraw.Draw(im)
    # head up. the oars, out to the sides and back
    for s in (-1, 1):
        oar_leg(d, [(112 + s * 18, 136), (112 + s * 46, 150), (112 + s * 70, 178), (112 + s * 84, 200)], 7)
        thin_leg(d, [(112 + s * 18, 104), (112 + s * 40, 98), (112 + s * 54, 112)])
        thin_leg(d, [(112 + s * 16, 80), (112 + s * 34, 66), (112 + s * 40, 52)])
    # the bubble of air under the wing tips
    d.ellipse(sc([(102, 176), (122, 196)]), fill=(206, 226, 236, 255), outline=OL)
    d.arc(sc([(105, 179), (117, 191)]), 200, 290, fill=(255, 255, 255, 255), width=int(1.2 * S))
    # the wing cases and thorax, gold-rimmed
    el = blob(112, 128, 34, 54)
    d.polygon(sc(el), fill=GOLD, outline=OL)
    d.polygon(sc(blob(112, 128, 30, 50)), fill=BK)
    d.line(sc([(112, 80), (112, 178)]), fill=OL, width=int(1.1 * S))
    th = blob(112, 72, 30, 14)
    d.polygon(sc(th), fill=GOLD, outline=OL)
    d.polygon(sc(blob(112, 73, 26, 11)), fill=BK)
    d.polygon(sc(blob(112, 54, 16, 10)), fill=BK, outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 11 - 3, 48), (112 + s * 11 + 3, 54)]), fill=(80, 70, 40, 255), outline=OL)
        d.line(sc([(112 + s * 6, 46), (112 + s * 14, 36), (112 + s * 22, 34)]), fill=OL, width=int(1.1 * S))
    # gloss, rows of fine pits, and a smear of tar
    shade(im, mask_of(blob(100, 110, 9, 30)), (150, 160, 190, 150), 3)
    shade(im, mask_of(blob(124, 70, 8, 3)), (170, 170, 190, 120), 1.5)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(3):
            for j in range(9):
                x = 112 + s * (8 + k * 7); y = 92 + j * 9
                d.ellipse(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(60, 60, 74, 255))
    d.polygon(sc(smooth([(116, 140), (130, 136), (138, 148), (128, 162), (118, 156)], 4)), fill=(10, 8, 8, 255))
    d.arc(sc([(120, 140), (132, 152)]), 200, 300, fill=(120, 120, 130, 255), width=int(0.8 * S))
    return outlined(im)


def beetle_side():
    im = new(); d = ImageDraw.Draw(im)
    # head to the left, low and streamlined
    oar_leg(d, [(120, 128), (150, 140), (184, 150), (206, 148)], 6)       # far oar
    thin_leg(d, [(80, 130), (66, 142), (50, 146)])
    d.ellipse(sc([(172, 110), (192, 128)]), fill=(206, 226, 236, 255), outline=OL)     # the air bubble
    d.arc(sc([(175, 113), (186, 124)]), 200, 290, fill=(255, 255, 255, 255), width=int(1.2 * S))
    body = smooth([(40, 112), (60, 96), (110, 88), (160, 94), (186, 110), (170, 124), (110, 130), (56, 126)], 6)
    d.polygon(sc(body), fill=BK, outline=OL)
    d.line(sc(spline([(60, 120), (110, 126), (176, 118)], 6)), fill=GOLD, width=int(2 * S))       # the gold rim along the side
    d.line(sc(spline([(84, 92), (86, 108), (84, 122)], 4)), fill=OL, width=int(1 * S))             # thorax to wing case
    d.polygon(sc(blob(46, 114, 12, 9)), fill=BK, outline=OL)
    d.ellipse(sc([(38, 106), (46, 114)]), fill=(80, 70, 40, 255), outline=OL)
    d.line(sc([(38, 108), (26, 100), (18, 100)]), fill=OL, width=int(1.1 * S))
    shade(im, mask_of(smooth([(70, 96), (140, 92), (160, 100), (80, 104)], 4)), (150, 160, 190, 150), 2.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(120, 92), (140, 90), (146, 98), (126, 100)], 4)), fill=(10, 8, 8, 255))    # tar on its back
    thin_leg(d, [(70, 126), (60, 144), (44, 152)])
    thin_leg(d, [(98, 128), (100, 146), (88, 160)])
    oar_leg(d, [(126, 126), (156, 144), (190, 160), (214, 162)], 7)       # near oar
    return outlined(im)


# ---------------------------------------------------------------- the tiller monkey
FUR, FUR2, FACE = (34, 30, 30, 255), (56, 50, 48, 255), (196, 160, 132, 255)
BRASS = (210, 170, 80, 255)


def limb(d, pts, w):
    P = spline(pts, 6)
    d.line(sc(P), fill=OL, width=int((w + 2) * S), joint='curve')
    d.line(sc(P), fill=FUR, width=int(w * S), joint='curve')
    return P


def monkey_side():
    im = new(); d = ImageDraw.Draw(im)
    # facing left, sitting. the tiller: a long wooden bar from the right with a brass cap, the tail coiled round it
    d.line(sc([(120, 168), (208, 138)]), fill=OL, width=int(7 * S))
    d.line(sc([(120, 168), (208, 138)]), fill=(150, 100, 56, 255), width=int(5 * S))
    d.line(sc([(124, 164), (204, 136)]), fill=(186, 134, 82, 255), width=int(1.4 * S))
    d.ellipse(sc([(198, 130), (214, 146)]), fill=BRASS, outline=OL)
    # far arm, far leg
    limb(d, [(96, 92), (120, 112), (130, 136)], 5)
    limb(d, [(104, 140), (126, 150), (130, 172), (122, 186)], 6)
    # the tail: down from the rump, along and coiled round the tiller twice
    tail = [(112, 150), (138, 170), (162, 164), (172, 148), (180, 142), (184, 152), (178, 158), (172, 150), (186, 138), (196, 146), (190, 154)]
    limb(d, tail, 4)
    # body, hunched and lanky
    body = smooth([(80, 80), (104, 78), (118, 100), (118, 140), (104, 156), (84, 150), (76, 120)], 6)
    d.polygon(sc(body), fill=FUR, outline=OL)
    shade(im, mask_of(blob(96, 110, 12, 26)), FUR2, 4)
    d = ImageDraw.Draw(im)
    # near leg, folded, foot on the gunwale
    limb(d, [(96, 142), (78, 160), (90, 182), (70, 188)], 7)
    # the head: black crown, pale bare face, big eyes
    d.polygon(sc(blob(80, 66, 20, 18)), fill=FUR, outline=OL)
    face = smooth([(62, 62), (72, 54), (82, 58), (84, 72), (76, 84), (64, 80), (60, 70)], 4)
    d.polygon(sc(face), fill=FACE, outline=OL)
    eye(d, 68, 65, 3.0, (60, 36, 20, 255)); eye(d, 78, 64, 2.6, (60, 36, 20, 255))
    d.line(sc(spline([(66, 77), (71, 79), (76, 77)], 4)), fill=OL, width=int(0.9 * S))
    d.ellipse(sc([(70, 70), (73, 73)]), fill=OL)
    # near arm out in front, the ladle in its hand
    limb(d, [(96, 92), (76, 110), (56, 122), (46, 118)], 5)
    d.line(sc([(46, 118), (26, 86)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(46, 118), (26, 86)]), fill=(150, 150, 156, 255), width=int(1.8 * S))
    d.ellipse(sc([(14, 72), (34, 88)]), fill=(150, 150, 156, 255), outline=OL)
    d.ellipse(sc([(17, 75), (31, 84)]), fill=(196, 140, 80, 255))                       # stew in it
    d.ellipse(sc([(42, 114), (52, 124)]), fill=FUR, outline=OL)
    return outlined(im)


def monkey_top():
    im = new(); d = ImageDraw.Draw(im)
    # seen from above, head up (north): the tiller across behind, the tail wrapped on it
    d.line(sc([(40, 176), (200, 176)]), fill=OL, width=int(7 * S))
    d.line(sc([(40, 176), (200, 176)]), fill=(150, 100, 56, 255), width=int(5 * S))
    d.ellipse(sc([(194, 168), (210, 184)]), fill=BRASS, outline=OL)
    limb(d, [(112, 140), (120, 168), (140, 184), (150, 170), (158, 184), (168, 170), (176, 182)], 4)
    for s in (-1, 1):
        limb(d, [(112 + s * 14, 96), (112 + s * 40, 110), (112 + s * 56, 132)], 5)      # arms
        limb(d, [(112 + s * 12, 134), (112 + s * 30, 140), (112 + s * 36, 158)], 6)      # legs
    d.polygon(sc(blob(112, 116, 18, 28)), fill=FUR, outline=OL)
    shade(im, mask_of(blob(108, 112, 8, 18)), FUR2, 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(112, 80, 17, 16)), fill=FUR, outline=OL)
    d.polygon(sc(smooth([(102, 66), (112, 60), (122, 66), (120, 74), (104, 74)], 4)), fill=FACE, outline=OL)
    eye(d, 106, 68, 2.2, (60, 36, 20, 255)); eye(d, 118, 68, 2.2, (60, 36, 20, 255))
    # the ladle in the right hand
    d.line(sc([(168, 132), (180, 104)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(168, 132), (180, 104)]), fill=(150, 150, 156, 255), width=int(1.8 * S))
    d.ellipse(sc([(172, 88), (190, 106)]), fill=(150, 150, 156, 255), outline=OL)
    d.ellipse(sc([(175, 91), (187, 103)]), fill=(196, 140, 80, 255))
    return outlined(im)


save_all('Fish_Pit_TarBeetle', beetle_side(), beetle_top(), flip=True)
save_all('Fish_Pit_TillerCuttle', monkey_side(), monkey_top(), flip=True)
print('done')
