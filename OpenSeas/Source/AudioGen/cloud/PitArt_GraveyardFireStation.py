# Art for the drowned fire station's and the ship graveyard's newer pieces (Source/PitFireStation.cs,
# Source/PitGraveyard.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_GraveyardFireStation.py stationstove      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def _stationstove(rnd):
    # round 1523: the station stove in the watch room: a squat black pot-bellied iron stove on four bowed legs, a
    # round belly with a little door and a grille in it (cold, dark inside), a flue pipe going up out of the top and
    # bending off to the wall, and on its flat top a big dented copper kettle with a curled spout and a wire handle;
    # the brass trim on the rim gone green; flat colour, dark outline, light from the upper left
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    iron = rnd.choice([(52, 50, 54), (60, 54, 52), (46, 50, 58)])
    lit = tuple(min(255, v + 34) for v in iron); dark = tuple(max(0, v - 22) for v in iron)
    brass = (186, 156, 78); green = (96, 150, 122)
    copper = rnd.choice([(196, 112, 62), (186, 102, 58), (204, 124, 70)])
    cx = 100 + rnd.randint(-3, 3)
    d.ellipse([cx - 60, 170, cx + 60, 190], fill=(0, 0, 0, 60))                                              # shadow
    for lx in (cx - 40, cx + 40):                                                                            # four bowed legs (two seen)
        d.polygon([(lx - 6, 150), (lx + 6, 150), (lx + 10 * (1 if lx > cx else -1), 180), (lx + 2 * (1 if lx > cx else -1), 182)], fill=dark + (255,), outline=OUTLINE)
    d.rectangle([cx - 48, 140, cx + 48, 156], fill=iron + (255,), outline=OUTLINE, width=4)                  # the base
    d.ellipse([cx - 56, 78, cx + 56, 160], fill=iron + (255,), outline=OUTLINE, width=4)                     # the pot belly
    d.arc([cx - 46, 86, cx + 40, 150], 160, 250, fill=lit + (255,), width=6)                                 # light, upper left
    d.arc([cx - 44, 88, cx + 48, 154], 340, 60, fill=dark + (255,), width=6)                                 # shade, lower right
    d.rounded_rectangle([cx - 22, 104, cx + 22, 138], 6, fill=(24, 22, 24, 255), outline=OUTLINE, width=3)   # the door, cold
    for k in range(4):
        x = cx - 14 + k * 9
        d.line([(x, 110), (x, 132)], fill=dark + (255,), width=3)                                            # its grille
    d.ellipse([cx + 14, 118, cx + 20, 124], fill=brass + (255,), outline=OUTLINE)                            # the latch
    d.rectangle([cx - 52, 70, cx + 52, 82], fill=iron + (255,), outline=OUTLINE, width=4)                    # the flat top
    d.rectangle([cx - 50, 80, cx + 50, 84], fill=green + (255,))                                             # brass trim, gone green
    for k in range(rnd.randint(3, 5)):
        x = cx - 46 + rnd.randint(0, 92)
        d.ellipse([x - 3, 79, x + 3, 85], fill=(150, 200, 170, 230))                                         # verdigris
    fx = cx + 30
    d.rectangle([fx - 8, 18, fx + 8, 72], fill=iron + (255,), outline=OUTLINE, width=3)                      # the flue pipe
    d.rectangle([fx - 8, 14, fx + 40, 28], fill=iron + (255,), outline=OUTLINE, width=3)                     # bending off to the wall
    d.rectangle([fx - 10, 44, fx + 10, 50], fill=dark + (255,), outline=OUTLINE, width=2)                    # a collar
    d.line([(fx - 4, 30), (fx - 4, 68)], fill=lit + (255,), width=2)
    kx = cx - 20
    d.arc([kx - 24, 18, kx + 24, 82], 180, 360, fill=OUTLINE, width=5)                                       # wire handle, its ends behind
    d.ellipse([kx - 30, 36, kx + 30, 74], fill=copper + (255,), outline=OUTLINE, width=4)                    # the kettle
    d.rectangle([kx - 30, 58, kx + 30, 72], fill=copper + (255,))
    d.line([(kx - 30, 58), (kx - 30, 72)], fill=OUTLINE, width=4); d.line([(kx + 30, 58), (kx + 30, 72)], fill=OUTLINE, width=4)
    d.line([(kx - 31, 72), (kx + 31, 72)], fill=OUTLINE, width=4)
    d.arc([kx - 24, 40, kx + 10, 66], 190, 260, fill=(240, 176, 120, 255), width=4)                          # its shine
    d.ellipse([kx + 4, 48, kx + 14, 56], fill=tuple(max(0, v - 50) for v in copper) + (255,))                # a dent
    d.line([(kx - 28, 60), (kx - 44, 48), (kx - 50, 38)], fill=OUTLINE, width=9)                             # the spout
    d.line([(kx - 28, 60), (kx - 44, 48), (kx - 50, 38)], fill=copper + (255,), width=4)
    d.ellipse([kx - 6, 32, kx + 6, 40], fill=brass + (255,), outline=OUTLINE, width=2)                       # the knob on the lid
    return im


def stationstove():
    folder = OUT + 'Features/StationStove/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _stationstove(random.Random(1523 * 7 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'StationStove' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['stationstove']
    for n in names: globals()[n]()
