# Art for the drowned dairy's and the drowned lido's later rounds (Source/PitDairy.cs, PitLido.cs), in the style of
# CesspitArt.py. Run from the mod's root:  python3 Source/AudioGen/cloud/PitArt_DairyLido.py milkingstool
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def milkingstool():
    # round 1599: the dairymaid's three-legged milking stool: a round seat of pale scrubbed wood seen from a little
    # above, worn hollow in the middle, three splayed legs, a dark knot, and a splash of milk on the seat's edge
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood, dark, hi = (196, 158, 106, 255), (138, 102, 62, 255), (230, 206, 160, 255)
    d.ellipse([22, 104, 108, 122], fill=(0, 0, 0, 50))                                                    # shadow
    for (top, foot) in (((42, 62), (20, 116)), ((86, 62), (108, 114)), ((66, 70), (68, 122))):            # the legs
        d.line([top, foot], fill=OUTLINE, width=13)
        d.line([top, foot], fill=dark if foot[0] > 60 else wood, width=7)
    d.line([(36, 70), (28, 108)], fill=hi, width=2)                                                       # light on the left leg
    d.ellipse([16, 30, 112, 78], fill=dark, outline=OUTLINE, width=4)                                     # the seat's edge
    d.ellipse([16, 24, 112, 70], fill=wood, outline=OUTLINE, width=4)                                     # the seat
    d.ellipse([40, 36, 88, 58], fill=(180, 140, 90, 255))                                                 # worn hollow
    d.arc([40, 36, 88, 58], 200, 340, fill=dark, width=3)
    for y in (32, 44, 60):                                                                                # grain
        d.arc([26, y - 10, 102, y + 10], 200 if y < 40 else 20, 340 if y < 40 else 160, fill=(170, 130, 82, 255), width=2)
    d.ellipse([78, 34, 86, 40], fill=(110, 76, 44, 255), outline=OUTLINE, width=1)                       # a knot
    d.arc([22, 26, 70, 60], 190, 260, fill=hi, width=4)                                                   # light, upper left
    d.ellipse([90, 48, 104, 58], fill=(250, 248, 238, 255), outline=OUTLINE, width=2)                    # a splash of milk
    d.ellipse([98, 60, 104, 66], fill=(250, 248, 238, 255), outline=OUTLINE, width=1)
    d.ellipse([92, 50, 96, 53], fill=(255, 255, 255, 255))
    im.save(OUT + 'PitMilkingStool.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['milkingstool']
    for n in names: globals()[n]()
