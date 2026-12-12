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


if __name__ == '__main__':
    names = sys.argv[1:] or ['drunkflowers']
    for n in names: globals()[n]()
