# Art for the crystal shallows and the drowned garden (Source/PitPaddle.cs, Source/PitVelvetRay.cs), in the style of
# CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_ShallowsGarden.py velvetpurse     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def velvetpurse():
    # round 1552: a velvet ray's purse (a mermaid's purse), the empty egg case a velvet ray lies on in the silt: a flat
    # plum-dark leathery pouch, oblong, with a pale raised rim, faint ridges running its length, a long thin tendril
    # curling into a spiral from each corner, a split at one end where the young ray left, and silt along its bottom
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    plum, dark, rim, hi = (104, 46, 120, 255), (66, 26, 80, 255), (150, 92, 166, 255), (188, 134, 204, 255)
    d.ellipse([18, 92, 110, 108], fill=(20, 30, 34, 60))                                              # its shadow

    def tendril(x, y, sx, sy):
        # out from the corner along the diagonal, then round into a little spiral
        pts = []
        for k in range(40):
            t = k / 39.0
            if t < 0.5:
                u = t / 0.5
                pts.append((x + sx * 16 * u, y + sy * 10 * u))
            else:
                u = (t - 0.5) / 0.5
                a = u * 1.7 * math.pi
                r = 7 * (1 - 0.6 * u)
                cx, cy = x + sx * 16, y + sy * 10 + sy * 7
                pts.append((cx + sx * r * math.sin(a), cy - sy * r * math.cos(a)))
        d.line(pts, fill=OUTLINE, width=6)
        d.line(pts, fill=dark, width=2)

    tendril(30, 50, -1, -1); tendril(98, 50, 1, -1); tendril(30, 86, -1, 1); tendril(98, 86, 1, 1)
    d.rounded_rectangle([26, 46, 102, 90], 12, fill=rim, outline=OUTLINE, width=4)                     # the rim
    d.rounded_rectangle([34, 53, 94, 83], 9, fill=plum)                                                 # the pouch
    for y in (60, 68, 76):                                                                              # ridges, lengthwise
        d.line([(40, y), (88, y)], fill=dark, width=2)
    d.line([(36, 56), (60, 55)], fill=hi, width=3)                                                     # light, upper left
    d.line([(30, 52), (30, 70)], fill=hi, width=2)
    d.line([(94, 62), (99, 68), (94, 74)], fill=OUTLINE, width=3)                                      # the split at one end
    d.polygon([(30, 88), (98, 88), (106, 94), (22, 94)], fill=(214, 204, 170, 255), outline=OUTLINE)  # pale silt along the bottom
    im.save(OUT + 'PitVelvetRayPurse.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['velvetpurse']
    for n in names: globals()[n]()
