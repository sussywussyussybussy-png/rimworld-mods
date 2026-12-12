# Art for the silt clouds, the brinicles and the sting wash (Source/PitSiltCloud.cs, PitBrinicle.cs, PitStingWash.cs),
# in the style of CesspitArt.py. Run from the mod's root:  python3 Source/AudioGen/cloud/PitArt_SiltBrinicle.py siltkick
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def siltkick():
    # round 1618: the "Kick up the silt" button: a diver's yellow fin kicking down out of the top left into the floor,
    # and the silt going up round it in a billowing tan cloud, flecks of it flying
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    silt, shade, hi = (186, 172, 140, 255), (148, 134, 104, 255), (220, 210, 184, 255)
    d.rectangle([6, 104, 122, 122], fill=shade, outline=OUTLINE, width=4)                                 # the silt floor
    d.line([(14, 110), (40, 108), (70, 111), (110, 108)], fill=silt, width=3)
    puffs = [(30, 86, 20), (56, 78, 24), (86, 84, 22), (106, 92, 16), (44, 60, 18), (74, 52, 20), (98, 64, 16), (20, 100, 14), (64, 98, 18)]
    for (x, y, r) in puffs:                                                                               # the cloud: outline first
        d.ellipse([x - r - 4, y - r - 4, x + r + 4, y + r + 4], fill=OUTLINE)
    for (x, y, r) in puffs:
        d.ellipse([x - r, y - r, x + r, y + r], fill=silt)
    for (x, y, r) in puffs:                                                                               # shade low and right
        d.ellipse([x - r * 0.4, y - r * 0.2, x + r, y + r], fill=shade)
        d.ellipse([x - r * 0.9, y - r * 0.9, x + r * 0.5, y + r * 0.45], fill=silt)
    for (x, y, r) in puffs:                                                                               # light from the upper left
        d.ellipse([x - r * 0.7, y - r * 0.75, x - r * 0.05, y - r * 0.15], fill=hi)
    d.line([(-4, -4), (22, 20)], fill=OUTLINE, width=22)                                                  # the leg, in a dark suit
    d.line([(-4, -4), (22, 20)], fill=(52, 70, 92, 255), width=14)
    fin = [(14, 22), (28, 10), (74, 40), (80, 52), (50, 70), (40, 68)]                                    # the fin, broad blade kicking down
    d.polygon(fin, fill=(232, 196, 52, 255))
    d.line(fin + [fin[0]], fill=OUTLINE, width=4, joint='curve')
    d.polygon([(14, 22), (28, 10), (38, 20), (26, 34)], fill=(40, 44, 52, 255), outline=OUTLINE)          # the foot pocket
    d.line([(36, 26), (70, 46)], fill=(180, 140, 30, 255), width=3)                                       # the ribs down the blade
    d.line([(30, 36), (48, 62)], fill=(180, 140, 30, 255), width=3)
    d.line([(34, 22), (68, 40)], fill=(255, 236, 150, 255), width=2)                                      # light on its upper edge
    for (a, b) in (((4, 44), (16, 56)), ((10, 34), (24, 46)), ((60, 8), (74, 20))):                       # the kick, swept
        d.line([a, b], fill=(236, 240, 236, 255), width=3)
    for (x, y) in ((96, 30), (112, 44), (84, 22), (16, 70), (118, 70), (106, 18)):                        # flecks flying
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=shade, outline=OUTLINE)
    im.save(OUT + 'PitSiltKick.png')


if __name__ == '__main__':
    for n in sys.argv[1:] or ['siltkick']:
        globals()[n]()
