# Art for the fossil bed's creatures (Source/PitFossils.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Creatures2.py trilobitemoult     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def trilobitemoult():
    # round 1670: the shell a trilobite crept out of, seen from above, head up: a pale half-moon head shield with long
    # cheek spines and two crescent eyes, a body of ribbed segments in three lobes tapering to a little tail shield,
    # all the brown of the living trilobite washed out to a thin buff, so it looks empty; split across the brow along
    # the line where the animal came out, the front of the head shield lifted a little and dark underneath.
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    shell, shade, rib, hi = (214, 194, 156, 255), (176, 154, 116, 255), (138, 116, 84, 255), (240, 228, 200, 255)
    cx = 64
    body = [(cx - 30, 52), (cx - 34, 66), (cx - 32, 84), (cx - 24, 100), (cx - 12, 112), (cx, 116),
            (cx + 12, 112), (cx + 24, 100), (cx + 32, 84), (cx + 34, 66), (cx + 30, 52)]
    d.polygon([(x + 4, y + 4) for x, y in body], fill=(0, 0, 0, 60))                                   # shadow
    for s in (-1, 1):                                                                                     # the cheek spines
        d.line([(cx + s * 34, 48), (cx + s * 42, 70), (cx + s * 40, 94)], fill=OUTLINE, width=7)
        d.line([(cx + s * 34, 48), (cx + s * 42, 70), (cx + s * 40, 94)], fill=shade, width=3)
    d.polygon(body, fill=shell, outline=OUTLINE)                                                          # the body
    d.line(body, fill=OUTLINE, width=3)
    for k in range(9):                                                                                     # its segments
        y = 58 + k * 6.2
        w = 32 - k * 2.6 if k < 7 else 32 - k * 3.4
        d.line([(cx - w, y + 2), (cx - 9, y), (cx + 9, y), (cx + w, y + 2)], fill=rib, width=2)
    d.rounded_rectangle([cx - 9, 52, cx + 9, 110], 8, fill=(200, 178, 138, 255), outline=rib, width=2)  # the middle lobe
    for k in range(9):
        y = 58 + k * 6.2
        d.line([(cx - 8, y), (cx + 8, y)], fill=rib, width=2)
    d.chord([cx - 38, 24, cx + 38, 72], 180, 360, fill=shell, outline=OUTLINE, width=3)                 # the head shield
    d.line([(cx - 38, 48), (cx + 38, 48)], fill=OUTLINE, width=3)
    d.ellipse([cx - 11, 26, cx + 11, 48], fill=(200, 178, 138, 255), outline=rib, width=2)             # the glabella
    for s in (-1, 1):                                                                                     # crescent eyes, empty
        ex = cx + s * 22
        d.pieslice([ex - 8, 34, ex + 8, 50], 180, 360, fill=OUTLINE)
        d.pieslice([ex - 5, 38, ex + 5, 50], 180, 360, fill=shell)
    d.line([(cx - 36, 40), (cx - 30, 33), (cx - 18, 30), (cx - 6, 27), (cx + 6, 27), (cx + 18, 30), (cx + 30, 33), (cx + 36, 40)],
           fill=(44, 36, 28, 255), width=4)                                                               # the split it came out by
    d.line([(cx - 30, 31), (cx - 18, 28), (cx - 6, 25), (cx + 6, 25), (cx + 18, 28), (cx + 30, 31)],
           fill=hi, width=2)                                                                              # the lifted lip, catching light
    d.arc([cx - 34, 26, cx + 20, 70], 196, 250, fill=hi, width=3)                                         # light, upper left
    d.line([(cx - 28, 60), (cx - 30, 80)], fill=hi, width=2)
    im.save(OUT + 'PitTrilobiteMoult.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['trilobitemoult']
    for n in names: globals()[n]()
