# The Grotto Bull's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureGrottoBull.png    grotto bull tartare: a dark red mound of the meat, chopped, on a block of clear
#                                      ice, a raw yolk in a hollow on top, curls of crisp blubber round it and a
#                                      sprig of something green; frost on the ice
#   Cooking/SignatureIceHoleStew.png   ice-hole stew: a heavy iron pot, the stew red-brown and thick, chunks of the dark
#                                      meat, pale roots and a gloss of fat, steam going up off it
#   python art_grottobulldishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
MEAT, MEAT2, MEAT3 = (150, 34, 40, 255), (196, 62, 66, 255), (104, 20, 28, 255)
ICE, ICE2, ICE3 = (196, 228, 246, 255), (150, 196, 226, 255), (236, 248, 255, 255)
FAT, FAT2 = (246, 226, 178, 255), (214, 176, 110, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def tartare():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7101)
    # the block of ice: a slab seen a little from above, its front face showing
    top = [(14, 50), (98, 38), (116, 60), (30, 74)]
    front = [(30, 74), (116, 60), (116, 84), (30, 100)]
    side = [(14, 50), (30, 74), (30, 100), (14, 76)]
    for poly in (top, front, side): d.polygon(sc(poly), fill=OL)
    d.polygon(sc([(17, 51.5), (97, 40.5), (112.5, 60), (31, 71.5)]), fill=ICE)
    d.polygon(sc([(32, 76), (113.5, 62.5), (113.5, 82), (32, 97)]), fill=ICE2)
    d.polygon(sc([(16.5, 54), (28, 73), (28, 96), (16.5, 75)]), fill=(120, 170, 206, 255))
    for k in range(5):
        x = 40 + k * 15
        d.line(sc([(x, 80 - k * 2.4), (x + 6, 92 - k * 2.4)]), fill=ICE3, width=int(1.2 * S))
    d.line(sc([(20, 52), (95, 41.5)]), fill=ICE3, width=int(1.6 * S))
    # frost along the top edges
    for k in range(40):
        t = rnd.random()
        x, y = 17 + 80 * t, 51.5 - 11 * t + rnd.uniform(0, 3)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(255, 255, 255, 200))
    # curls of crisp blubber round the mound
    for (cx, cy, a) in [(38, 62, 10), (92, 52, -30), (84, 70, 40), (46, 70, -60)]:
        pts = [(cx + (4 + t * 0.6) * math.cos(math.radians(a + t * 40)), cy + (3 + t * 0.4) * math.sin(math.radians(a + t * 40))) for t in range(8)]
        d.line(sc(pts), fill=OL, width=int(4.4 * S), joint='curve')
        d.line(sc(pts), fill=FAT2, width=int(2.6 * S), joint='curve')
        d.line(sc(pts[:5]), fill=FAT, width=int(1.2 * S), joint='curve')
    # the mound of chopped dark meat
    mound = [(44, 62), (48, 46), (60, 36), (74, 36), (84, 46), (86, 60), (72, 68), (56, 68)]
    d.polygon(sc(mound), fill=OL)
    d.polygon(sc([(47, 61), (50.5, 47.5), (61, 39), (73, 39), (81.5, 47.5), (83, 59), (71, 65.5), (57, 65.5)]), fill=MEAT)
    for k in range(70):
        x, y = rnd.uniform(50, 81), rnd.uniform(41, 64)
        if (x - 65) ** 2 / 17.0 ** 2 + (y - 52) ** 2 / 13.0 ** 2 > 1: continue
        r = rnd.uniform(1.0, 2.2)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=MEAT2 if k % 3 else MEAT3)
    # flecks of white fat through it
    for k in range(16):
        x, y = rnd.uniform(52, 80), rnd.uniform(44, 63)
        if (x - 65) ** 2 / 16.0 ** 2 + (y - 52) ** 2 / 12.0 ** 2 > 1: continue
        d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=(250, 236, 226, 255))
    # a raw yolk in a hollow on top
    d.ellipse(sc([(58, 38), (74, 50)]), fill=OL)
    d.ellipse(sc([(60, 39.5), (72, 48.5)]), fill=(250, 170, 30, 255))
    d.ellipse(sc([(62, 40.5), (66, 43.5)]), fill=(255, 236, 170, 255))
    # a sprig of green
    d.line(sc([(80, 40), (90, 30)]), fill=OL, width=int(2.4 * S))
    d.line(sc([(80, 40), (90, 30)]), fill=(80, 150, 70, 255), width=int(1.2 * S))
    for (x, y) in [(84, 34), (88, 31), (86, 37)]:
        d.ellipse(sc([(x - 2.4, y - 1.6), (x + 2.4, y + 1.6)]), fill=OL)
        d.ellipse(sc([(x - 1.6, y - 1.0), (x + 1.6, y + 1.0)]), fill=(110, 186, 90, 255))
    return im


def stew():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7102)
    # the iron pot, two lug handles
    for sgn in (-1, 1):
        d.rounded_rectangle(sc([(64 + sgn * 54 - 8, 58), (64 + sgn * 54 + 8, 70)]), radius=4 * S, fill=OL)
        d.rounded_rectangle(sc([(64 + sgn * 54 - 5.5, 60.5), (64 + sgn * 54 + 5.5, 67.5)]), radius=3 * S, fill=(66, 66, 72, 255))
    d.ellipse(sc([(10, 26), (118, 116)]), fill=OL)
    d.ellipse(sc([(14, 30), (114, 112)]), fill=(70, 70, 78, 255))
    d.ellipse(sc([(18, 34), (110, 106)]), fill=(46, 46, 52, 255))
    d.arc(sc([(14, 30), (114, 112)]), 200, 280, fill=(120, 120, 132, 255), width=int(2 * S))
    # the stew, thick and red-brown
    d.ellipse(sc([(22, 38), (106, 102)]), fill=(134, 54, 34, 255))
    for k in range(40):
        x, y = rnd.uniform(26, 102), rnd.uniform(42, 98)
        if (x - 64) ** 2 / 40.0 ** 2 + (y - 70) ** 2 / 30.0 ** 2 > 1: continue
        r = rnd.uniform(2, 5)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(156, 70, 42, 255))
    # chunks of dark meat
    for (cx, cy) in [(44, 60), (70, 52), (86, 70), (56, 80), (76, 86), (40, 76)]:
        w, h = rnd.uniform(6, 8), rnd.uniform(5, 6.5)
        d.rounded_rectangle(sc([(cx - w, cy - h), (cx + w, cy + h)]), radius=int(2.4 * S), fill=OL)
        d.rounded_rectangle(sc([(cx - w + 1.6, cy - h + 1.6), (cx + w - 1.6, cy + h - 1.6)]), radius=int(1.6 * S), fill=MEAT3)
        d.line(sc([(cx - w + 3, cy - h + 2.6), (cx + w - 3, cy - h + 2.6)]), fill=MEAT2, width=int(1.1 * S))
    # pale roots
    for (cx, cy) in [(58, 64), (88, 56), (50, 92), (64, 72)]:
        d.ellipse(sc([(cx - 4.5, cy - 3.5), (cx + 4.5, cy + 3.5)]), fill=OL)
        d.ellipse(sc([(cx - 3.2, cy - 2.3), (cx + 3.2, cy + 2.3)]), fill=(236, 214, 160, 255))
    # gloss of fat
    for (cx, cy, r) in [(48, 50, 3), (80, 78, 2.4), (66, 96, 2), (92, 64, 2)]:
        d.ellipse(sc([(cx - r, cy - r * 0.6), (cx + r, cy + r * 0.6)]), fill=(255, 220, 150, 200))
    # steam going up
    st = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    for k, x0 in enumerate((44, 64, 84)):
        pts = [(x0 + 5 * math.sin(t * 0.5 + k), 40 - t * 3.2) for t in range(11)]
        sd.line(sc(pts), fill=(255, 255, 255, 150), width=int(3.6 * S), joint='curve')
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.4 * S)))
    return im


for name, fn in (('SignatureGrottoBull', tartare), ('SignatureIceHoleStew', stew)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
