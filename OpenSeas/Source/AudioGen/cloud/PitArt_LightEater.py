# Art for the light-eater and the black maw (Source/PitLightEater.cs, Source/PitMaw.cs), in the style of
# CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_LightEater.py drunkflowers      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def _drunkflower(rnd):
    # the glass flowers of CesspitArt's _feature('GlassFlower'), drawn again with the same random numbers in the same
    # order so that each one matches its lit twin stem for stem, but drunk dark by a light-eater: the glass gone smoky,
    # the petals a dim bruise of their old colour, and the cup that held the light black, with only a glint on its rim
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for k in range(rnd.randint(3, 5)):
        x = rnd.randint(40, 160); top = rnd.randint(30, 90)
        d.line([(x, 192), (x + rnd.randint(-14, 14), top + 20)], fill=(96, 122, 124, 210), width=6)
        c = rnd.choice([(255, 170, 220), (180, 220, 255), (255, 230, 150), (200, 170, 255)])
        dim = tuple(int(v * 0.22 + 46) for v in c)
        for j in range(5):
            a = j * 1.256 + rnd.uniform(0, 0.3)
            px, py = x + math.cos(a) * 20, top + math.sin(a) * 20
            d.polygon([(x, top), (px + math.cos(a + 0.6) * 10, py + math.sin(a + 0.6) * 10), (px, py), (px + math.cos(a - 0.6) * 10, py + math.sin(a - 0.6) * 10)], fill=dim + (200,), outline=OUTLINE)
        d.ellipse([x - 7, top - 7, x + 7, top + 7], fill=(26, 22, 34, 255), outline=OUTLINE, width=2)
        d.arc([x - 6, top - 6, x + 6, top + 6], 200, 250, fill=(150, 140, 176, 255), width=2)       # a glint, upper left
    return im


def drunkflowers():
    # round 1645: the glass flowers a light-eater has drunk dark (Building_PitGlassFlower draws these until dawn).
    # Three, A to C, in the same order as Features/GlassFlower so the game picks each flower's own twin.
    folder = OUT + 'Features/GlassFlowerDark/'
    os.makedirs(folder, exist_ok=True)
    kind = 'GlassFlower'
    for v in range(3):
        _drunkflower(random.Random(sum(map(ord, kind)) * 7 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'GlassFlowerDark' + chr(ord('A') + v) + '.png')


def mawmilktooth():
    # round 1646: a milk tooth of the black maw, lying on its side from lower left to upper right: a broad curved ivory
    # crown tapering to a point, and at its foot two short blunt roots, rosy-brown where it sat in the floor (it is
    # still warm); light from the upper left along the crown's back, its belly shaded, a worn chip at the tip
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    ivory, shade, lit = (234, 222, 192, 255), (194, 176, 140, 255), (252, 247, 230, 255)
    root, rootdark = (198, 140, 118, 255), (150, 96, 80, 255)
    # the crown's centre line: a curve from the root end (lower left) to the tip (upper right), bowed up and left
    def at(t):
        x = 34 + (114 - 34) * t
        y = 92 + (12 - 92) * t - 22 * math.sin(math.pi * t)
        return x, y
    def side(t, sgn):
        x, y = at(t); x2, y2 = at(min(1.0, t + 0.01)); x1, y1 = at(max(0.0, t - 0.01))
        dx, dy = x2 - x1, y2 - y1; n = math.hypot(dx, dy) or 1
        w = 21 * (1 - t) ** 0.8 + 1
        return x - dy / n * w * sgn, y + dx / n * w * sgn
    ts = [k / 24.0 for k in range(25)]
    top = [side(t, 1) for t in ts]; bot = [side(t, -1) for t in ts]
    # the roots, two blunt lobes below the crown's foot
    bx, by = at(0)
    d.polygon([(bx - 8, by - 12), (bx - 26, by + 2), (bx - 18, by + 12), (bx + 4, by - 2)], fill=root, outline=OUTLINE, width=3)
    d.polygon([(bx + 2, by - 2), (bx - 6, by + 20), (bx + 6, by + 24), (bx + 16, by + 2)], fill=rootdark, outline=OUTLINE, width=3)
    d.line([(bx - 22, by + 2), (bx - 10, by - 8)], fill=(222, 170, 150, 255), width=2)
    d.polygon(top + bot[::-1], fill=ivory, outline=OUTLINE, width=4)
    belly = [side(t, -0.95) for t in ts] + [side(t, -0.2) for t in ts[::-1]]
    d.polygon(belly, fill=shade)                                                                         # the shaded belly
    d.line([side(t, 0.55) for t in ts[2:20]], fill=lit, width=4)                                        # light along the back
    d.line([side(0.04, 1.05), side(0.04, -1.05)], fill=(184, 128, 106, 255), width=4)                  # the gum line at the foot
    tx, ty = at(1.0)
    d.polygon([(tx, ty), (tx - 7, ty + 3), (tx - 3, ty + 7)], fill=shade, outline=OUTLINE)            # a worn chip at the tip
    d.polygon(top + bot[::-1], outline=OUTLINE)
    im.save(OUT + 'PitMawMilkTooth.png')

if __name__ == '__main__':
    names = sys.argv[1:] or ['drunkflowers', 'mawmilktooth']
    for n in names: globals()[n]()
