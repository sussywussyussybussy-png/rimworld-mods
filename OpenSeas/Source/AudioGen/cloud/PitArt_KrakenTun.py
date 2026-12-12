# Art for the kraken's arms and the dust bear's tun (Source/PitKrakenArms.cs, Source/PitTun.cs), in the style of
# CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_KrakenTun.py suckerring      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def suckerring():
    # round 1647: a kraken's sucker ring: a thick ring of pale yellowish horn seen a little from above, its inner edge
    # set all round with small hooked teeth pointing in, a pink fleshy scrap still on one side, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    horn, shade, lit = (222, 206, 160, 255), (168, 148, 104, 255), (250, 242, 214, 255)
    cx, cy, rx, ry = 64, 68, 50, 38
    d.ellipse([cx - rx, cy - ry + 8, cx + rx, cy + ry + 8], fill=shade, outline=OUTLINE, width=4)          # the ring's depth
    d.ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=horn, outline=OUTLINE, width=4)                  # the top face
    ix, iy = 30, 21
    d.ellipse([cx - ix, cy - iy, cx + ix, cy + iy], fill=(40, 34, 40, 255), outline=OUTLINE, width=3)     # the hole
    d.ellipse([cx - ix + 4, cy - iy + 10, cx + ix - 4, cy + iy + 2], fill=(70, 60, 62, 255))              # inside wall
    for k in range(18):                                                                                    # teeth, pointing in
        a = k / 18.0 * 2 * math.pi
        ox, oy = cx + (ix + 3) * math.cos(a), cy + (iy + 3) * math.sin(a)
        tx, ty = cx + (ix - 9) * math.cos(a + 0.12), cy + (iy - 7) * math.sin(a + 0.12)
        px, py = -math.sin(a) * 4, math.cos(a) * 3
        d.polygon([(ox - px, oy - py), (ox + px, oy + py), (tx, ty)], fill=(246, 236, 200, 255), outline=OUTLINE)
    d.arc([cx - rx + 7, cy - ry + 6, cx + rx - 7, cy + ry - 6], 170, 260, fill=(255, 255, 240, 255), width=6)  # light, upper left
    d.arc([cx - rx + 7, cy - ry + 6, cx + rx - 7, cy + ry - 6], 10, 80, fill=shade, width=4)               # shade, lower right
    d.ellipse([96, 76, 120, 96], fill=(196, 112, 120, 255), outline=OUTLINE, width=3)                     # a scrap of flesh
    d.ellipse([101, 80, 109, 86], fill=(232, 160, 166, 255))
    im.save(OUT + 'PitSuckerRing.png')


def dustbearhusk():
    # round 1648: the dust bear's husk: its dried skin, a pale papery barrel lying on its side, ringed in bands like
    # hoops, the round little mouth at the left end, torn open at the right end where it climbed out, and four of its
    # eight little leg sleeves hanging empty and crumpled underneath; light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    skin, shade, lit, band = (230, 222, 196, 255), (184, 172, 140, 255), (252, 248, 232, 255), (198, 186, 152, 255)
    for x in (34, 52, 70, 88):                                                                            # leg sleeves
        d.polygon([(x - 6, 78), (x + 6, 78), (x + 8, 96), (x + 2, 100), (x - 4, 94)], fill=shade, outline=OUTLINE)
        d.line([(x - 2, 88), (x + 4, 90)], fill=(150, 138, 108, 255), width=2)
    d.rounded_rectangle([14, 34, 112, 88], 26, fill=skin, outline=OUTLINE, width=4)                       # the barrel
    for x in (34, 52, 70, 88):                                                                            # the hoops
        d.arc([x - 10, 36, x + 10, 86], 300, 60, fill=band, width=3)
    d.chord([16, 64, 110, 86], 0, 180, fill=shade)                                                        # shade below
    d.rounded_rectangle([14, 34, 112, 88], 26, outline=OUTLINE, width=4)
    d.line([(30, 42), (80, 40)], fill=lit, width=4)                                                       # light, upper left
    d.ellipse([16, 52, 28, 66], fill=(120, 106, 84, 255), outline=OUTLINE, width=2)                       # the little mouth
    d.rectangle([100, 30, 127, 92], fill=(0, 0, 0, 0))                                                    # cut the end off
    rim = []
    for k in range(13):                                                                                   # the torn rim
        a = -math.pi / 2 + k / 12.0 * math.pi
        r = 1.0 if k % 2 == 0 else 0.72
        rim.append((100 + 10 * r * math.cos(a) * 1.4, 61 + 27 * r * math.sin(a)))
    d.polygon([(100, 34)] + rim + [(100, 88)], fill=skin, outline=OUTLINE)
    d.ellipse([92, 40, 110, 82], fill=(58, 50, 44, 255), outline=OUTLINE, width=3)                         # the opening
    d.ellipse([96, 48, 106, 74], fill=(40, 34, 30, 255))
    d.line([(101, 38), (110, 42)], fill=lit, width=2)                                                     # a papery flap
    im.save(OUT + 'PitDustBearHusk.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['suckerring', 'dustbearhusk']
    for n in names: globals()[n]()
