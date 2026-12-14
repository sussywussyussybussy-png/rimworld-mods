# The Other's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
#   Cooking/SignatureTheOther.png                kagami-zukuri: two fans of pale slices on a round silvered plate, the one
#                                                the mirror of the other, a line of black sesame down the middle, two cups
#   Cooking/SignatureSilverskinTempura.png       silverskin tempura: shards of silvered skin fried into bright brittle
#                                                curls, heaped on black paper on a dark plate, lemon and a cone of salt
#   python art_otherdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
FLESH, FLESHL, FLESHD = (236, 228, 226, 255), (255, 252, 250, 255), (190, 176, 178, 255)
SILV, SILVL, SILVD = (196, 200, 212, 255), (246, 248, 255, 255), (130, 134, 150, 255)
SOY = (60, 34, 22, 255)
BATTER = (236, 214, 160, 255)
LEMON, LEMONL = (246, 214, 60, 255), (255, 240, 150, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def kagami():
    im = new(); shadow(im, [(10, 96), (118, 124)])
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 14), (120, 114)]), fill=(84, 90, 108, 255), outline=OL, width=int(2 * S))         # the silvered plate
    d.ellipse(sc([(14, 19), (114, 109)]), fill=(118, 126, 148, 255))
    d.arc(sc([(16, 21), (112, 107)]), 200, 300, fill=SILVL, width=int(2.2 * S))
    # two fans, the one the mirror of the other
    for side in (-1, 1):
        for k in range(7):
            a = math.radians(-60 + k * 20)
            cx, cy = 64 + side * 8, 64
            tip = (cx + side * math.cos(a) * 38, cy + math.sin(a) * 38)
            l = (cx + side * math.cos(a - 0.17) * 34, cy + math.sin(a - 0.17) * 34)
            r = (cx + side * math.cos(a + 0.17) * 34, cy + math.sin(a + 0.17) * 34)
            sl = [(cx + side * 3, cy), l, tip, r]
            d.polygon(sc(sl), fill=FLESH, outline=OL)
            d.line(sc([(cx + side * 6, cy), tip]), fill=FLESHL, width=max(1, int(1 * S)))
    for k in range(14):                                                                    # the seam, black sesame
        y = 22 + k * 6.2
        d.ellipse(sc([(63, y - 1.4), (65, y + 1.4)]), fill=(20, 18, 20, 255))
    for x in (22, 106):                                                                     # a cup each side
        d.ellipse(sc([(x - 8, 98), (x + 8, 112)]), fill=(40, 36, 40, 255), outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - 6, 100), (x + 6, 108)]), fill=SOY)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureTheOther.png'))


def tempura():
    rnd = random.Random(6031)
    im = new(); shadow(im, [(10, 94), (118, 122)])
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 20), (120, 112)]), fill=(36, 34, 40, 255), outline=OL, width=int(2 * S))    # the dark plate
    d.polygon(sc([(26, 34), (98, 28), (104, 94), (30, 100)]), fill=(20, 20, 22, 255))               # black paper
    # the shards: bright curls of silvered skin, batter lacy at the edges
    for k in range(13):
        cx, cy = 64 + rnd.uniform(-24, 22), 62 + rnd.uniform(-20, 20)
        a = rnd.uniform(0, 6.283); L = rnd.uniform(10, 16); w = rnd.uniform(4, 7)
        pts = [(cx + math.cos(a) * L, cy + math.sin(a) * L), (cx + math.cos(a + 1.9) * w, cy + math.sin(a + 1.9) * w),
               (cx - math.cos(a) * L * 0.8, cy - math.sin(a) * L * 0.8), (cx + math.cos(a - 1.4) * w, cy + math.sin(a - 1.4) * w)]
        lace = [(x + rnd.uniform(-1.5, 1.5), y + rnd.uniform(-1.5, 1.5)) for x, y in pts]
        d.polygon(sc(lace), fill=BATTER, outline=OL)
        inner = [(cx + (x - cx) * 0.7, cy + (y - cy) * 0.7) for x, y in pts]
        d.polygon(sc(inner), fill=SILV)
        d.line(sc([inner[1], inner[0]]), fill=SILVL, width=int(1.4 * S))
        d.line(sc([inner[3], inner[2]]), fill=SILVD, width=max(1, int(0.8 * S)))
    d.pieslice(sc([(86, 70), (114, 98)]), 200, 340, fill=LEMON, outline=OL, width=int(1.2 * S))   # lemon
    d.arc(sc([(89, 73), (111, 95)]), 210, 330, fill=LEMONL, width=int(1.2 * S))
    d.polygon(sc([(22, 92), (34, 92), (28, 78)]), fill=(250, 250, 246, 255), outline=OL)          # the cone of salt
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureSilverskinTempura.png'))


kagami(); tempura()
print('ok')
