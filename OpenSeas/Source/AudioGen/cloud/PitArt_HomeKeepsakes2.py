# Art for the home keepsakes (rounds 1641 and 1642), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_HomeKeepsakes2.py glassfishturned     (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def glassfishturned():
    # round 1642: the fish in glass once it has finished its turn: the same lump of clear pale-cyan glass, lit from the
    # upper left as before, but the little silver fish inside lies straight now and faces the other way (head to the
    # left, tail to the right), its fins folded and its mouth shut
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    lump = [(22, 58), (34, 28), (66, 16), (100, 26), (114, 58), (106, 92), (76, 112), (40, 108), (18, 86)]
    d.polygon([(x + 4, y + 6) for x, y in lump], fill=(0, 0, 0, 70))                                         # shadow
    d.polygon(lump, fill=(176, 224, 234, 235))                                                                 # the glass, seen through
    d.polygon([(30, 70), (60, 40), (100, 40), (108, 70), (80, 100), (40, 98)], fill=(196, 236, 242, 235))     # clearer in the middle
    # the fish: straight along, head to the left now
    fish = Image.new('RGBA', (S, S), (0, 0, 0, 0)); f = ImageDraw.Draw(fish)
    spine = []
    for k in range(0, 21):                                                                                     # tail end (right) to head (left), nearly level
        t = k / 20.0
        spine.append((92 - t * 54, 68 - 3 * math.sin(t * math.pi)))
    top, bot = [], []
    for k, (x, y) in enumerate(spine):
        t = k / 20.0
        w = 15 * math.sin(math.pi * (0.12 + 0.88 * t) ** 0.8) + 2                                              # deep in the body, blunt head
        top.append((x, y - w)); bot.append((x, y + w * 0.9))
    tx, ty = spine[0]
    f.polygon([(tx - 4, ty), (tx + 15, ty - 14), (tx + 10, ty), (tx + 15, ty + 13)], fill=(120, 140, 160, 255), outline=OUTLINE)  # the tail, at rest
    fx, fy = top[9]
    f.polygon([(fx + 6, fy + 3), (fx + 12, fy - 7), (fx - 6, fy + 2)], fill=(120, 140, 160, 255), outline=OUTLINE)   # the fin, folded down
    f.polygon(top + bot[::-1], fill=(206, 214, 222, 255), outline=OUTLINE, width=3)                          # silver
    f.polygon(top[1:19] + [(x, y + 7) for x, y in top[1:19]][::-1], fill=(104, 128, 152, 255))             # the dark back
    f.line(top[1:19], fill=OUTLINE, width=3)
    f.line([(x, y + 10) for x, y in top[3:17]], fill=(244, 248, 250, 255), width=2)                          # a bright line along the side
    hx, hy = spine[-1]
    f.ellipse([hx + 2, hy - 7, hx + 12, hy + 3], fill=(30, 36, 44, 255))                                    # the eye
    f.ellipse([hx + 4, hy - 6, hx + 7, hy - 3], fill=(255, 255, 255, 255))
    f.line([(hx - 1, hy + 5), (hx + 4, hy + 5)], fill=OUTLINE, width=2)                                       # the mouth, shut
    im.alpha_composite(fish)
    # the glass over it: clear, a little cyan, darker to the lower right
    glass = Image.new('RGBA', (S, S), (0, 0, 0, 0)); g = ImageDraw.Draw(glass)
    g.polygon(lump, fill=(150, 214, 228, 70))
    g.polygon([(106, 92), (76, 112), (40, 108), (60, 100), (96, 84)], fill=(80, 150, 172, 110))                # the shaded lower edge
    g.polygon([(22, 58), (34, 28), (66, 16), (58, 24), (34, 36), (27, 58)], fill=(240, 252, 255, 150))         # lit upper-left face
    im.alpha_composite(glass)
    d = ImageDraw.Draw(im)
    d.line(lump + [lump[0]], fill=OUTLINE, width=4)
    d.line([(36, 34), (60, 22)], fill=(255, 255, 255, 240), width=3)                                           # glints
    d.line([(96, 34), (104, 48)], fill=(255, 255, 255, 200), width=2)
    d.line([(70, 24), (86, 22)], fill=(255, 255, 255, 180), width=2)
    im.save(OUT + 'PitGlassFishTurned.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['glassfishturned']
    for n in names: globals()[n]()
