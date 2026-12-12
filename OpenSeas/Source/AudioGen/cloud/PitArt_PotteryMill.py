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


def millsweepings():
    # round 1525: a twist of mill sweepings: a little cone of brown paper with its top screwed shut in a twist, lying on
    # its side, a pencilled tick on it, and a small spill of pale meal at its mouth; light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    paper, pdark, phi = (186, 146, 98, 255), (138, 102, 62, 255), (222, 192, 148, 255)
    meal, mdark = (238, 228, 200, 255), (200, 186, 152, 255)
    d.ellipse([16, 98, 112, 118], fill=(20, 30, 34, 60))                                                 # its shadow
    d.ellipse([60, 88, 110, 112], fill=meal, outline=mdark, width=2)                                     # the spilt meal
    for (x, y) in ((70, 96), (84, 102), (96, 94), (102, 104), (78, 106)):
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=mdark)
    bag = [(34, 72), (82, 50), (92, 94), (36, 90)]                                                       # the bag, narrowing
    d.polygon(bag, fill=paper); d.line(bag + [bag[0]], fill=OUTLINE, width=3)
    d.polygon([(54, 82), (88, 76), (92, 94), (36, 90)], fill=(166, 128, 84, 255))                      # its underside
    d.line([(92, 94), (36, 90)], fill=OUTLINE, width=3)
    tuft = [(36, 72), (24, 70), (12, 60), (20, 72), (6, 76), (20, 82), (10, 94), (24, 88), (36, 90)]   # the screwed-up twist
    d.polygon(tuft, fill=pdark); d.line(tuft, fill=OUTLINE, width=3)
    d.polygon([(30, 74), (40, 70), (42, 92), (30, 90)], fill=(110, 80, 46, 255), outline=OUTLINE)     # the pinched neck
    for (a, b) in (((26, 74), (16, 64)), ((24, 80), (10, 77)), ((26, 86), (14, 92))):                  # creases in the twist
        d.line([a, b], fill=(100, 72, 40, 255), width=2)
    d.ellipse([78, 54, 100, 96], fill=meal, outline=OUTLINE, width=3)                                    # the open mouth, full of meal
    d.ellipse([83, 62, 95, 88], fill=mdark)
    d.line([(44, 70), (78, 55)], fill=phi, width=3)                                                      # light, upper left
    d.line([(50, 78), (56, 84), (68, 70)], fill=(70, 60, 54, 255), width=2)                              # a pencilled tick
    im.save(OUT + 'PitMillSweepings.png')


def millloaf():
    # round 1525: a mill loaf: a small brown cottage loaf, a round bottom with a smaller round on top, a dusting of flour,
    # slashes round the bottom, and a little wheel pressed into the top bun the way the miller marked his own
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    crust, cdark, chi = (170, 108, 54, 255), (122, 72, 34, 255), (212, 156, 92, 255)
    flour = (240, 232, 214, 255)
    d.ellipse([16, 100, 112, 120], fill=(20, 30, 34, 60))                                                # its shadow
    d.ellipse([16, 56, 112, 114], fill=crust, outline=OUTLINE, width=3)                                  # the bottom
    for x in (30, 50, 72, 92):                                                                            # slashes round it
        d.line([(x, 92), (x + 8, 104)], fill=cdark, width=3)
    d.arc([24, 62, 70, 100], 190, 250, fill=chi, width=4)                                                # light, upper left
    d.ellipse([38, 22, 92, 70], fill=crust, outline=OUTLINE, width=3)                                    # the top bun
    d.arc([44, 28, 76, 60], 190, 260, fill=chi, width=4)
    cx, cy = 65, 46                                                                                        # the wheel, pressed in
    d.ellipse([cx - 13, cy - 11, cx + 13, cy + 11], outline=cdark, width=3)
    d.ellipse([cx - 3, cy - 3, cx + 3, cy + 3], fill=cdark)
    for k in range(8):
        a = k * math.pi / 4
        d.line([(cx, cy), (cx + 12 * math.cos(a), cy + 10 * math.sin(a))], fill=cdark, width=2)
    for (x, y) in ((46, 30), (52, 26), (80, 30), (28, 70), (36, 66), (96, 70), (102, 78), (60, 64), (24, 80)):  # flour
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=flour)
    im.save(OUT + 'PitMillLoaf.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['thumbpot', 'millsweepings', 'millloaf']
    for n in names: globals()[n]()
