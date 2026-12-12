# Art for the drowned pottery's and the drowned watermill's newer pieces (Source/PitPottery.cs, Source/PitMill.cs), in the
# style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_PotteryMill.py thumbpot     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def thumbpot():
    # round 1524: a pot of their own: a small round-bellied pot thrown by an amateur, leaning to the right, its rim not
    # quite round, brown clay at the foot and a blue-green glaze dipped over the top half that has run down in drips,
    # the throwing rings showing, and a thumbprint pressed into the clay by the foot; light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    clay, cdark = (166, 104, 62, 255), (120, 72, 40, 255)
    glaze, gdark, ghi = (70, 146, 140, 255), (44, 104, 104, 255), (176, 226, 214, 255)
    d.ellipse([26, 106, 102, 122], fill=(20, 30, 34, 60))                                               # its shadow
    # the body, a lopsided round: a polygon traced round an ellipse that leans right and bulges low on one side
    pts = []
    for k in range(48):
        a = 2 * math.pi * k / 48.0
        rx, ry = 36 + 4 * math.sin(a * 2 + 0.6), 34
        x = 62 + rx * math.cos(a)
        y = 76 + ry * math.sin(a)
        x += (76 - y) * -0.16                                                                             # the lean
        pts.append((x, y))
    d.polygon(pts, fill=clay, outline=OUTLINE)
    # the glaze over the top half, with drips running down
    mask = Image.new('L', (S, S), 0); md = ImageDraw.Draw(mask)
    md.polygon(pts, fill=255)
    g = Image.new('RGBA', (S, S), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    edge = [(x, 70 + 3 * math.sin(x / 6.0)) for x in range(0, S + 1, 2)]                                # a wavy dipped edge
    gd.polygon([(0, 0), (S, 0)] + edge[::-1], fill=glaze)
    for x0, ln, w in ((36, 14, 5), (52, 7, 4), (67, 17, 6), (86, 9, 4)):                                # the drips, teardrops
        y0 = 70 + 3 * math.sin(x0 / 6.0)
        gd.polygon([(x0 - w, y0 - 2), (x0 + w, y0 - 2), (x0 + w * 0.6, y0 + ln), (x0 - w * 0.6, y0 + ln)], fill=glaze)
        gd.ellipse([x0 - w * 0.9, y0 + ln - w * 0.8, x0 + w * 0.9, y0 + ln + w], fill=glaze)
    g.putalpha(Image.composite(g.getchannel('A'), Image.new('L', (S, S), 0), mask))
    im.alpha_composite(g); d = ImageDraw.Draw(im)
    d.polygon(pts, outline=OUTLINE)
    d.line(pts + [pts[0]], fill=OUTLINE, width=3)
    for y, c in ((60, gdark), (86, cdark), (98, cdark)):                                                 # throwing rings
        x = 62 + (76 - y) * -0.16
        d.arc([x - 30, y - 6, x + 30, y + 6], 20, 160, fill=c, width=2)
    # the neck and the uneven rim, leaning with the body
    nx = 62 + (76 - 40) * -0.16
    d.polygon([(nx - 20, 46), (nx + 20, 44), (nx + 18, 30), (nx - 17, 33)], fill=glaze, outline=OUTLINE)
    d.line([(nx - 20, 46), (nx - 17, 33)], fill=OUTLINE, width=3); d.line([(nx + 20, 44), (nx + 18, 30)], fill=OUTLINE, width=3)
    d.ellipse([nx - 23, 24, nx + 22, 38], fill=gdark, outline=OUTLINE, width=3)                          # the rim
    d.ellipse([nx - 16, 27, nx + 14, 35], fill=(30, 60, 60, 255))                                        # inside
    d.arc([nx - 23, 23, nx + 22, 37], 160, 250, fill=ghi, width=3)                                       # rim shine
    d.arc([34, 50, 70, 96], 150, 215, fill=ghi, width=5)                                                 # shine, upper left
    # the thumbprint in the clay by the foot
    tx, ty = 74, 96
    d.ellipse([tx - 8, ty - 6, tx + 8, ty + 6], fill=cdark)
    for r in (3, 5, 7):
        d.arc([tx - r, ty - r + 1, tx + r, ty + r - 1], 200, 340, fill=(196, 140, 96, 255), width=1)
    im.save(OUT + 'PitThumbPot.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['thumbpot']
    for n in names: globals()[n]()
