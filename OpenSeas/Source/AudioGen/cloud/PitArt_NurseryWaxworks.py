# Art for the drowned nursery's and the drowned waxworks' newer pieces (Source/PitNursery.cs, Source/PitWaxworks.cs),
# in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_NurseryWaxworks.py waxflower       (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

WAX = (244, 238, 222, 255)
WAX_SHADE = (214, 202, 178, 255)
WAX_LIGHT = (255, 254, 246, 255)


def waxflower():
    # round 1508: a little white flower of candle wax set where a drip mealybug's drop fell: five round petals each
    # ending in a drip, a warm yellow-cream middle, a short stalk of run wax with a single leaf, and a puddle of wax
    # at its foot where it set on the carpet; flat colour, dark outline, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([34, 104, 94, 118], fill=(0, 0, 0, 50))                                                    # shadow
    d.ellipse([40, 98, 88, 114], fill=WAX_SHADE, outline=OUTLINE, width=3)                               # the puddle it set in
    d.ellipse([46, 100, 70, 108], fill=WAX)
    d.line([(64, 104), (62, 84), (64, 66)], fill=OUTLINE, width=9)                                       # the stalk
    d.line([(64, 104), (62, 84), (64, 66)], fill=WAX_SHADE, width=4)
    d.polygon([(62, 92), (78, 76), (96, 74), (86, 90), (70, 96)], fill=WAX_SHADE, outline=OUTLINE)                # a leaf
    d.line([(66, 91), (90, 77)], fill=OUTLINE, width=2)
    cx, cy = 64, 46
    for k in range(5):                                                                                   # five petals
        a = math.radians(-90 + k * 72)
        px, py = cx + math.cos(a) * 20, cy + math.sin(a) * 20
        d.ellipse([px - 16, py - 16, px + 16, py + 16], fill=WAX, outline=OUTLINE, width=3)
    for k in range(5):                                                                                   # and their drips
        a = math.radians(-90 + k * 72)
        px, py = cx + math.cos(a) * 20, cy + math.sin(a) * 20
        if py > cy - 4:
            d.line([(px, py + 10), (px, py + 20)], fill=OUTLINE, width=7)
            d.ellipse([px - 4, py + 16, px + 4, py + 24], fill=WAX, outline=OUTLINE, width=2)
            d.line([(px, py + 8), (px, py + 19)], fill=WAX, width=3)
    for k in range(5):                                                                                   # petals redrawn over the outlines
        a = math.radians(-90 + k * 72)
        px, py = cx + math.cos(a) * 20, cy + math.sin(a) * 20
        d.ellipse([px - 13, py - 13, px + 13, py + 13], fill=WAX)
        d.arc([px - 11, py - 11, px + 9, py + 9], 190, 270, fill=WAX_LIGHT, width=3)                     # light, upper left
        d.arc([px - 11, py - 9, px + 11, py + 13], 10, 100, fill=WAX_SHADE, width=3)                     # shade, lower right
    d.ellipse([cx - 11, cy - 11, cx + 11, cy + 11], fill=(236, 206, 120, 255), outline=OUTLINE, width=3)  # the middle
    d.ellipse([cx - 6, cy - 7, cx, cy - 1], fill=(252, 236, 180, 255))
    im.save(OUT + 'PitWaxFlower.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['waxflower']
    for n in names: globals()[n]()
