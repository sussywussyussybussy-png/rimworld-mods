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


if __name__ == '__main__':
    names = sys.argv[1:] or ['suckerring']
    for n in names: globals()[n]()
