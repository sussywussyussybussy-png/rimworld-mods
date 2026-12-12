# Art for the drowned ballroom's later rounds (Source/PitBallroom.cs), in the style of CesspitArt.py: flat colour, a
# dark outline, light from the upper left. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Ballroom.py goldchair
import sys, os; sys.path.insert(0, os.path.dirname(__file__)); from CesspitArt import *


def _goldchair(rnd):
    # 12 Dec: a little gilt ballroom chair, three-quarter on: a red plush seat gone dark with the water, an oval back
    # with a plush pad in it, thin gilt legs, a bead of light down the left of the frame
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gilt = rnd.choice([(214, 172, 74), (200, 158, 64), (226, 186, 92)])
    shade = tuple(int(v * 0.7) for v in gilt)
    hi = (255, 236, 160, 255)
    plush = rnd.choice([(150, 36, 48), (128, 30, 58), (166, 58, 70)])
    pdark = tuple(int(v * 0.65) for v in plush)
    cx = 100 + rnd.randint(-4, 4)
    # the back legs, behind
    for x in (cx + 22, cx + 46):
        d.line([(x, 120), (x + 2, 176)], fill=OUTLINE, width=9); d.line([(x, 120), (x + 2, 174)], fill=shade + (255,), width=4)
    # the back: two uprights and an oval frame with a plush pad
    for x in (cx - 30, cx + 18):
        d.line([(x, 46), (x + 2, 124)], fill=OUTLINE, width=10); d.line([(x, 46), (x + 2, 122)], fill=gilt + (255,), width=5)
    d.ellipse([cx - 38, 18, cx + 26, 104], fill=gilt + (255,), outline=OUTLINE, width=4)
    d.ellipse([cx - 28, 28, cx + 16, 94], fill=plush + (255,), outline=OUTLINE, width=3)
    d.ellipse([cx - 14, 50, cx + 2, 72], fill=pdark + (255,))                                                  # a button
    d.ellipse([cx - 16, 10, cx + 4, 26], fill=gilt + (255,), outline=OUTLINE, width=3)                          # a crest
    # the seat, seen from a little above
    d.polygon([(cx - 40, 120), (cx + 18, 110), (cx + 56, 124), (cx - 2, 138)], fill=plush + (255,), outline=OUTLINE)
    d.polygon([(cx - 40, 120), (cx - 2, 138), (cx - 2, 148), (cx - 40, 130)], fill=gilt + (255,), outline=OUTLINE)    # the rail
    d.polygon([(cx - 2, 138), (cx + 56, 124), (cx + 56, 134), (cx - 2, 148)], fill=shade + (255,), outline=OUTLINE)
    d.line([(cx - 30, 120), (cx + 10, 114)], fill=(196, 96, 104, 255), width=3)                                 # plush sheen
    # the front legs
    for (x, c) in ((cx - 38, gilt), (cx - 2, gilt), (cx + 54, shade)):
        d.line([(x, 132), (x - 2, 190)], fill=OUTLINE, width=10); d.line([(x, 134), (x - 2, 188)], fill=c + (255,), width=5)
    d.line([(cx - 34, 30), (cx - 36, 70)], fill=hi, width=3)                                                    # the light
    d.line([(cx - 38, 136), (cx - 39, 160)], fill=hi, width=2)
    return im


def goldchair():
    folder = OUT + 'Features/GoldChair/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _goldchair(random.Random(4242 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'GoldChair' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
