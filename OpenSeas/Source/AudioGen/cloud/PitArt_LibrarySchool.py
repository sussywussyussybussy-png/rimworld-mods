# Art for the drowned library's and the drowned school's newer pieces (Source/PitLibrary.cs, Source/PitSchool.cs), in
# the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_LibrarySchool.py librarycandle      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def librarycandle():
    # round 1571: the librarian's candle: a short stub of yellow wax with drips down one side, in a dented tin
    # chamberstick (a shallow dish with a ring handle), three-quarter on, a small flame on it and a soft warm glow
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glow)
    for r in range(34, 0, -2):                                                                          # the glow round the flame
        t = r / 34.0
        g.ellipse([64 - r, 42 - r, 64 + r, 42 + r], fill=(255, 210, 120, int(70 * (1 - t) ** 1.5)))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(3)))
    d = ImageDraw.Draw(im)
    tin, tin_dark, tin_hi = (150, 150, 140, 255), (96, 98, 92, 255), (212, 212, 200, 255)
    d.arc([88, 78, 118, 104], 260, 100, fill=OUTLINE, width=8)                                          # the ring handle
    d.arc([88, 78, 118, 104], 260, 100, fill=tin, width=4)
    d.ellipse([14, 84, 114, 118], fill=tin_dark, outline=OUTLINE, width=3)                              # the dish, underside
    d.ellipse([16, 80, 112, 110], fill=tin, outline=OUTLINE, width=3)                                   # the dish, top
    d.ellipse([28, 86, 100, 106], fill=(124, 124, 116, 255))                                             # its hollow
    d.arc([22, 82, 70, 106], 160, 250, fill=tin_hi, width=3)                                            # light, upper left
    d.line([(84, 100), (90, 96)], fill=tin_dark, width=2)                                               # a dent
    d.ellipse([46, 92, 82, 104], fill=(220, 186, 90, 255), outline=OUTLINE, width=2)                    # spilt wax in the dish
    wax, wax_dark, wax_hi = (236, 206, 112, 255), (196, 160, 70, 255), (252, 236, 170, 255)
    d.rectangle([50, 58, 78, 98], fill=wax)                                                              # the stub
    d.rectangle([70, 58, 78, 98], fill=wax_dark)                                                         # its shaded side
    d.line([(50, 58), (50, 98)], fill=OUTLINE, width=3); d.line([(78, 58), (78, 98)], fill=OUTLINE, width=3)
    d.ellipse([48, 94, 80, 102], fill=wax_dark, outline=OUTLINE, width=2)                               # its foot, in the dish
    d.rectangle([51, 90, 77, 97], fill=wax_dark)
    d.ellipse([49, 52, 79, 64], fill=wax_hi, outline=OUTLINE, width=3)                                  # the melted top
    for (x, y0, y1) in ((53, 60, 76), (74, 60, 84)):                                      # drips down the side
        d.line([(x, y0), (x, y1)], fill=wax_hi if x < 70 else wax, width=4)
        d.ellipse([x - 3, y1 - 2, x + 3, y1 + 4], fill=wax_hi if x < 70 else wax)
    d.line([(56, 66), (56, 90)], fill=wax_hi, width=3)                                                   # light on the stub
    d.line([(64, 58), (64, 48)], fill=(40, 30, 24, 255), width=2)                                       # the wick
    d.polygon([(64, 22), (72, 40), (70, 50), (64, 54), (58, 50), (56, 40)], fill=(255, 170, 60, 255), outline=(150, 70, 20, 255))   # the flame
    d.polygon([(64, 32), (68, 42), (66, 50), (62, 50), (60, 42)], fill=(255, 236, 150, 255))
    d.ellipse([61, 46, 67, 52], fill=(120, 150, 220, 255))                                               # blue at its root
    im.save(OUT + 'PitLibraryCandle.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['librarycandle']
    for n in names: globals()[n]()
