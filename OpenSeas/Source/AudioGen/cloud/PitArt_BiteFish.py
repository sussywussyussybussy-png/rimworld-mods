# Art for the bite-fish pieces (Source/PitLamprey.cs, Source/PitCookiecutter.cs, Source/PitStings.cs), in the style
# of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_BiteFish.py lampreypie      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def lampreypie():
    # round 1629: a lamprey pie: a tall raised pie a little from above, golden crust crimped round the rim, a pastry
    # leaf on the lid, and out of a hole in the middle the black head of the pitch lamprey, its round mouth ringed with
    # little pale teeth, looking up, its tail coiled out over the lid; a trickle of dark gravy down one side
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    crust, shade, lit = (214, 150, 66, 255), (168, 106, 42, 255), (246, 206, 130, 255)
    d.rectangle([18, 60, 110, 108], fill=shade, outline=OUTLINE, width=4)                                # the side wall
    d.ellipse([18, 92, 110, 122], fill=shade, outline=OUTLINE, width=4)                                  # the base
    d.rectangle([22, 60, 106, 106], fill=shade)
    for x in range(26, 106, 12):                                                                          # the wall's ribs
        d.line([(x, 72), (x, 108)], fill=(140, 86, 34, 255), width=2)
    d.line([(24, 64), (24, 104)], fill=(214, 160, 90, 255), width=3)                                     # light, left
    d.ellipse([14, 40, 114, 80], fill=crust, outline=OUTLINE, width=4)                                   # the lid
    for k in range(20):                                                                                   # crimped rim
        a = k / 20.0 * 2 * math.pi
        x, y = 64 + 48 * math.cos(a), 60 + 18 * math.sin(a)
        d.ellipse([x - 4, y - 3, x + 4, y + 3], fill=lit if math.sin(a) < 0 and math.cos(a) < 0.3 else crust, outline=(150, 96, 40, 255))
    d.ellipse([30, 48, 98, 74], fill=(226, 166, 80, 255))
    d.polygon([(34, 58), (48, 50), (58, 56), (46, 64)], fill=(236, 184, 100, 255), outline=(150, 96, 40, 255))  # a pastry leaf
    d.line([(36, 58), (56, 56)], fill=(150, 96, 40, 255), width=1)
    d.line([(26, 72), (26, 90), (28, 98)], fill=(70, 34, 22, 255), width=4)                              # a trickle of gravy
    d.ellipse([24, 96, 31, 103], fill=(70, 34, 22, 255))
    # the lamprey: a black neck rising from a hole in the lid, the head turned up, a round toothed mouth
    d.ellipse([60, 54, 86, 68], fill=(60, 30, 20, 255), outline=OUTLINE, width=2)                        # the hole, gravy-dark
    d.arc([54, 50, 104, 74], 300, 120, fill=OUTLINE, width=10)                                           # its tail, coiled out
    d.arc([54, 50, 104, 74], 300, 120, fill=(40, 40, 46, 255), width=6)                                  # over the lid
    d.polygon([(98, 52), (108, 46), (104, 56)], fill=(40, 40, 46, 255), outline=OUTLINE)
    d.polygon([(64, 62), (82, 62), (86, 34), (70, 26), (62, 34)], fill=(40, 40, 46, 255), outline=OUTLINE)  # the neck
    d.ellipse([60, 8, 96, 40], fill=(40, 40, 46, 255), outline=OUTLINE, width=3)                         # the head
    d.ellipse([68, 14, 90, 34], fill=(150, 60, 64, 255), outline=OUTLINE, width=2)                       # the round mouth
    for k in range(10):                                                                                   # its teeth
        a = k / 10.0 * 2 * math.pi
        x, y = 79 + 8 * math.cos(a), 24 + 7 * math.sin(a)
        d.ellipse([x - 1.6, y - 1.6, x + 1.6, y + 1.6], fill=(240, 232, 210, 255))
    d.ellipse([76, 21, 82, 27], fill=(70, 20, 26, 255))
    d.ellipse([62, 22, 67, 27], fill=(230, 226, 200, 255))                                               # a small pale eye
    d.arc([62, 10, 90, 36], 190, 250, fill=(110, 110, 122, 255), width=3)                                # light, upper left
    for k in range(3):                                                                                    # gill holes down the neck
        d.ellipse([66, 40 + k * 6, 70, 44 + k * 6], fill=(110, 110, 122, 255))
    im.save(OUT + 'PitLampreyPie.png')


def cookiescarstory():
    # round 1630: the speech symbol for showing off a cookiecutter scar: a little cigar-shaped shark in dark grey,
    # its belly glowing pale, nosing at a neat round ring (the scar), like the other speech symbols, dark on clear
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    ink, belly = (44, 46, 52, 255), (170, 210, 200, 255)
    d.ellipse([6, 8, 44, 26], fill=ink)                                                                  # the body
    d.polygon([(8, 17), (0, 8), (2, 17), (0, 26)], fill=ink)                                             # the tail
    d.polygon([(20, 10), (26, 2), (30, 10)], fill=ink)                                                   # the fin
    d.chord([10, 14, 42, 26], 0, 180, fill=belly)                                                        # the glowing belly
    d.ellipse([34, 12, 38, 16], fill=(230, 230, 220, 255))                                               # the eye
    d.ellipse([24, 30, 58, 62], outline=ink, width=6)                                                    # the scar, a ring
    d.ellipse([33, 39, 49, 53], fill=(120, 110, 110, 255))
    im.save(OUT + 'PitCookieScarStory.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['lampreypie', 'cookiescarstory']
    for n in names: globals()[n]()
