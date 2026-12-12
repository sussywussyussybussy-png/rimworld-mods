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


def _sardine(d, x, y, flip, rnd):
    # a little silver sardine spotted dark like sequins, side on, nose towards +x (or -x if flip)
    sg = -1 if flip else 1
    body = [(x - sg * 18, y), (x - sg * 6, y - 8), (x + sg * 12, y - 5), (x + sg * 20, y), (x + sg * 12, y + 6), (x - sg * 6, y + 7)]
    d.polygon([(x - sg * 16, y), (x - sg * 28, y - 9), (x - sg * 26, y), (x - sg * 28, y + 9)], fill=(150, 168, 180, 255), outline=OUTLINE)
    d.polygon(body, fill=(206, 220, 228, 255), outline=OUTLINE)
    d.line([(x - sg * 10, y - 4), (x + sg * 10, y - 3)], fill=(250, 252, 255, 255), width=2)
    for k in range(3):
        sx = x - sg * 6 + sg * k * 6
        d.ellipse([sx - 1, y + 1, sx + 2, y + 4], fill=(60, 70, 84, 255))
    d.ellipse([x + sg * 13 - 2, y - 3, x + sg * 13 + 2, y + 1], fill=OUTLINE)


def _drownedband(rnd):
    # 12 Dec: the band from behind the last mirror: a low gilt-edged dais with a double bass leaning on the left, a red
    # drum with a gilt rim on the right, a music stand in the middle with soft sheet music, a cornet, and little silver
    # sardines playing them
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    gilt = rnd.choice([(214, 172, 74), (200, 158, 64), (226, 186, 92)])
    wood = rnd.choice([(150, 84, 44), (132, 72, 40), (164, 96, 52)])
    drum = rnd.choice([(170, 40, 46), (40, 70, 140), (150, 36, 70)])
    d.ellipse([14, 140, 186, 192], fill=(70, 48, 44, 255), outline=OUTLINE, width=4)                       # the dais
    d.arc([14, 140, 186, 192], 0, 180, fill=gilt + (255,), width=5)
    d.ellipse([22, 144, 178, 184], fill=(96, 64, 54, 255))
    # the double bass, leaning a little
    bx = 52
    d.line([(bx + 8, 20), (bx + 2, 96)], fill=OUTLINE, width=9); d.line([(bx + 8, 22), (bx + 2, 96)], fill=(50, 34, 24, 255), width=5)
    d.ellipse([bx + 2, 12, bx + 14, 26], fill=(50, 34, 24, 255), outline=OUTLINE, width=3)                  # the scroll
    d.ellipse([bx - 24, 80, bx + 24, 124], fill=wood + (255,), outline=OUTLINE, width=4)                     # upper bout
    d.ellipse([bx - 30, 108, bx + 30, 164], fill=wood + (255,), outline=OUTLINE, width=4)                    # lower bout
    d.rectangle([bx - 20, 104, bx + 20, 126], fill=wood + (255,))
    d.arc([bx - 24, 80, bx + 24, 124], 200, 340, fill=(200, 140, 90, 255), width=3)                         # light
    d.line([(bx - 8, 116), (bx - 10, 128)], fill=OUTLINE, width=3); d.line([(bx + 8, 116), (bx + 10, 128)], fill=OUTLINE, width=3)  # f-holes
    d.rectangle([bx - 5, 136, bx + 5, 146], fill=(40, 28, 20, 255))                                         # the bridge
    for k in (-2, 2):
        d.line([(bx + 6 + k // 2, 26), (bx + k, 140)], fill=(230, 220, 190, 255), width=1)                   # strings
    # the drum, on the right
    dx = 146
    d.rectangle([dx - 28, 112, dx + 28, 150], fill=drum + (255,), outline=OUTLINE, width=4)
    d.ellipse([dx - 28, 140, dx + 28, 158], fill=drum + (255,), outline=OUTLINE, width=4)
    d.rectangle([dx - 25, 112, dx + 25, 148], fill=drum + (255,))
    for k in range(5):                                                                                       # the cords
        x0 = dx - 24 + k * 12
        d.line([(x0, 116), (x0 + 6, 146)], fill=(240, 230, 200, 255), width=2)
    d.ellipse([dx - 28, 102, dx + 28, 122], fill=(232, 222, 196, 255), outline=OUTLINE, width=4)            # the head
    d.arc([dx - 28, 102, dx + 28, 122], 0, 180, fill=gilt + (255,), width=4)
    d.line([(dx - 30, 104), (dx - 44, 88)], fill=OUTLINE, width=4)                                           # a stick
    # the music stand, with soft sheet music
    mx = 100
    d.line([(mx, 96), (mx, 150)], fill=OUTLINE, width=5)
    d.line([(mx - 12, 150), (mx + 12, 150)], fill=OUTLINE, width=4)
    d.polygon([(mx - 22, 62), (mx + 22, 58), (mx + 24, 96), (mx - 20, 100)], fill=(226, 230, 206, 255), outline=OUTLINE)
    for k in range(4):
        yy = 68 + k * 7
        d.line([(mx - 16, yy + 1), (mx + 18, yy - 2)], fill=(90, 96, 90, 255), width=1)
        d.ellipse([mx - 10 + k * 7, yy - 3, mx - 6 + k * 7, yy + 1], fill=(40, 40, 40, 255))
    d.line([(mx - 18, 64), (mx - 16, 92)], fill=(250, 252, 240, 255), width=2)
    # the cornet, held up
    d.line([(mx + 30, 44), (mx + 54, 40)], fill=OUTLINE, width=8); d.line([(mx + 30, 44), (mx + 54, 40)], fill=gilt + (255,), width=4)
    d.polygon([(mx + 52, 32), (mx + 66, 26), (mx + 66, 54), (mx + 52, 48)], fill=gilt + (255,), outline=OUTLINE)
    # the band itself: little silver sardines
    _sardine(d, bx + 34, 74, False, rnd)                                                                     # bowing the bass
    d.line([(bx + 18, 82), (bx - 18, 122)], fill=(120, 90, 60, 255), width=3)
    _sardine(d, mx + 14, 44, False, rnd)                                                                     # on the cornet
    _sardine(d, dx + 14, 80, True, rnd)                                                                      # on the drum
    for (nx, ny) in ((mx + 76, 20), (mx + 84, 34), (26, 40)):                                                # notes
        d.ellipse([nx - 4, ny - 3, nx + 4, ny + 3], fill=(250, 240, 200, 255), outline=OUTLINE)
        d.line([(nx + 3, ny), (nx + 3, ny - 12)], fill=OUTLINE, width=2)
    return im


def drownedband():
    folder = OUT + 'Features/DrownedBand/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _drownedband(random.Random(5151 + v * 131)).resize((128, 128), Image.LANCZOS).save(folder + 'DrownedBand' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
