# Art for the fossil bed and the drowned hall's stone pieces (Source/PitFossils.cs, PitStoneCarp.cs, PitLostStatue.cs),
# in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_FossilsStone.py loststatuehome     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def loststatuehome():
    # round 1622: one of the drowned hall's stone divers, brought home: the round helmet with its porthole, the old
    # suit, standing on a plinth of darker stone with a small brass plate for the name, a few strands of dried weed
    # still on the legs, and a little posy of flowers left at its feet. Light from the upper left.
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    stone, shade, hi = (200, 196, 186, 255), (160, 156, 148, 255), (230, 228, 220, 255)
    d.ellipse([16, 108, 112, 124], fill=(0, 0, 0, 60))                                                   # its shadow
    d.rectangle([28, 100, 100, 118], fill=(120, 116, 112, 255), outline=OUTLINE, width=3)                # the plinth
    d.rectangle([24, 94, 104, 102], fill=(146, 142, 136, 255), outline=OUTLINE, width=3)                 # its top
    d.rectangle([48, 104, 80, 114], fill=(214, 174, 84, 255), outline=OUTLINE, width=2)                  # the brass plate
    for y in (107, 111): d.line([(53, y), (75, y)], fill=(150, 110, 40, 255), width=1)                  # the name on it
    d.rounded_rectangle([42, 58, 86, 96], radius=6, fill=stone, outline=OUTLINE, width=3)                # the suit
    d.line([(44, 76), (84, 76)], fill=shade, width=2)                                                    # the belt
    d.line([(64, 78), (64, 95)], fill=shade, width=2)                                                    # the legs
    for side in (-1, 1):                                                                                 # the arms
        x0 = 30 if side < 0 else 86
        d.rounded_rectangle([x0, 62, x0 + 12, 90], radius=5, fill=stone, outline=OUTLINE, width=3)
    d.ellipse([40, 18, 88, 64], fill=stone, outline=OUTLINE, width=3)                                    # the helmet
    d.ellipse([52, 28, 76, 52], fill=(110, 108, 104, 255), outline=OUTLINE, width=3)                     # the porthole
    d.arc([46, 22, 82, 58], 150, 250, fill=hi, width=3)                                                  # light, upper left
    d.line([(33, 66), (33, 84)], fill=hi, width=2)
    d.line([(46, 62), (46, 90)], fill=hi, width=2)
    d.line([(55, 33), (60, 30)], fill=(170, 168, 162, 255), width=2)                                     # glint on the glass
    for (x, y) in ((54, 94), (73, 92)):                                                                  # dried weed
        d.line([(x, y), (x - 2, y - 10), (x + 1, y - 18)], fill=(150, 120, 60, 255), width=2)
    for (x, y, c) in ((86, 98, (226, 80, 80)), (92, 96, (240, 220, 110)), (90, 100, (200, 120, 200))):    # the posy
        d.line([(x, y + 2), (84, 102)], fill=(60, 120, 50, 255), width=2)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=c + (255,), outline=OUTLINE)
    im.save(OUT + 'PitLostStatueHome.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['loststatuehome']
    for n in names: globals()[n]()
