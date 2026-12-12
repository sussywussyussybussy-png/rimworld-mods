# Art for the drowned brewery, dairy and apiary's later rounds (Source/PitBrewery.cs, PitDairy.cs, PitApiary.cs), in
# the style of CesspitArt.py. Run from the mod's root:  python3 Source/AudioGen/cloud/PitArt_BreweryDairyApiary.py limehoney
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def limehoney():
    # round 1526: a jar of the apiary's lime honey: a squat glass jar full of clear gold honey, a white cloth cap with
    # blue checks tied on with string round the neck, the ends hanging, and a paper label with a little straw skep on it
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([26, 108, 102, 122], fill=(0, 0, 0, 50))                                                    # shadow
    d.rounded_rectangle([28, 40, 100, 116], radius=14, fill=(222, 156, 40, 255), outline=OUTLINE, width=4)  # honey in glass
    d.rounded_rectangle([34, 46, 94, 110], radius=10, fill=(240, 182, 56, 255))                            # lighter heart
    d.line([(38, 54), (38, 100)], fill=(255, 236, 170, 255), width=5)                                      # glint, upper left
    d.line([(46, 50), (56, 50)], fill=(255, 236, 170, 255), width=3)
    d.rectangle([48, 68, 82, 98], fill=(240, 230, 200, 255), outline=OUTLINE, width=2)                     # the label
    d.ellipse([56, 74, 74, 92], fill=(204, 160, 70, 255), outline=(120, 86, 40, 255), width=2)             # a little skep
    for y in (79, 84, 89): d.line([(57, y), (73, y)], fill=(150, 110, 50, 255), width=1)
    d.rectangle([62, 88, 67, 92], fill=(60, 40, 20, 255))                                                  # its door
    cap = [(20, 36), (30, 20), (64, 14), (98, 20), (108, 36), (96, 42), (64, 46), (32, 42)]                # the cloth cap
    d.polygon(cap, fill=(246, 244, 236, 255), outline=OUTLINE)
    for x in range(34, 98, 12):                                                                            # blue checks
        d.line([(x, 20), (x - 4, 42)], fill=(110, 140, 196, 255), width=3)
    for y in (25, 33):
        d.line([(26, y + 2), (102, y + 2)], fill=(110, 140, 196, 255), width=3)
    d.polygon(cap, outline=OUTLINE)
    d.line([(28, 22), (60, 16)], fill=(255, 255, 255, 255), width=2)                                       # light on the cloth
    d.line([(30, 42), (98, 42)], fill=(150, 112, 70, 255), width=4)                                        # the string
    d.line([(90, 42), (96, 56)], fill=(150, 112, 70, 255), width=3)                                        # its ends
    d.line([(92, 42), (102, 52)], fill=(150, 112, 70, 255), width=3)
    im.save(OUT + 'PitLimeHoney.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
