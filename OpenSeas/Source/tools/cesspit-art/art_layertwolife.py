# Layer two's new life (PitLayerTwoLife.cs): four creatures, one for each of the second layer's seasons.
#   Fish_Pit_PistolShrimp   a small banded shrimp with one claw as big as its body, the snapping claw, red and white
#   Fish_Pit_CleanerShrimp  a yellow shrimp with a red band down each side of its back and a white stripe between, long
#                           white feelers
#   Fish_Pit_GiantIsopod    a woodlouse as long as a dog, lilac-grey plates, big dark eyes, a fan of a tail
#   Fish_Pit_EmperorPenguin a big penguin flying through the water: black back, white belly, the gold at its ears
#   FishAnimal/<def>_{east,north,south}.png 224x224 (east side view facing right, north top view head up, south flipped)
#   Cesspit/Fish/<def>.png 128x128 (the side view)
#   python art_layertwolife.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the pistol shrimp
P1, P2, P3, PW = (214, 120, 82, 255), (176, 84, 58, 255), (240, 170, 130, 255), (246, 236, 220, 255)
PC1, PC2 = (200, 46, 40, 255), (150, 28, 30, 255)


def pistol_side():
    im = new(); d = ImageDraw.Draw(im)
    # walking legs and the swimmerets under the tail
    for k in range(5):
        x = 112 + k * 9
        d.line(sc([(x, 122), (x + 4, 134), (x + 1, 144)]), fill=P2, width=int(1.8 * S), joint='curve')
    for k in range(4):
        x = 64 + k * 11
        d.line(sc([(x, 124), (x - 3, 134)]), fill=P2, width=int(2.2 * S))
    # tail fan
    d.polygon(sc([(36, 106), (12, 92), (8, 110), (14, 128), (36, 120)]), fill=P1, outline=OL)
    d.line(sc([(34, 112), (12, 110)]), fill=P2, width=int(1.0 * S))
    # the body: abdomen segments banded with pale, then the smooth carapace
    spine = [(34, 112), (46, 110), (58, 107), (70, 105), (82, 105), (94, 106), (104, 108)]
    seg_body(d, spine, [14, 18, 22, 25, 28, 30, 32], [P1, P3])
    d.polygon(sc([(96, 92), (140, 90), (160, 100), (162, 112), (150, 124), (100, 126), (94, 110)]), fill=P1, outline=OL)
    d.line(sc([(100, 96), (140, 94), (156, 102)]), fill=P3, width=int(2.2 * S), joint='curve')
    # the hood over the eyes, and the eyes peering out under it
    d.polygon(sc([(146, 94), (166, 96), (170, 104), (154, 106)]), fill=P3, outline=OL)
    d.ellipse(sc([(160, 103), (168, 110)]), fill=OL)
    d.ellipse(sc([(161.5, 104.5), (166, 108.5)]), fill=(50, 40, 30, 255))
    # feelers
    feeler(d, curve((166, 104), (196, 84), (216, 98)), P3, 1.0)
    feeler(d, curve((166, 106), (192, 70), (214, 62)), P3, 0.9)
    # the small claw
    d.line(sc([(150, 118), (168, 124), (180, 120)]), fill=P1, width=int(3.2 * S), joint='curve')
    # the snapping claw: as big as its body, red, white-tipped, the hammer up
    d.line(sc([(140, 120), (156, 132), (168, 134)]), fill=OL, width=int(9 * S), joint='curve')
    d.line(sc([(140, 120), (156, 132), (168, 134)]), fill=PC2, width=int(7 * S), joint='curve')
    claw = [(164, 120), (196, 116), (212, 124), (214, 134), (200, 142), (166, 146), (158, 134)]
    d.polygon(sc(claw), fill=PC1, outline=OL)
    d.line(sc([(166, 124), (196, 120), (208, 126)]), fill=(236, 110, 96, 255), width=int(2.4 * S), joint='curve')
    d.polygon(sc([(204, 124), (214, 126), (216, 134), (206, 136)]), fill=PW, outline=OL)     # white tip
    # the dactyl, the hammer, cocked up and open
    d.polygon(sc([(196, 120), (206, 104), (220, 100), (218, 108), (208, 118)]), fill=PC1, outline=OL)
    d.polygon(sc([(214, 100), (220, 100), (219, 107), (214, 107)]), fill=PW)
    # white bands across the tail
    for k in range(3):
        x = 52 + k * 14
        d.line(sc([(x, 99 - k * 1.5), (x + 1, 116 + k * 0.8)]), fill=PW, width=int(2.4 * S))
    return outlined(im, 1.4)


def pistol_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 106
    # tail fan at the bottom
    d.polygon(sc([(cx - 10, 176), (cx - 24, 204), (cx, 198), (cx + 24, 204), (cx + 10, 176)]), fill=P1, outline=OL)
    # the abdomen, a stack of banded plates
    for k in range(6):
        y = 168 - k * 13
        w = 14 + k * 1.6
        d.rounded_rectangle(sc([(cx - w, y - 8), (cx + w, y + 7)]), radius=int(5 * S), fill=P1 if k % 2 else P3, outline=OL)
        d.line(sc([(cx - w + 3, y + 3), (cx + w - 3, y + 3)]), fill=PW, width=int(1.6 * S))
    # walking legs
    for k in range(4):
        y = 82 + k * 9
        for sgn in (-1, 1):
            d.line(sc([(cx + sgn * 16, y), (cx + sgn * 30, y + 4), (cx + sgn * 34, y + 12)]), fill=P2, width=int(1.8 * S), joint='curve')
    # carapace
    d.ellipse(sc([(cx - 22, 52), (cx + 22, 104)]), fill=P1, outline=OL)
    d.line(sc([(cx, 56), (cx, 100)]), fill=P3, width=int(2.0 * S))
    d.polygon(sc([(cx - 12, 56), (cx, 40), (cx + 12, 56)]), fill=P3, outline=OL)     # the hood
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 6 - 3, 44), (cx + sgn * 6 + 3, 50)]), fill=OL)
        feeler(d, curve((cx + sgn * 4, 42), (cx + sgn * 20, 14), (cx + sgn * 36, 6)), P3, 0.9)
    # the small claw on the left, the big snapping claw on the right
    d.line(sc([(cx - 18, 62), (cx - 34, 46), (cx - 34, 30)]), fill=P1, width=int(3.4 * S), joint='curve')
    d.line(sc([(cx + 18, 64), (cx + 36, 56)]), fill=OL, width=int(9 * S))
    d.line(sc([(cx + 18, 64), (cx + 36, 56)]), fill=PC2, width=int(7 * S))
    claw = [(cx + 30, 64), (cx + 28, 40), (cx + 36, 16), (cx + 50, 8), (cx + 62, 16), (cx + 60, 44), (cx + 48, 66)]
    d.polygon(sc(claw), fill=PC1, outline=OL)
    d.line(sc([(cx + 38, 58), (cx + 36, 30), (cx + 44, 16)]), fill=(236, 110, 96, 255), width=int(2.4 * S), joint='curve')
    d.polygon(sc([(cx + 42, 12), (cx + 50, 6), (cx + 58, 12), (cx + 50, 18)]), fill=PW, outline=OL)
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the cleaner shrimp
C1, C2, CR, CW = (236, 196, 70, 255), (200, 150, 44, 255), (206, 40, 46, 255), (250, 248, 240, 255)


def cleaner_side():
    im = new(); d = ImageDraw.Draw(im)
    # long thin legs, white
    for k in range(5):
        x = 112 + k * 9
        d.line(sc([(x, 120), (x + 6, 136), (x + 3, 150)]), fill=CW, width=int(1.5 * S), joint='curve')
    for k in range(4):
        x = 60 + k * 11
        d.line(sc([(x, 122), (x - 3, 132)]), fill=C2, width=int(2.0 * S))
    # tail fan with white spots
    d.polygon(sc([(30, 98), (6, 82), (2, 104), (10, 124), (30, 112)]), fill=CR, outline=OL)
    for x, y in ((10, 92), (8, 116)):
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=CW)
    # the arched body
    spine = [(28, 104), (40, 99), (54, 95), (68, 93), (82, 93), (96, 96), (106, 100)]
    seg_body(d, spine, [12, 17, 21, 25, 28, 32, 34], [C1, (228, 186, 62, 255)])
    d.polygon(sc([(98, 84), (140, 82), (160, 92), (162, 106), (150, 120), (100, 122), (94, 102)]), fill=C1, outline=OL)
    # the red band along the back and the white stripe on top of it, head to tail
    back = curve((30, 99), (96, 74), (160, 86), 40)
    d.line(sc(back), fill=CR, width=int(9 * S), joint='curve')
    d.line(sc(back), fill=CW, width=int(3.2 * S), joint='curve')
    # eye and the long white feelers
    d.ellipse(sc([(152, 88), (164, 100)]), fill=OL)
    d.ellipse(sc([(154, 90), (162, 98)]), fill=(60, 30, 30, 255))
    d.ellipse(sc([(155, 91), (158, 94)]), fill=(255, 255, 255, 230))
    feeler(d, curve((162, 96), (210, 40), (220, 8)), CW, 1.1)
    feeler(d, curve((160, 94), (190, 30), (176, 4)), CW, 1.1)
    feeler(d, curve((164, 100), (200, 100), (220, 116)), C1, 0.9)
    # its little picking claws
    d.line(sc([(150, 116), (170, 124), (178, 118)]), fill=CW, width=int(2.0 * S), joint='curve')
    d.line(sc([(146, 118), (164, 132), (174, 130)]), fill=CW, width=int(2.0 * S), joint='curve')
    return outlined(im, 1.4)


def cleaner_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx - 12, 178), (cx - 26, 206), (cx, 198), (cx + 26, 206), (cx + 12, 178)]), fill=CR, outline=OL)
    for sgn in (-1, 1): d.ellipse(sc([(cx + sgn * 16 - 2.5, 196), (cx + sgn * 16 + 2.5, 201)]), fill=CW)
    for k in range(4):
        y = 84 + k * 9
        for sgn in (-1, 1):
            d.line(sc([(cx + sgn * 14, y), (cx + sgn * 32, y + 6), (cx + sgn * 38, y + 16)]), fill=CW, width=int(1.5 * S), joint='curve')
    for k in range(6):
        y = 168 - k * 13
        w = 12 + k * 1.6
        d.rounded_rectangle(sc([(cx - w, y - 8), (cx + w, y + 7)]), radius=int(5 * S), fill=C1, outline=OL)
    d.ellipse(sc([(cx - 20, 52), (cx + 20, 106)]), fill=C1, outline=OL)
    # the two red bands with the white stripe between, all the way down
    for sgn in (-1, 1):
        d.line(sc([(cx + sgn * 6, 54), (cx + sgn * 7, 110), (cx + sgn * 5, 180)]), fill=CR, width=int(7 * S), joint='curve')
    d.line(sc([(cx, 52), (cx, 182)]), fill=CW, width=int(4 * S))
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 11 - 4, 46), (cx + sgn * 11 + 4, 54)]), fill=OL)
        feeler(d, curve((cx + sgn * 5, 50), (cx + sgn * 30, 10), (cx + sgn * 60, 2)), CW, 1.1)
        d.line(sc([(cx + sgn * 14, 70), (cx + sgn * 28, 52), (cx + sgn * 26, 40)]), fill=CW, width=int(2.2 * S), joint='curve')
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the giant isopod
I1, I2, I3, IL = (190, 172, 196, 255), (150, 130, 160, 255), (220, 206, 222, 255), (112, 94, 120, 255)


def isopod_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, base = 112, 140
    # the legs, seven pairs, under the arch
    for k in range(7):
        x = 50 + k * 19
        d.line(sc([(x, base - 6), (x + 4, base + 6), (x + 1, base + 14)]), fill=IL, width=int(3.0 * S), joint='curve')
    # the tail fan, flat behind
    d.polygon(sc([(30, 128), (8, 132), (6, 144), (32, 146)]), fill=I2, outline=OL)
    # the arched back of overlapping plates, tail first
    n = 9
    for k in range(n):
        x0 = 28 + k * 18
        h = 46 * math.sin(math.pi * (k + 0.7) / (n + 0.4)) ** 0.7 + 12
        poly = [(x0, base)] + [(x0 + 13 - 13 * math.cos(t), base - h * (0.78 + 0.22 * math.sin(t))) for t in np.linspace(0, math.pi, 12)] + [(x0 + 26, base)]
        d.polygon(sc(poly), fill=I1 if k % 2 else I3, outline=OL)
        d.line(sc([(x0 + 3, base - h * 0.8), (x0 + 22, base - h * 0.8)]), fill=I3, width=int(1.6 * S))
        d.line(sc([(x0 + 2, base - 5), (x0 + 24, base - 5)]), fill=I2, width=int(3.0 * S))
    # the head, a blunt helmet with the big dark eye
    d.polygon(sc([(186, base), (188, base - 38), (204, base - 32), (214, base - 14), (210, base)]), fill=I1, outline=OL)
    eye_p = [(190, base - 34), (208, base - 28), (206, base - 14), (192, base - 18)]
    d.polygon(sc(eye_p), fill=(26, 22, 30, 255))
    for k in range(10):
        x = 193 + (k % 4) * 3.2; y = base - 30 + (k // 4) * 3.4
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(90, 90, 110, 255))
    feeler(d, curve((210, base - 10), (222, base - 4), (220, base + 10)), I2, 1.6)
    feeler(d, curve((212, base - 18), (222, base - 28), (218, base - 40)), I2, 1.2)
    return outlined(im, 1.5)


def isopod_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for k in range(7):
        y = 64 + k * 17
        for sgn in (-1, 1):
            d.line(sc([(cx + sgn * 40, y), (cx + sgn * 52, y + 6)]), fill=IL, width=int(3.0 * S))
    # tail fan
    d.polygon(sc([(cx - 22, 186), (cx - 30, 210), (cx, 216), (cx + 30, 210), (cx + 22, 186)]), fill=I2, outline=OL)
    # plates, tail first, an oval of bands
    n = 10
    for k in range(n):
        y = 190 - k * 14
        w = 44 * math.sin(math.pi * (k + 1.2) / (n + 1.6)) ** 0.5
        d.rounded_rectangle(sc([(cx - w, y - 12), (cx + w, y + 4)]), radius=int(7 * S), fill=I1 if k % 2 else I3, outline=OL)
        d.line(sc([(cx - w + 6, y - 8), (cx + w - 6, y - 8)]), fill=I3, width=int(1.4 * S))
    # head
    d.ellipse(sc([(cx - 30, 28), (cx + 30, 62)]), fill=I1, outline=OL)
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 14, 34), (cx + sgn * 28, 38), (cx + sgn * 26, 52), (cx + sgn * 14, 48)]), fill=(26, 22, 30, 255))
        feeler(d, curve((cx + sgn * 8, 30), (cx + sgn * 20, 12), (cx + sgn * 36, 8)), I2, 1.4)
        feeler(d, curve((cx + sgn * 4, 30), (cx + sgn * 8, 18), (cx + sgn * 14, 14)), I2, 1.0)
    return outlined(im, 1.5)


# ---------------------------------------------------------------- the emperor penguin
K1, K2, WB, GO, GO2 = (34, 38, 52, 255), (70, 78, 98, 255), (244, 244, 236, 255), (246, 184, 52, 255), (250, 226, 140, 255)


def penguin_side():
    im = new(); d = ImageDraw.Draw(im)
    # flying through the water, head to the right
    body = []
    for i in range(80):
        a = 2 * math.pi * i / 80
        x = 104 + 84 * math.cos(a)
        y = 112 + 30 * math.sin(a) * (1 - 0.35 * max(0, math.cos(a)) ** 3) * (1 + 0.15 * max(0, -math.cos(a)))
        body.append((x, y))
    d.polygon(sc(body), fill=WB)
    # the black back over the top half, coming down to a line along the flank
    back = [(p[0], p[1]) for p in body if p[1] <= 112] + [(26, 116)]
    d.polygon(sc(curve((22, 114), (100, 118), (186, 108), 30) + [(186, 96), (150, 80), (100, 80), (40, 92)]), fill=K1)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the head: black, with the gold ear patch running down into a pale yellow breast
    d.ellipse(sc([(168, 90), (206, 120)]), fill=K1)
    d.polygon(sc([(178, 112), (190, 104), (198, 110), (176, 126), (160, 128)]), fill=GO)
    d.polygon(sc([(160, 128), (176, 126), (150, 136), (132, 136)]), fill=GO2)
    # the beak, long, with the orange stripe along the lower mandible
    d.polygon(sc([(202, 100), (222, 106), (204, 112)]), fill=K1, outline=OL)
    d.line(sc([(204, 110), (218, 107)]), fill=(240, 130, 90, 255), width=int(1.8 * S))
    d.ellipse(sc([(192, 99), (197, 104)]), fill=(20, 20, 24, 255))
    d.ellipse(sc([(193, 99.5), (195, 101.5)]), fill=(200, 200, 210, 255))
    # the flipper, swept back, black above and pale under
    d.polygon(sc([(132, 112), (100, 132), (70, 142), (94, 120), (122, 106)]), fill=K2, outline=OL)
    d.line(sc([(126, 114), (96, 130), (74, 140)]), fill=(190, 196, 210, 255), width=int(1.6 * S))
    # the feet tucked behind, and the stub of tail
    d.polygon(sc([(28, 110), (12, 106), (14, 118)]), fill=K1, outline=OL)
    d.polygon(sc([(40, 124), (26, 132), (40, 134), (50, 128)]), fill=(56, 50, 52, 255), outline=OL)
    # a trail of bubbles from its feathers
    for k, (x, y, r) in enumerate(((10, 96, 2.2), (4, 86, 1.6), (14, 82, 1.2), (6, 72, 1.0))):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(210, 230, 250, 255), width=int(0.8 * S))
    return outlined(im, 1.4)


def penguin_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # flippers spread
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 20, 80), (cx + sgn * 62, 118), (cx + sgn * 70, 134), (cx + sgn * 22, 110)]), fill=K2, outline=OL)
    # the torpedo of the body, black back
    d.ellipse(sc([(cx - 30, 46), (cx + 30, 196)]), fill=K1, outline=OL)
    d.polygon(sc([(cx - 8, 194), (cx, 212), (cx + 8, 194)]), fill=K1, outline=OL)
    # the white of the flanks showing at the sides
    for sgn in (-1, 1):
        d.line(sc(curve((cx + sgn * 26, 90), (cx + sgn * 30, 140), (cx + sgn * 20, 186))), fill=WB, width=int(3 * S), joint='curve')
    # head, the gold ear patches either side
    d.ellipse(sc([(cx - 18, 18), (cx + 18, 58)]), fill=K1, outline=OL)
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 14, 40), (cx + sgn * 20, 50), (cx + sgn * 22, 66), (cx + sgn * 14, 60)]), fill=GO)
    d.polygon(sc([(cx - 4, 20), (cx, 2), (cx + 4, 20)]), fill=K1, outline=OL)
    d.line(sc([(cx + 1.5, 18), (cx + 0.5, 6)]), fill=(240, 130, 90, 255), width=int(1.2 * S))
    return outlined(im, 1.4)


save_all('Fish_Pit_PistolShrimp', pistol_side(), pistol_top())
save_all('Fish_Pit_CleanerShrimp', cleaner_side(), cleaner_top())
save_all('Fish_Pit_GiantIsopod', isopod_side(), isopod_top())
save_all('Fish_Pit_EmperorPenguin', penguin_side(), penguin_top())
print('ok')
