# The Stormwing's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureStormwing.png  storm usuzukuri: its pale flesh cut so thin the plate shows through, fanned round a
#                                   round grey slate in overlapping slices that heap up like a cloudbank, spring onion
#                                   and a twist of citrus in the middle, red-brown flecks of sansho over it
#   Cooking/SignatureEiHire.png     storm ei-hire: strips of its wind-dried wing grilled till they curl, amber at the
#                                   edges with charred stripes, piled on a pale wooden board, sea salt and a little dish
#                                   of sharp sauce
#   python art_stormwingdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
SLATE, SLATE2, SLATEHI = (84, 90, 100, 255), (60, 64, 74, 255), (120, 128, 140, 255)
FLESH, FLESHE = (240, 236, 242, 200), (196, 200, 214, 255)
ONION, CITRUS, CITRUS2, SANSHO = (130, 190, 90, 255), (250, 214, 70, 255), (220, 170, 40, 255), (130, 60, 40, 255)
BOARD, BOARD2, BOARDHI = (214, 186, 140, 255), (178, 146, 100, 255), (236, 214, 176, 255)
FIN, FIN2, FINHI, CHAR = (214, 160, 90, 255), (170, 110, 56, 255), (244, 208, 150, 255), (80, 46, 24, 255)
SALT, SAUCE, DISH = (246, 244, 238, 255), (190, 70, 40, 255), (236, 232, 226, 255)
def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow_ellipse(im, box, a=90):
    lay = new(); x0, y0, x1, y1 = box
    ImageDraw.Draw(lay).ellipse(sc([(x0 + 2, y0 + 3), (x1 + 2, y1 + 3)]), fill=(20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))



def usuzukuri():
    rnd = random.Random(41)
    im = new()
    shadow_ellipse(im, (8, 18, 120, 114))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 18), (120, 114)]), fill=SLATE2, outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(12, 22), (116, 110)]), fill=SLATE, outline=None)
    for k in range(9):                                                                          # the slate's grain
        y = 30 + k * 8.5
        d.line(sc([(20 + rnd.uniform(0, 6), y), (108 - rnd.uniform(0, 6), y + rnd.uniform(-1.5, 1.5))]), fill=SLATE2, width=int(0.6 * S))
    d.arc(sc([(16, 26), (112, 106)]), 200, 290, fill=SLATEHI, width=int(1.6 * S))
    cx, cy = 64, 66
    # the slices, fanned round in a ring, each thin enough to see the slate through, heaped higher at the back
    n = 18
    for k in range(n):
        a = math.radians(-90 + k * 360.0 / n)
        heap = 1.0 + 0.18 * math.sin(a)
        sx, sy = cx + math.cos(a) * 30, cy + math.sin(a) * 25 * heap
        pts = []
        for j in range(24):
            u = j / 23.0 * 2 * math.pi
            px, py = math.cos(u) * 14, math.sin(u) * 6.5
            ang = a + math.pi / 2 + 0.35
            pts.append((sx + px * math.cos(ang) - py * math.sin(ang), sy + (px * math.sin(ang) + py * math.cos(ang)) * 0.85))
        g = new(); gd = ImageDraw.Draw(g)
        gd.polygon(sc(pts), fill=FLESH, outline=FLESHE)
        gd.line(sc(pts[2:9]), fill=(255, 255, 255, 230), width=int(0.8 * S))
        im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # the middle: spring onion and a twist of citrus
    for k in range(10):
        x, y = cx + rnd.uniform(-8, 8), cy + rnd.uniform(-6, 6)
        d.ellipse(sc([(x - 2.4, y - 2), (x + 2.4, y + 2)]), fill=ONION, outline=OL, width=int(0.5 * S))
        d.ellipse(sc([(x - 0.9, y - 0.8), (x + 0.9, y + 0.8)]), fill=(200, 236, 170, 255))
    tw = [(cx - 2 + math.cos(t * 0.5) * (3 + t * 0.6), cy - 10 + t * 1.3) for t in range(14)]
    d.line(sc(tw), fill=OL, width=int(3.4 * S)); d.line(sc(tw), fill=CITRUS, width=int(2.0 * S)); d.line(sc(tw), fill=CITRUS2, width=int(0.6 * S))
    # sansho over all of it
    for k in range(60):
        a = rnd.uniform(0, 6.283); r = rnd.uniform(4, 40)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=SANSHO)
    save(im, 'SignatureStormwing')


def eihire():
    rnd = random.Random(43)
    im = new()
    shadow_ellipse(im, (10, 30, 118, 112), a=70)
    d = ImageDraw.Draw(im)
    board = [(10, 40), (112, 28), (120, 96), (18, 110)]
    d.polygon(sc(board), fill=BOARD, outline=OL)
    for k in range(7):                                                                          # the grain of the board
        t = (k + 0.5) / 7.0
        a = (10 + (18 - 10) * t, 40 + (110 - 40) * t); b = (112 + (120 - 112) * t, 28 + (96 - 28) * t)
        d.line(sc([a, b]), fill=BOARD2, width=int(0.6 * S))
    d.line(sc([(12, 41), (111, 29)]), fill=BOARDHI, width=int(1.2 * S))
    # the strips, curled at their ends, amber at the edges with the grill's stripes
    strips = []
    for k in range(7):
        x, y = rnd.uniform(30, 86), rnd.uniform(46, 92)
        a = rnd.uniform(-0.6, 0.6) + (0.3 if k % 2 else -0.3)
        L = rnd.uniform(22, 34)
        strips.append((y, x, a, L))
    strips.sort()
    for y, x, a, L in strips:
        ca, sa = math.cos(a), math.sin(a)
        pts = []
        for j in range(12):
            t = j / 11.0
            curl = 3.5 * (t ** 3)
            pts.append((x + ca * (t - 0.5) * L - sa * curl, y + sa * (t - 0.5) * L + ca * curl))
        top = [(px - sa * 4.6, py + ca * 4.6) for px, py in pts]; bot = [(px + sa * 4.6, py - ca * 4.6) for px, py in pts]
        g = new(); gd = ImageDraw.Draw(g)
        poly = top + bot[::-1]
        gd.polygon(sc(poly), fill=FIN, outline=OL)
        gd.line(sc(top), fill=FIN2, width=int(1.4 * S))                                          # amber at the edges
        for j in range(2, 11, 3):                                                                 # the grill's stripes
            px, py = pts[j]
            gd.line(sc([(px - sa * 3.8 + ca * 1.4, py + ca * 3.8 + sa * 1.4), (px + sa * 3.8 - ca * 1.4, py - ca * 3.8 - sa * 1.4)]), fill=CHAR, width=int(1.1 * S))
        gd.line(sc(pts[1:6]), fill=FINHI, width=int(0.8 * S))
        im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # the little dish of sharp sauce, and the salt
    d.ellipse(sc([(88, 74), (112, 92)]), fill=DISH, outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(92, 77), (108, 89)]), fill=SAUCE)
    d.ellipse(sc([(95, 79), (100, 82)]), fill=(240, 150, 120, 255))
    for k in range(26):
        x, y = rnd.uniform(28, 92), rnd.uniform(44, 96)
        d.rectangle(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=SALT)
    save(im, 'SignatureEiHire')


usuzukuri()
eihire()
print('ok')
