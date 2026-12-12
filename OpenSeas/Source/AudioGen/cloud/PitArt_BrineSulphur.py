# Art for the brine pools, the brinicles and the sulphur springs (Source/PitBrine.cs, PitBrinicle.cs, PitSulphur.cs),
# in the style of CesspitArt.py. Run from the mod's root:  python3 Source/AudioGen/cloud/PitArt_BrineSulphur.py sulphurcrystals
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def sulphurcrystals():
    # round 1649: a fist of sulphur crystals broken off a chimney: a lump of dull ochre crust underneath, and growing up
    # out of it a bristle of pale yellow needle crystals and a few stubbier prisms, lit from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    crust, crustd, crusth = (176, 142, 52, 255), (128, 98, 34, 255), (206, 176, 84, 255)
    yel, yeld, yelh = (252, 236, 84, 255), (218, 192, 40, 255), (255, 252, 190, 255)
    d.ellipse([18, 108, 112, 124], fill=(0, 0, 0, 60))                                                   # shadow
    base = [(16, 100), (26, 80), (48, 72), (78, 74), (104, 82), (114, 100), (96, 116), (54, 120), (26, 114)]
    d.polygon(base, fill=crust, outline=OUTLINE)                                                        # the crust lump
    d.line(base + [base[0]], fill=OUTLINE, width=4, joint='curve')
    d.polygon([(60, 118), (96, 114), (110, 100), (100, 92), (70, 104)], fill=crustd)                    # shade low right
    for (x, y) in ((34, 98), (50, 108), (84, 106), (40, 86), (96, 98)):                                 # pitted crust
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=crustd)
    d.line([(26, 86), (46, 78)], fill=crusth, width=3)                                                  # light on the lump
    # the crystals: (foot x, foot y, tip x, tip y, half width), drawn back to front
    needles = [(70, 84, 82, 14, 5), (52, 82, 40, 20, 5), (86, 86, 104, 32, 5), (60, 84, 62, 8, 6), (40, 88, 22, 44, 5),
               (96, 90, 116, 58, 4), (78, 88, 92, 40, 6), (48, 90, 50, 46, 7), (66, 92, 72, 54, 8), (30, 94, 20, 70, 4)]
    for (fx, fy, tx, ty, w) in needles:
        dx, dy = tx - fx, ty - fy
        L = (dx * dx + dy * dy) ** 0.5
        nx, ny = -dy / L * w, dx / L * w
        bx, by = tx - dx / L * w * 2.2, ty - dy / L * w * 2.2                                          # where the point starts
        poly = [(fx + nx, fy + ny), (bx + nx, by + ny), (tx, ty), (bx - nx, by - ny), (fx - nx, fy - ny)]
        d.polygon(poly, fill=yel, outline=OUTLINE)
        d.line(poly + [poly[0]], fill=OUTLINE, width=3)
        d.polygon([(fx, fy), (bx, by), (tx, ty), (bx - nx, by - ny), (fx - nx, fy - ny)], fill=yeld)   # the shaded face
        d.line([(fx + nx * 0.4, fy + ny * 0.4), (bx + nx * 0.4, by + ny * 0.4)], fill=yelh, width=2)   # glint, upper left
    for (x, y) in ((24, 30), (110, 20), (14, 56)):                                                      # a sparkle or two
        d.line([(x - 5, y), (x + 5, y)], fill=yelh, width=2)
        d.line([(x, y - 5), (x, y + 5)], fill=yelh, width=2)
    im.save(OUT + 'PitSulphurCrystals.png')


def preview(name, out):
    # composite a texture onto (90,110,90) at 2x, for looking at
    im = Image.open(OUT + name + '.png').convert('RGBA')
    bg = Image.new('RGBA', im.size, (90, 110, 90, 255))
    bg.alpha_composite(im)
    bg.resize((im.size[0] * 2, im.size[1] * 2), Image.NEAREST).save(out)


if __name__ == '__main__':
    for n in sys.argv[1:] or ['sulphurcrystals']:
        globals()[n]()
