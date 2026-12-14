# Redraw: the night porter (Fish_Pit_NightPorter) and the drain snakehead (Fish_Pit_DrainShark). The night porter, a
# triggerfish of the drowned railway's lost property office, was a plain dark oval; the drain snakehead of the drowned
# lido's deep end, a spotted green stick.
#   Fish_Pit_NightPorter   a deep dark-navy triggerfish, a lozenge on edge: the trigger spine cocked up on its back, the
#                          long soft fins above and below that it rows with, a lyre of a tail, a little buck-toothed mouth
#                          far out in front of a high eye, and gold braid down its sides like a porter's coat, with a row
#                          of brass-button spots between
#   Fish_Pit_DrainShark    a long snakehead, olive like a pipe gone green and specked with verdigris, dark saddles down
#                          its back, one long fin all down its back and another under it, a rounded tail, and a flat
#                          snake's head plated with big scales, a wide mouth full of small fangs and a red eye
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_triggersnakehead.py "<mod>/Textures/OpenSeas"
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






def rays(d, base, tip, n, col):
    # fine rays across a fin from points along its base to points along its edge
    for k in range(n):
        t = (k + 0.5) / n
        i = int(t * (len(base) - 1)); j = int(t * (len(tip) - 1))
        d.line(sc([base[i], tip[j]]), fill=col, width=int(0.6 * S))


# ---------------------------------------------------------------- the night porter: a triggerfish in a porter's coat
NAVY, NAVYD, NAVYL = (34, 38, 70, 255), (18, 20, 40, 255), (70, 78, 122, 255)
FIN = (44, 50, 90, 220)
GOLD, GOLDD = (232, 190, 84, 255), (150, 110, 40, 255)


def porter_side():
    im = new(); d = ImageDraw.Draw(im)
    # the soft fins it rows with, above and below, behind the body
    dor_b = smooth([(112, 70), (140, 74), (170, 88), (184, 104)], 6)
    dor_t = smooth([(116, 62), (130, 40), (156, 50), (178, 74), (188, 100)], 6)
    anl_b = smooth([(112, 152), (140, 148), (170, 134), (184, 120)], 6)
    anl_t = smooth([(116, 160), (130, 182), (156, 172), (178, 148), (188, 124)], 6)
    for b, t in ((dor_b, dor_t), (anl_b, anl_t)):
        d.polygon(sc(t + b[::-1]), fill=FIN, outline=OL)
        rays(d, b, t, 11, NAVYL[:3] + (150,))
    # the lyre of a tail
    d.polygon(sc(smooth([(186, 106), (204, 90), (222, 74), (216, 92), (208, 112), (216, 132), (222, 150), (204, 134), (186, 118)], 5)), fill=FIN, outline=OL)
    rays(d, [(188, 106), (188, 118)], smooth([(222, 74), (208, 112), (222, 150)], 6), 9, NAVYL[:3] + (150,))
    # the body, a lozenge on edge, the mouth out in front
    body = smooth([(22, 112), (30, 100), (52, 80), (84, 62), (114, 66), (150, 84), (182, 102), (190, 112), (182, 122), (150, 140), (114, 158), (84, 160), (52, 144), (30, 124)], 7)
    d.polygon(sc(body), fill=NAVY)
    shade(im, mask_of(blob(104, 146, 70, 16)), NAVYL[:3] + (170,), 7)            # the paler belly
    shade(im, mask_of(blob(96, 70, 50, 8)), NAVYD[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    # the braid: two gold lines down each side, the brass buttons between them, and a gold chevron on the cheek
    for off in (-9, 9):
        line = spline([(66, 108 + off * 0.8), (100, 108 + off * 1.3), (140, 110 + off * 1.1), (182, 112 + off * 0.4)], 8)
        d.line(sc(line), fill=GOLDD, width=int(2.6 * S), joint='curve')
        d.line(sc(line), fill=GOLD, width=int(1.6 * S), joint='curve')
    for x, y in ((92, 108), (118, 109), (144, 110), (166, 111)):
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=GOLD, outline=GOLDD)
        d.ellipse(sc([(x - 1.6, y - 2), (x - 0.2, y - 0.6)]), fill=(255, 246, 200, 255))
    d.line(sc([(40, 124), (54, 116), (40, 108)]), fill=GOLD, width=int(1.4 * S), joint='curve')
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the trigger cocked up on its back, and the little second spine behind it
    d.polygon(sc([(82, 66), (88, 34), (94, 36), (92, 66)]), fill=(150, 156, 176, 255), outline=OL)
    d.polygon(sc([(96, 66), (100, 50), (104, 52), (104, 66)]), fill=(150, 156, 176, 255), outline=OL)
    d.line(sc([(84, 62), (89, 38)]), fill=(210, 214, 226, 255), width=int(0.6 * S))
    # the pectoral fin
    d.polygon(sc(smooth([(76, 112), (90, 100), (96, 106), (90, 120)], 4)), fill=(90, 100, 150, 180), outline=OL)
    # the buck-toothed mouth and its pale lips
    d.ellipse(sc([(16, 106), (28, 120)]), fill=(214, 190, 150, 255), outline=OL)
    d.rectangle(sc([(16, 111), (21, 116)]), fill=(250, 246, 230, 255), outline=OL)
    d.line(sc([(18.5, 111), (18.5, 116)]), fill=OL, width=int(0.5 * S))
    eye(d, 66, 92, 4.4, iris=(150, 110, 40, 255))
    return outlined(im, 1.2)


def porter_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 18), (112, 60), (112, 120), (112, 176)], 10)
    top, bot = tubei(spine, [8, 26, 22, 8])
    body = top + bot[::-1]
    # the tail, and the soft fins showing at the edges
    d.polygon(sc(smooth([(108, 172), (92, 206), (104, 200), (112, 190), (120, 200), (132, 206), (116, 172)], 4)), fill=FIN, outline=OL)
    for s in (1, -1):
        d.polygon(sc(smooth([(112 + s * 8, 110), (112 + s * 14, 130), (112 + s * 10, 160), (112 + s * 4, 168)], 4)), fill=FIN, outline=OL)
        d.polygon(sc(smooth([(112 + s * 12, 64), (112 + s * 28, 72), (112 + s * 24, 80), (112 + s * 11, 76)], 4)), fill=(90, 100, 150, 200), outline=OL)
    d.polygon(sc(body), fill=NAVY)
    shade(im, mask_of(blob(112, 90, 4, 60)), NAVYD[:3] + (220,), 4)
    d = ImageDraw.Draw(im)
    for s in (1, -1):
        line = spline([(112 + s * 8, 56), (112 + s * 10, 100), (112 + s * 7, 140), (112 + s * 3, 170)], 8)
        d.line(sc(line), fill=GOLDD, width=int(2.4 * S), joint='curve')
        d.line(sc(line), fill=GOLD, width=int(1.4 * S), joint='curve')
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    d.line(sc([(112, 54), (112, 84)]), fill=(150, 156, 176, 255), width=int(2.4 * S))         # the trigger, laid down
    d.ellipse(sc([(108, 12), (116, 22)]), fill=(214, 190, 150, 255), outline=OL)
    for s in (1, -1): eye(d, 112 + s * 10, 44, 3.0, iris=(150, 110, 40, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the drain snakehead: a pipe gone green
OLIVE, OLIVED, OLIVEL = (92, 104, 56, 255), (40, 48, 24, 255), (168, 164, 110, 255)
VERD = (96, 170, 140, 255)


def snake_side():
    rnd = random.Random(1717)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(14, 110), (60, 106), (110, 112), (160, 108), (204, 112)], 10)
    top, bot = tubei(spine, [22, 32, 30, 26, 16])
    # one long fin down its back and another under it, behind the body; a rounded tail
    dor_b = [p for p in top if 60 < p[0] < 200]
    dor_t = [(x, y - 9 - 2 * math.sin(x / 9.0)) for x, y in dor_b]
    anl_b = [p for p in bot if 112 < p[0] < 200]
    anl_t = [(x, y + 8 + 1.5 * math.sin(x / 8.0)) for x, y in anl_b]
    for b, t in ((dor_b, dor_t), (anl_b, anl_t)):
        d.polygon(sc(t + b[::-1]), fill=OLIVED[:3] + (230,), outline=OL)
        rays(d, b, t, 26, OLIVE[:3] + (200,))
    fan = [(196, 104)] + [(204 + 18 * math.cos(a), 112 + 17 * math.sin(a)) for a in [(-80 + 16 * k) * math.pi / 180 for k in range(11)]] + [(196, 120)]
    d.polygon(sc(fan), fill=OLIVED[:3] + (230,), outline=OL)
    rays(d, [(198, 110), (198, 114)], fan[1:-1], 10, OLIVE[:3] + (200,))
    body = top + bot[::-1]
    d.polygon(sc(body), fill=OLIVE)
    shade(im, mask_of(blob(110, 124, 100, 6)), OLIVEL[:3] + (190,), 5)            # the pale belly
    # the dark saddles down its back, ragged like rust through the paint
    m = new(); md = ImageDraw.Draw(m)
    for k, x in enumerate(range(44, 204, 17)):
        w = rnd.uniform(6, 9)
        md.polygon(sc([(x - w, 92), (x + w, 92), (x + w * 0.4 + rnd.uniform(-3, 3), 118), (x - w * 0.4 + rnd.uniform(-3, 3), 116)]), fill=OLIVED[:3] + (200,))
    m = m.filter(ImageFilter.GaussianBlur(1.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    mottle(im, body, rnd, 60, [VERD[:3] + (170,), (140, 200, 170, 150)], 0.6, 1.6, 0.4)      # verdigris
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the flat head: big scales on top like a snake's, the wide mouth with its fangs, the red eye
    for k, (x, y) in enumerate([(24, 100), (34, 97), (44, 96), (30, 103), (40, 102)]):
        d.arc(sc([(x - 5, y - 3), (x + 5, y + 4)]), 180, 360, fill=OLIVED, width=int(0.9 * S))
    jaw = [(10, 114), (22, 117), (38, 118), (46, 116)]
    d.line(sc(jaw), fill=OL, width=int(1.2 * S), joint='curve')
    for x in (16, 22, 28, 34):
        d.polygon(sc([(x - 1.2, 116.5), (x, 120), (x + 1.2, 116.5)]), fill=(246, 240, 220, 255))
    d.polygon(sc(smooth([(62, 118), (76, 128), (72, 134), (60, 126)], 4)), fill=OLIVED[:3] + (230,), outline=OL)   # the pectoral fin
    eye(d, 26, 106, 3.4, iris=(190, 50, 30, 255))
    return outlined(im, 1.2)


def snake_top():
    rnd = random.Random(1718)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 12), (114, 60), (108, 120), (114, 170), (112, 204)], 10)
    top, bot = tubei(spine, [18, 26, 24, 20, 8])
    body = top + bot[::-1]
    d.polygon(sc(smooth([(108, 196), (106, 212), (112, 220), (118, 212), (116, 196)], 4)), fill=OLIVED, outline=OL)
    for s in (1, -1):
        d.polygon(sc(smooth([(112 + s * 11, 52), (112 + s * 24, 60), (112 + s * 20, 66), (112 + s * 10, 62)], 4)), fill=OLIVED, outline=OL)
    d.polygon(sc(body), fill=OLIVE)
    m = new(); md = ImageDraw.Draw(m)
    for y in range(44, 200, 16):                                       # the saddles across its back
        w = rnd.uniform(5, 7)
        md.ellipse(sc([(96, y - w), (128, y + w)]), fill=OLIVED[:3] + (210,))
    m = m.filter(ImageFilter.GaussianBlur(1.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    mottle(im, body, rnd, 50, [VERD[:3] + (170,), (140, 200, 170, 150)], 0.6, 1.5, 0.4)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(113, 50), (110, 120), (114, 170), (112, 198)], 8)), fill=OLIVED, width=int(1.6 * S), joint='curve')   # the long fin, edge on
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    for x, y in ((106, 20), (118, 20), (112, 28), (104, 32), (120, 32)):
        d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=OLIVED, width=int(0.9 * S))
    for s in (1, -1): eye(d, 112 + s * 9, 22, 2.6, iris=(190, 50, 30, 255))
    return outlined(im, 1.2)


# save_all('Fish_Pit_NightPorter', porter_side(), porter_top(), flip=True)   # redrawn in art_redraw595.py
save_all('Fish_Pit_DrainShark', snake_side(), snake_top(), flip=True)
print('ok')
