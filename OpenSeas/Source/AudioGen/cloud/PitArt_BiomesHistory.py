# Art for what the cesspit remembers (Source/PitHistory.cs, round 1658): one little mosaic picture for each of the
# fourteen pieces of its history, as if from the drowned hall's floor, shown beside each piece on the pit log's
# "Remembered" page. Each scene is drawn flat, in the style of CesspitArt.py, then laid out in tesserae with grout
# between and a border of darker tiles. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_BiomesHistory.py history1 history13     (pieces by name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

HOUT = OUT + 'History/'
S = 128
TILE = 4
GROUT = (92, 84, 72, 255)
SKY, SKY2 = (120, 176, 214), (168, 206, 230)
STONE, STONE_D = (170, 160, 140), (112, 104, 92)
WATER, WATER_D, DEEP = (60, 150, 190), (34, 96, 140), (16, 34, 56)
CREAM, ROOF = (236, 222, 186), (184, 70, 52)
GOLD = (226, 182, 74)
INK = (30, 34, 40)
SKIN = (222, 176, 136)


def _new(bg):
    im = Image.new('RGBA', (S, S), bg + (255,))
    return im, ImageDraw.Draw(im)


def _mosaic(im, seed):
    # lay the picture out in tesserae: each 4px cell takes the colour at its centre, a little lighter or darker at
    # random, with a 1px grout line round it; then a border two tiles deep of terracotta and dark stone, alternating
    rnd = random.Random(seed)
    src = im.convert('RGB')
    out = Image.new('RGBA', (S, S), GROUT)
    d = ImageDraw.Draw(out)
    n = S // TILE
    for ty in range(n):
        for tx in range(n):
            x0, y0 = tx * TILE, ty * TILE
            border = tx < 2 or ty < 2 or tx >= n - 2 or ty >= n - 2
            if border:
                ring = min(tx, ty, n - 1 - tx, n - 1 - ty)
                c = (150, 74, 50) if (tx + ty) % 2 == 0 else (54, 46, 42)
                if ring == 1: c = (206, 170, 96) if (tx + ty) % 3 else (150, 74, 50)
            else:
                c = src.getpixel((x0 + TILE // 2, y0 + TILE // 2))
            j = rnd.randint(-10, 10)
            c = tuple(max(0, min(255, v + j)) for v in c)
            d.rectangle([x0, y0, x0 + TILE - 2, y0 + TILE - 2], fill=c + (255,))
    return out


def _save(im, n):
    os.makedirs(HOUT, exist_ok=True)
    _mosaic(im, n).save(HOUT + 'PitHistory%02d.png' % n)


def _sky(d, top=SKY, bottom=SKY2, h=S):
    for y in range(h):
        t = y / float(h)
        d.line([(0, y), (S, y)], fill=tuple(int(top[k] * (1 - t) + bottom[k] * t) for k in range(3)) + (255,))


def _house(d, x, y, w, h, roof=ROOF):
    d.rectangle([x, y, x + w, y + h], fill=CREAM + (255,), outline=INK + (255,))
    d.polygon([(x - 2, y), (x + w // 2, y - h * 2 // 3), (x + w + 2, y)], fill=roof + (255,), outline=INK + (255,))
    d.rectangle([x + w // 2 - 2, y + h - 6, x + w // 2 + 2, y + h], fill=INK + (255,))


def _well(d, cx, cy, r, water=WATER):
    # a round stone well seen from a little above
    d.ellipse([cx - r, cy - r // 2, cx + r, cy + r // 2], fill=STONE + (255,), outline=INK + (255,), width=2)
    d.ellipse([cx - r + 5, cy - r // 2 + 3, cx + r - 5, cy + r // 2 - 3], fill=water + (255,))
    d.rectangle([cx - r, cy, cx + r, cy + r // 2 + 6], fill=STONE + (255,))
    d.ellipse([cx - r, cy + 6 - r // 2 + r // 2, cx + r, cy + r // 2 + r // 2 + 6], fill=STONE_D + (255,))
    d.line([(cx - r, cy), (cx - r, cy + r // 2 + 6)], fill=INK + (255,), width=2)
    d.line([(cx + r, cy), (cx + r, cy + r // 2 + 6)], fill=INK + (255,), width=2)


def _person(d, x, y, body, h=20, head=SKIN):
    # a little standing figure, feet at (x, y), broad enough to read in tiles
    d.rectangle([x - 5, y - h + 6, x + 5, y], fill=body + (255,))
    d.ellipse([x - 5, y - h - 4, x + 5, y - h + 6], fill=head + (255,))


def _fish(d, cx, cy, l, col, flip=False):
    s = -1 if flip else 1
    d.ellipse([cx - l // 2, cy - l // 4, cx + l // 2, cy + l // 4], fill=col + (255,))
    d.polygon([(cx - s * l // 2, cy), (cx - s * (l // 2 + l // 3), cy - l // 4), (cx - s * (l // 2 + l // 3), cy + l // 4)], fill=col + (255,))
    d.point((cx + s * l // 4, cy - 1), fill=INK + (255,))


def history1():
    # a town on a hill, and in its square a well
    im, d = _new(SKY)
    _sky(d)
    d.ellipse([-30, 60, 158, 190], fill=(110, 160, 80, 255))
    d.ellipse([-10, 70, 138, 170], fill=(130, 180, 92, 255))
    for (x, y) in ((22, 66), (44, 58), (78, 58), (100, 66)):
        _house(d, x, y, 16, 14)
    d.rectangle([30, 84, 98, 112], fill=(206, 196, 168, 255))       # the square
    _well(d, 64, 92, 14)
    d.ellipse([92, 14, 112, 34], fill=(255, 236, 150, 255))           # the sun
    _save(im, 1)


def history2():
    # looking down into the well: clear water, and a sea down there with fish in it
    im, d = _new(STONE_D)
    d.ellipse([10, 10, 118, 118], fill=STONE + (255,))
    d.ellipse([24, 24, 104, 104], fill=WATER + (255,))
    d.ellipse([36, 36, 92, 92], fill=(84, 182, 214, 255))
    _fish(d, 52, 56, 18, (240, 200, 80))
    _fish(d, 78, 74, 14, (240, 120, 110), True)
    _fish(d, 60, 86, 10, (250, 250, 240))
    d.ellipse([28, 30, 48, 42], fill=(230, 248, 255, 255))            # the light on the water
    _save(im, 2)


def history3():
    # every rope in the town, knotted, and the bucket still nowhere near the water
    im, d = _new(DEEP)
    d.rectangle([0, 0, 22, S], fill=STONE_D + (255,))
    d.rectangle([106, 0, S, S], fill=STONE_D + (255,))
    for y in range(4, S, 12):
        d.line([(0, y), (22, y)], fill=STONE + (255,), width=2)
        d.line([(106, y + 6), (S, y + 6)], fill=STONE + (255,), width=2)
    d.line([(64, 0), (64, 84)], fill=(210, 180, 120, 255), width=4)   # the rope
    for y in (18, 40, 62):
        d.ellipse([60, y - 4, 68, y + 4], fill=(170, 136, 80, 255))   # knots
    d.polygon([(52, 84), (76, 84), (72, 104), (56, 104)], fill=(150, 104, 60, 255), outline=INK + (255,))  # the bucket
    d.rectangle([22, 118, 106, S], fill=(40, 90, 130, 255))           # the water, far below
    _save(im, 3)


def history4():
    # the town digging the well wider; the stone wetter every day
    im, d = _new(SKY)
    _sky(d, h=40)
    d.rectangle([0, 40, S, S], fill=(150, 120, 86, 255))
    d.ellipse([26, 60, 102, 110], fill=(60, 46, 36, 255))             # the hole
    d.ellipse([40, 72, 88, 100], fill=(34, 30, 28, 255))
    for (x, y) in ((50, 80), (70, 86), (60, 92)):
        d.line([(x, y), (x, y + 6)], fill=(110, 180, 220, 255), width=2)   # wet stone, drips
    for (x, col) in ((18, (180, 70, 60)), (110, (70, 90, 160))):
        _person(d, x, 76, col, 24)
        sx = x + 8 if x < 64 else x - 8
        d.line([(sx, 48), (sx, 80)], fill=(120, 90, 60, 255), width=3)                               # spades
        d.rectangle([sx - 4, 78, sx + 4, 88], fill=(170, 170, 176, 255))
    _person(d, 64, 62, (90, 140, 80), 22)
    _save(im, 4)


def history5():
    # the first diver: oiled leather, a brass helmet, a fish nobody had seen
    im, d = _new(WATER_D)
    d.rectangle([0, 104, S, S], fill=(200, 186, 140, 255))
    d.rectangle([44, 58, 84, 104], fill=(120, 80, 48, 255), outline=INK + (255,))   # the suit
    d.line([(52, 104), (52, 120)], fill=(120, 80, 48, 255), width=8)
    d.line([(76, 104), (76, 120)], fill=(120, 80, 48, 255), width=8)
    d.ellipse([40, 20, 88, 64], fill=GOLD + (255,), outline=INK + (255,), width=2)   # the helmet
    d.ellipse([56, 38, 72, 54], fill=(40, 60, 70, 255))                              # the faceplate, small
    d.ellipse([46, 24, 58, 34], fill=(255, 240, 180, 255))                            # the shine
    d.rectangle([40, 58, 88, 64], fill=(150, 110, 40, 255))                           # the collar
    d.line([(84, 70), (100, 56)], fill=(120, 80, 48, 255), width=6)                  # the arm, held up
    _fish(d, 104, 40, 26, (200, 90, 200))                                            # the fish
    d.ellipse([108, 30, 114, 36], fill=(250, 230, 110, 255))
    _save(im, 5)


def history6():
    # fish sold in the square, and the town growing rich
    im, d = _new((206, 196, 168))
    _sky(d, h=50)
    _house(d, 10, 30, 22, 20)
    _house(d, 96, 30, 22, 20)
    d.rectangle([24, 60, 104, 96], fill=(150, 104, 60, 255), outline=INK + (255,))   # the stall
    d.polygon([(18, 60), (110, 60), (100, 44), (28, 44)], fill=(200, 60, 52, 255), outline=INK + (255,))  # awning
    for x in (36, 52, 68, 84):
        d.line([(x, 44), (x + 6, 60)], fill=(236, 222, 190, 255), width=4)
    _fish(d, 44, 58, 16, (120, 200, 220))
    _fish(d, 66, 56, 18, (230, 150, 70), True)
    _fish(d, 88, 58, 14, (190, 120, 220))
    for (x, y) in ((40, 110), (52, 114), (64, 108), (78, 114), (90, 110)):
        d.ellipse([x - 5, y - 4, x + 5, y + 4], fill=(240, 210, 90, 255), outline=(150, 110, 30, 255))  # coins
    _save(im, 6)


def history7():
    # the bells let down on chains; the chains come up empty
    im, d = _new(DEEP)
    for y in range(S):
        t = y / float(S)
        d.line([(0, y), (S, y)], fill=(int(40 - 26 * t), int(90 - 60 * t), int(130 - 80 * t), 255))
    for y in range(0, 78, 6):
        d.ellipse([42, y, 50, y + 6], outline=(170, 170, 176, 255), width=2)   # a chain, with a bell
    d.polygon([(30, 78), (62, 78), (56, 104), (36, 104)], fill=GOLD + (255,), outline=INK + (255,))
    d.polygon([(30, 104), (62, 104), (66, 110), (26, 110)], fill=(190, 140, 50, 255), outline=INK + (255,))
    d.ellipse([42, 108, 50, 116], fill=(120, 90, 40, 255))
    d.line([(36, 84), (38, 100)], fill=(255, 240, 170, 255), width=3)
    for y in range(0, 60, 6):
        d.ellipse([82, y, 90, y + 6], outline=(170, 170, 176, 255), width=2)   # and an empty one
    d.line([(86, 60), (92, 66)], fill=(170, 170, 176, 255), width=2)
    _save(im, 7)


def history8():
    # a library let down in pieces; the books write themselves
    im, d = _new(DEEP)
    d.rectangle([14, 40, 62, 118], fill=(110, 74, 44, 255), outline=INK + (255,))   # a bookcase, going down
    for y in (56, 76, 96):
        d.line([(14, y), (62, y)], fill=INK + (255,), width=2)
    cols = [(180, 60, 50), (60, 100, 160), (200, 170, 80), (80, 130, 80), (150, 90, 150)]
    for row, y in enumerate((42, 58, 78, 98)):
        for k in range(6):
            d.rectangle([17 + k * 7, y + 2 + (k % 2), 22 + k * 7, y + 16], fill=cols[(k + row) % 5] + (255,))
    d.line([(38, 0), (38, 40)], fill=(170, 170, 176, 255), width=2)                    # its chain
    d.polygon([(76, 54), (98, 48), (98, 76), (76, 82)], fill=(240, 232, 210, 255), outline=INK + (255,))   # an open book
    d.polygon([(98, 48), (120, 54), (120, 82), (98, 76)], fill=(226, 218, 196, 255), outline=INK + (255,))
    for k in range(4):
        d.line([(80, 60 + k * 5), (94, 56 + k * 5)], fill=INK + (255,), width=1)
        d.line([(102, 56 + k * 5), (116, 60 + k * 5)], fill=(70, 120, 170, 255), width=1)
    d.line([(112, 40), (104, 70)], fill=(70, 120, 170, 255), width=2)                    # a pen, writing by itself
    _save(im, 8)


def history9():
    # the statues in the drowned hall, the divers who did not come up, facing down
    im, d = _new(WATER_D)
    d.rectangle([0, 100, S, S], fill=(90, 110, 120, 255))
    for x in range(0, S, 16):
        d.line([(x, 100), (x - 10, S)], fill=(70, 90, 100, 255), width=1)
    for k, x in enumerate((26, 64, 102)):
        h = 64 if k == 1 else 56
        d.rectangle([x - 9, 100 - h + 14, x + 9, 100], fill=(176, 184, 186, 255), outline=INK + (255,))   # body
        d.ellipse([x - 8, 100 - h + 2, x + 8, 100 - h + 18], fill=(196, 204, 206, 255), outline=INK + (255,))   # head, bowed
        d.line([(x - 5, 100 - h + 14), (x + 5, 100 - h + 16)], fill=(120, 128, 130, 255), width=2)
        d.rectangle([x - 12, 100, x + 12, 106], fill=(130, 136, 140, 255), outline=INK + (255,))   # plinth
    _save(im, 9)


def history10():
    # the water rose to the brim and stood there, a hand above the stone, and the town left that night
    im, d = _new((24, 30, 60))
    for y in range(S):
        t = y / float(S)
        d.line([(0, y), (S, y)], fill=(int(20 + 30 * t), int(26 + 30 * t), int(60 + 30 * t), 255))
    d.ellipse([90, 12, 110, 32], fill=(240, 240, 220, 255))      # the moon
    d.rectangle([0, 96, S, S], fill=(70, 80, 60, 255))
    d.ellipse([30, 54, 98, 80], fill=(90, 190, 220, 255), outline=(200, 240, 255, 255))   # the water standing up
    _well(d, 64, 80, 34, (90, 190, 220))
    for x in (8, 18, 116):
        _person(d, x, 112, (60, 60, 80), 14)
    _save(im, 10)


def history11():
    # what was left of the town fell in, a stone at a time
    im, d = _new(DEEP)
    d.rectangle([0, 0, S, 30], fill=(150, 140, 120, 255))
    d.polygon([(0, 30), (40, 30), (24, S), (0, S)], fill=STONE_D + (255,))
    d.polygon([(S, 30), (88, 30), (104, S), (S, S)], fill=STONE_D + (255,))
    for k, (x, y) in enumerate(((50, 40), (72, 54), (46, 72), (68, 88), (54, 106))):
        c = (220, 204, 170) if k % 2 == 0 else (200, 150, 110)
        d.rectangle([x, y, x + 14, y + 9], fill=c + (255,))                                      # paving stones, falling
    _house(d, 54, 14, 20, 14, (140, 60, 50))
    _save(im, 11)


def history12():
    # the egg orchard, in rows, tended by hands that are not hands
    im, d = _new((40, 80, 70))
    d.rectangle([0, 92, S, S], fill=(70, 100, 70, 255))
    for row, y in enumerate((50, 86)):
        for k in range(4):
            x = 18 + k * 30 + row * 12
            d.line([(x, y), (x, y + 18)], fill=(90, 60, 40, 255), width=3)
            d.ellipse([x - 10, y - 18, x + 10, y + 4], fill=(110, 170, 90, 255))
            d.ellipse([x - 4, y - 10, x + 4, y + 0], fill=(250, 244, 220, 255), outline=INK + (255,))   # the egg
    # a hand that is not a hand: lilac, too many long fingers, reaching down from the top over the trees
    d.ellipse([70, -10, 122, 18], fill=(196, 160, 220, 255))
    for k in range(7):
        x0 = 74 + k * 7
        d.line([(x0, 10), (x0 - 10 + k, 30 + (k % 3) * 4)], fill=(196, 160, 220, 255), width=5)
    _save(im, 12)


def history13():
    # something below the strata the mosaic quail have not finished cleaning: very large, and its eye is open
    im, d = _new((26, 20, 18))
    d.ellipse([10, 30, 118, 98], fill=(236, 220, 196, 255))      # the white of it
    d.ellipse([36, 34, 92, 94], fill=(150, 100, 40, 255))        # brown and gold
    d.ellipse([44, 42, 84, 86], fill=(206, 160, 60, 255))
    d.ellipse([52, 50, 76, 78], fill=(10, 8, 8, 255))            # the dark
    d.ellipse([56, 52, 62, 58], fill=(255, 250, 230, 255))
    for k in range(9):
        x = 16 + k * 12
        d.line([(x, 34 + abs(k - 4) * 2), (x - 4 + k, 14 + abs(k - 4) * 2)], fill=(10, 8, 8, 255), width=3)   # lashes
    # the part still to clean: grey grime over the lower right
    d.polygon([(70, 128), (128, 70), (128, 128)], fill=(80, 76, 70, 255))
    _save(im, 13)


def history14():
    # the last picture: a diver going down into the cesspit, alone, from a beach of white sand
    im, d = _new(SKY)
    _sky(d, h=30)
    d.rectangle([0, 30, S, S], fill=(60, 170, 170, 255))
    d.polygon([(0, 30), (44, 30), (26, 62), (0, 74)], fill=(246, 240, 224, 255))      # the white beach
    for r in range(44, 0, -4):                                                          # the whirlpool, darker inward
        t = r / 44.0
        d.ellipse([82 - r, 82 - r, 82 + r, 82 + r], fill=(int(14 + 60 * t), int(40 + 140 * t), int(50 + 130 * t), 255))
    sp = spiral(92, 3, 1.1, [(200, 255, 245), (255, 255, 255)], 5, fade=False)
    im.alpha_composite(sp, (36, 36))
    d = ImageDraw.Draw(im)
    d.ellipse([74, 74, 90, 90], fill=(8, 20, 28, 255))                                 # the eye of it
    d.line([(52, 46), (72, 70)], fill=(200, 70, 60, 255), width=9)                     # the diver, head first, going down
    d.ellipse([64, 62, 80, 78], fill=GOLD + (255,))
    d.line([(46, 40), (52, 46)], fill=(200, 70, 60, 255), width=5)
    _save(im, 14)


ALL = ['history%d' % k for k in range(1, 15)]

if __name__ == '__main__':
    for n in (sys.argv[1:] or ALL): globals()[n]()
