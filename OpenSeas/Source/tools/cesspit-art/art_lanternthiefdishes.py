# The Lantern Thief's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureLanternThief.png   thief's lantern nigiri: three nigiri on a black slate, the blue-white throat
#                                       meat still glowing, a black rind of skin along each slice
#   Cooking/SignatureLanternBroth.png   black broth: a black lacquer bowl of broth black as ink, a slick of blue light
#                                       turning on it, pale slices of the flesh and a scatter of blue beads
#   python art_lanternthiefdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (28, 26, 30, 255)
RICE, RICE2 = (238, 236, 226, 255), (206, 204, 194, 255)
MEAT, MEAT2, SKIN = (150, 206, 255, 255), (216, 240, 255, 255), (30, 34, 48, 255)
BLUE = (110, 190, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def glow(size, at, r, col, strength=1.0, sx=1.0, sy=1.0):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(g)
    x, y = at
    for k in range(10, 0, -1):
        rr = r * k / 10
        a = int(255 * strength * (1 - k / 10) ** 1.5)
        d.ellipse([(x - rr * sx) * S, (y - rr * sy) * S, (x + rr * sx) * S, (y + rr * sy) * S], fill=col + (a,))
    return g.filter(ImageFilter.GaussianBlur(r * S * 0.2))


def rrect(d, box, r, fill, outline=OL, w=3):
    x0, y0, x1, y1 = box
    d.rounded_rectangle([x0 * S, y0 * S, x1 * S, y1 * S], radius=r * S, fill=fill, outline=outline, width=w * S)


def nigiri():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the slate
    d.polygon(sc([(10, 34), (118, 26), (122, 96), (14, 106)]), fill=OL)
    d.polygon(sc([(13, 37), (115, 29), (118, 93), (17, 102)]), fill=(52, 56, 64, 255))
    d.line(sc([(18, 40), (110, 33)]), fill=(84, 90, 100, 255), width=2 * S)
    im.alpha_composite(glow(im.size, (64, 64), 46, BLUE, 0.55, 1.2, 0.7))
    d = ImageDraw.Draw(im)
    for k, (cx, cy) in enumerate([(36, 70), (64, 62), (92, 54)]):
        rrect(d, (cx - 15, cy - 4, cx + 15, cy + 14), 6, RICE)
        d.line(sc([(cx - 10, cy + 9), (cx + 10, cy + 9)]), fill=RICE2, width=2 * S)
        # the slice over it, glowing, its black rind of skin along the far edge
        sl = [(cx - 18, cy + 1), (cx - 16, cy - 9), (cx + 16, cy - 12), (cx + 19, cy - 2), (cx + 12, cy + 3), (cx - 12, cy + 5)]
        d.polygon(sc(sl), fill=OL)
        d.polygon(sc([(cx - 15.5, cy), (cx - 14, cy - 7), (cx + 14.5, cy - 10), (cx + 16.5, cy - 2.5), (cx + 11, cy + 1.5), (cx - 11, cy + 3)]), fill=MEAT)
        d.line(sc([(cx - 14, cy - 7), (cx + 14.5, cy - 10)]), fill=SKIN, width=int(2.4 * S))
        d.line(sc([(cx - 9, cy - 3), (cx + 9, cy - 5.5)]), fill=MEAT2, width=2 * S)
        for j in range(3):
            d.line(sc([(cx - 8 + j * 7, cy - 6), (cx - 11 + j * 7, cy + 1)]), fill=(120, 180, 240, 255), width=S)
    # a little heap of something pale and a dab of black
    d.ellipse(sc([(96, 78), (112, 90)]), fill=OL); d.ellipse(sc([(98, 80), (110, 88)]), fill=(40, 40, 52, 255))
    d.ellipse(sc([(100, 81), (104, 84)]), fill=(90, 100, 130, 255))
    return im


def broth():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 14), (118, 116)]), fill=OL)                 # the bowl, black lacquer, a red rim inside
    d.ellipse(sc([(14, 18), (114, 112)]), fill=(48, 30, 34, 255))
    d.ellipse(sc([(18, 22), (110, 108)]), fill=(150, 36, 40, 255))
    d.ellipse(sc([(22, 26), (106, 104)]), fill=(10, 10, 16, 255))   # the broth, black as ink
    im.alpha_composite(glow(im.size, (64, 64), 30, BLUE, 0.75))
    d = ImageDraw.Draw(im)
    # the slick of light turning on it
    for k in range(3):
        r = 14 + k * 9
        a0 = k * 70
        d.arc([(64 - r) * S, (64 - r * 0.92) * S, (64 + r) * S, (64 + r * 0.92) * S], a0, a0 + 150, fill=(140, 210, 255, 220 - k * 50), width=2 * S)
    # pale slices of the flesh
    for (cx, cy, a) in [(46, 50, -20), (80, 56, 25), (60, 82, 5)]:
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        def oval(rx, ry, bulge=0.0):
            out = []
            for k in range(24):
                t = k / 24 * 2 * math.pi
                x, y = rx * math.cos(t), ry * math.sin(t) + bulge * math.cos(t) ** 2
                out.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
            return out
        d.polygon(sc(oval(12.5, 6.5, 1.5)), fill=OL)
        d.polygon(sc(oval(10.5, 4.6, 1.2)), fill=MEAT)
        rind = oval(10.5, 4.6, 1.2)[13:23]
        d.line(sc(rind), fill=SKIN, width=int(2.2 * S), joint='curve')
        hl = oval(6, 2, 0.5)[2:8]
        d.line(sc(hl), fill=MEAT2, width=S, joint='curve')
    for (x, y) in [(36, 74), (90, 80), (70, 40), (54, 66), (84, 70), (42, 88)]:   # blue beads
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(150, 215, 255, 255))
    d.arc([22 * S, 26 * S, 106 * S, 104 * S], 200, 260, fill=(255, 255, 255, 70), width=2 * S)
    return im


for name, fn in (('SignatureLanternThief', nigiri), ('SignatureLanternBroth', broth)):
    p = os.path.join(T, 'Cooking', name + '.png')
    im = fn()
    if name == 'SignatureLanternThief': im = im.crop((8 * S, 10 * S, 124 * S, 126 * S))
    im.resize((128, 128), Image.LANCZOS).save(p)
