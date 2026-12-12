# Art for the drowned toyshop's and the drowned waxworks' newer pieces (Source/PitToyshop.cs, Source/PitWaxworks.cs),
# in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_WaxworksToyshop2.py windingkey      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

BRASS = (222, 178, 74, 255)
BRASS_SHADE = (164, 118, 40, 255)
BRASS_LIGHT = (255, 236, 160, 255)


def windingkey():
    # round 1561: a tin toy's winding key, lying on the diagonal: a wing-shaped bow (two rounded lobes like a
    # butterfly's, each with a hole), a short collar, and a square-ended shank with a slot; old brass, a little green
    # verdigris in the crevices from the water; flat colour, dark outline, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([26, 96, 110, 116], fill=(0, 0, 0, 50))                                                    # shadow
    # the shank, running down to the lower right
    d.line([(60, 62), (100, 98)], fill=OUTLINE, width=18)
    d.line([(60, 62), (100, 98)], fill=BRASS_SHADE, width=11)
    d.line([(58, 58), (96, 92)], fill=BRASS, width=5)
    d.polygon([(92, 100), (102, 90), (110, 98), (100, 108)], fill=BRASS_SHADE, outline=OUTLINE)           # the square end
    d.line([(97, 99), (104, 97)], fill=OUTLINE, width=3)                                                  # its slot
    # the collar
    d.polygon([(48, 62), (62, 48), (72, 58), (58, 72)], fill=BRASS, outline=OUTLINE)
    d.line([(52, 62), (62, 52)], fill=BRASS_LIGHT, width=3)
    # the bow: two lobes, upper left
    for (cx, cy) in ((24, 44), (44, 22)):
        d.ellipse([cx - 20, cy - 20, cx + 20, cy + 20], fill=BRASS, outline=OUTLINE, width=4)
    d.polygon([(30, 52), (52, 30), (58, 50), (50, 58)], fill=BRASS, outline=OUTLINE)                       # the waist between them
    for (cx, cy) in ((24, 44), (44, 22)):
        d.ellipse([cx - 17, cy - 17, cx + 17, cy + 17], fill=BRASS)                                      # lobes over the waist's outline
        d.arc([cx - 15, cy - 15, cx + 13, cy + 13], 190, 280, fill=BRASS_LIGHT, width=4)                 # light, upper left
        d.arc([cx - 15, cy - 13, cx + 15, cy + 15], 10, 100, fill=BRASS_SHADE, width=4)                  # shade, lower right
        d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(0, 0, 0, 0), outline=OUTLINE, width=3)         # the hole
    d.polygon([(36, 48), (48, 36), (54, 48), (48, 54)], fill=BRASS)
    for (x, y) in ((40, 50), (52, 40), (88, 92), (66, 68)):                                              # verdigris
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(110, 168, 140, 255))
    im.save(OUT + 'PitWindingKey.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['windingkey']
    for n in names: globals()[n]()
