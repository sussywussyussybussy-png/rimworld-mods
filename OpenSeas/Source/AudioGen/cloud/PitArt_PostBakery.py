# Art for the drowned post office's and the drowned bakery's newer pieces (Source/PitPost.cs, Source/PitBakery.cs), in
# the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_PostBakery.py drownedflatbread      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def drownedflatbread():
    # round 1576: a drowned loaf rolled flat by the rolling pin rhinoceros: a wide thin round of bread a little from
    # above, pale gold with darker blistered spots, the ghost of the loaf's slashed cross pressed out wide across it,
    # a thin crust edge showing at the front, a dusting of flour, and the long faint stripes of the roller across it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([8, 44, 120, 104], fill=(156, 92, 38, 255), outline=OUTLINE, width=4)                      # the crust edge
    d.ellipse([12, 40, 116, 96], fill=(214, 160, 84, 255), outline=OUTLINE, width=3)                     # the flat top
    d.ellipse([20, 44, 108, 90], fill=(226, 178, 104, 255))
    d.line([(36, 52), (92, 84)], fill=(244, 216, 168, 255), width=4); d.line([(92, 52), (36, 84)], fill=(244, 216, 168, 255), width=4)  # the cross, pressed out
    for k in range(4):                                                                                    # the roller's stripes
        y = 50 + k * 10
        d.line([(24 + k * 2, y), (104 - k * 2, y)], fill=(204, 150, 78, 255), width=2)
    rr = random.Random(1576)
    for i in range(10):                                                                                   # blistered spots
        x = rr.uniform(26, 98); y = rr.uniform(50, 84)
        d.ellipse([x, y, x + 6, y + 4], fill=(150, 88, 36, 255))
    for i in range(18):                                                                                   # flour
        x = rr.uniform(28, 96); y = rr.uniform(48, 86)
        d.ellipse([x, y, x + 3, y + 3], fill=(250, 246, 236, 255))
    d.arc([18, 42, 110, 94], 190, 260, fill=(250, 226, 170, 255), width=3)                                # light, upper left
    for k in range(2):                                                                                    # still warm
        x = 54 + k * 20
        d.line([(x, 38), (x - 3, 28), (x + 2, 20)], fill=(240, 240, 240, 150), width=3)
    im.save(OUT + 'PitDrownedFlatbread.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['drownedflatbread']
    for n in names: globals()[n]()
