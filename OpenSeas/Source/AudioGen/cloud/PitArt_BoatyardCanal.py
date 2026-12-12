# Art for the drowned boatyard's and the drowned canal lock's newer pieces (Source/PitBoatyard.cs, Source/PitCanal.cs),
# in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_BoatyardCanal.py steambox      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def _steambox(rnd):
    # round 1534: the boatyard's steam box, seen from the front and a little above: a long box of planks on two
    # trestles, bound with iron straps, a door at one end with a plank's end sticking out of it, a squat copper boiler
    # on bricks under the other end with a pipe going up into the box, and white steam curling out of the seams and
    # the door; flat colour, dark outline, light from the upper left
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    wood = rnd.choice([(150, 108, 66), (140, 100, 60), (158, 116, 72)])
    lit = tuple(min(255, v + 30) for v in wood); dark = tuple(max(0, v - 36) for v in wood)
    iron = (58, 56, 60); copper = rnd.choice([(196, 112, 62), (186, 104, 58), (204, 122, 70)])
    cl = tuple(min(255, v + 40) for v in copper); cd = tuple(max(0, v - 40) for v in copper)
    brick = (150, 70, 52)
    d.ellipse([14, 164, 186, 190], fill=(0, 0, 0, 60))                                                       # shadow
    for tx in (34, 172):                                                                                     # two trestles
        d.polygon([(tx - 10, 178), (tx - 4, 112), (tx + 4, 112), (tx + 10, 178), (tx + 4, 178), (tx, 124), (tx - 4, 178)], fill=dark + (255,), outline=OUTLINE)
    # the boiler on its bricks, under the right-hand end
    for bx in (104, 126):
        d.rectangle([bx, 166, bx + 20, 178], fill=brick + (255,), outline=OUTLINE)
    d.ellipse([102, 126, 150, 170], fill=copper + (255,), outline=OUTLINE, width=4)                          # the boiler
    d.arc([108, 132, 140, 164], 170, 260, fill=cl + (255,), width=5)                                         # light, upper left
    d.arc([110, 134, 146, 168], 350, 70, fill=cd + (255,), width=4)                                          # shade
    d.rectangle([122, 100, 130, 130], fill=copper + (255,), outline=OUTLINE, width=2)                         # the pipe up into the box
    d.ellipse([108, 156, 122, 168], fill=(40, 30, 26, 255), outline=OUTLINE)                                 # the firedoor, cold
    # the long box of planks
    d.rectangle([12, 58, 188, 112], fill=wood + (255,), outline=OUTLINE, width=4)
    d.rectangle([16, 52, 184, 60], fill=lit + (255,), outline=OUTLINE, width=2)                              # the lid's edge
    for y in (72, 86, 100):
        d.line([(16, y), (184, y)], fill=dark + (255,), width=2)                                             # the planks' seams
    for x in (52, 100, 148):
        d.rectangle([x, 54, x + 6, 112], fill=iron + (255,), outline=OUTLINE)                                 # iron straps
        d.ellipse([x + 1, 64, x + 5, 68], fill=(120, 118, 122, 255)); d.ellipse([x + 1, 98, x + 5, 102], fill=(120, 118, 122, 255))
    d.rectangle([12, 62, 26, 108], fill=dark + (255,), outline=OUTLINE, width=3)                              # the door at the end
    pl = (200, 170, 120)
    d.polygon([(2, 76), (16, 74), (16, 84), (2, 86)], fill=pl + (255,), outline=OUTLINE)                     # a plank's end, steaming
    # the steam: white wisps out of the seams, the door and the lid
    steam = Image.new('RGBA', (S, S), (0, 0, 0, 0)); sd = ImageDraw.Draw(steam)
    def wisp(x, y, s, a):
        # a curl of steam: puffs drifting up and leaning to the right, thinning as they go
        for k in range(5):
            r = s + k * 2
            px = x + int(math.sin(k * 1.3) * 5) + k * 4; py = y - k * 9
            sd.ellipse([px - r, py - r * 0.8, px + r, py + r * 0.8], fill=(238, 242, 246, max(40, a - k * 38)))
    for x, y, s in [(34, 48, 7), (82, 46, 8), (130, 48, 6), (172, 46, 7), (6, 72, 5)]:
        wisp(x + rnd.randint(-3, 3), y, s, 220)
    steam = steam.filter(ImageFilter.GaussianBlur(1.2))
    im.alpha_composite(steam)
    for k in range(rnd.randint(2, 4)):
        x = 20 + rnd.randint(0, 160); y = 150 + rnd.randint(0, 30)
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(214, 190, 140, 200))                                  # wood shavings
    return im


def steambox():
    folder = OUT + 'Features/SteamBox/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _steambox(random.Random(1534 * 7 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'SteamBox' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['steambox']
    for n in names: globals()[n]()
