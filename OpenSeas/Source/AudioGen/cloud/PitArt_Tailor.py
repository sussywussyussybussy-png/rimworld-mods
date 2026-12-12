# Art for the drowned tailor's shop's newer pieces (Source/PitTailor.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Tailor.py shopthimble     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def shopthimble():
    # round 1505: the thimble chinchilla's thimble: a silver-grey thimble standing up, a little tapered, with a domed
    # top, a plain rolled rim at the bottom, and rows of dimples all over, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    body, shade, dark, hi = (178, 186, 194, 255), (132, 140, 150, 255), (96, 104, 114, 255), (236, 240, 244, 255)
    d.ellipse([30, 104, 98, 120], fill=(20, 30, 34, 60))                                                # its shadow
    top_y, bot_y = 30, 104
    tl, tr, bl, br = 42, 86, 32, 96                                                                      # tapered sides
    d.ellipse([tl, top_y - 16, tr, top_y + 16], fill=body, outline=OUTLINE, width=3)                    # the domed top
    d.polygon([(tl, top_y), (tr, top_y), (br, bot_y), (bl, bot_y)], fill=body)                          # the sides
    d.line([(tl, top_y), (bl, bot_y)], fill=OUTLINE, width=3)
    d.line([(tr, top_y), (br, bot_y)], fill=OUTLINE, width=3)
    d.polygon([(76, top_y + 2), (tr, top_y), (br, bot_y), (84, bot_y)], fill=shade)                     # shade on the right
    d.line([(tr - 1, top_y + 1), (br - 2, bot_y - 1)], fill=OUTLINE, width=3)
    d.chord([tl + 1, top_y - 15, tr - 1, top_y + 15], 180, 360, fill=body)                               # the dome, over
    d.arc([tl, top_y - 16, tr, top_y + 16], 180, 360, fill=OUTLINE, width=3)
    d.arc([tl + 6, top_y - 12, tr - 14, top_y + 6], 190, 260, fill=hi, width=3)                          # shine on the dome
    for row in range(5):                                                                                 # the dimples
        y = top_y + 10 + row * 12
        f = (y - top_y) / float(bot_y - top_y)
        l, r = tl + (bl - tl) * f, tr + (br - tr) * f
        n = 5
        for k in range(n):
            x = l + 7 + (r - l - 14) * (k + (0.5 if row % 2 else 0)) / float(n)
            if x > r - 6: continue
            c = dark if x > (l + r) / 2 + 8 else (112, 120, 130, 255)
            d.ellipse([x - 3, y - 2, x + 3, y + 3], fill=c)
            d.arc([x - 3, y - 2, x + 3, y + 3], 200, 320, fill=hi, width=1)
    d.rounded_rectangle([bl - 4, bot_y - 10, br + 4, bot_y + 4], radius=6, fill=shade, outline=OUTLINE, width=3)  # the rim
    d.line([(bl + 2, bot_y - 6), (bl + 30, bot_y - 6)], fill=hi, width=2)
    d.line([(tl + 6, top_y + 6), (bl + 8, bot_y - 14)], fill=hi, width=3)                               # light, upper left
    im.save(OUT + 'PitShopThimble.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['shopthimble']
    for n in names: globals()[n]()
