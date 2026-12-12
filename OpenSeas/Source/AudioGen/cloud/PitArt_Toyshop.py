# Art for the drowned toyshop's newer pieces (Source/PitToyshop.cs), in the style of CesspitArt.py. Run from the
# mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Toyshop.py clawmachine       (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

GILT = (226, 186, 90, 255)
BRASS = (200, 160, 70, 255)


def _claw(rnd, body):
    # round 1491: a penny-arcade claw machine front-on: a tall narrow cabinet in seaside paint, a big glass case on top
    # heaped with toys (a teddy, a red bus, a tin robot, a green frog, a blue ball), a brass claw on a chain from a
    # gantry over them, a lit sign along the top, a control shelf with a ball-topped lever and a coin slot, and a
    # prize chute with a flap at the bottom; light from the upper left
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx = 100 + rnd.randint(-3, 3)
    dark = tuple(int(v * 0.72) for v in body)
    d.ellipse([cx - 58, 184, cx + 58, 196], fill=(20, 30, 34, 60))                                         # shadow
    d.rectangle([cx - 52, 128, cx + 52, 190], fill=body + (255,), outline=OUTLINE, width=4)                # the cabinet
    d.rectangle([cx + 30, 132, cx + 48, 186], fill=dark + (255,))                                          # its shaded side
    d.line([(cx - 48, 134), (cx - 48, 184)], fill=tuple(min(255, int(v * 1.25)) for v in body) + (255,), width=3)
    d.rectangle([cx - 30, 160, cx + 6, 184], fill=(34, 28, 30, 255), outline=GILT, width=3)                # prize chute
    d.line([(cx - 26, 166), (cx + 2, 166)], fill=(80, 70, 70, 255), width=2)                               # its flap
    d.rectangle([cx + 14, 162, cx + 24, 176], fill=GILT, outline=OUTLINE, width=2)                         # coin slot plate
    d.line([(cx + 19, 165), (cx + 19, 173)], fill=OUTLINE, width=2)
    d.rectangle([cx - 58, 118, cx + 58, 132], fill=dark + (255,), outline=OUTLINE, width=4)                # control shelf
    d.ellipse([cx - 40, 121, cx - 30, 129], fill=(250, 220, 90, 255), outline=OUTLINE, width=2)            # a button
    # the glass case and what is in it
    d.rectangle([cx - 54, 34, cx + 54, 118], fill=(150, 196, 206, 70), outline=OUTLINE, width=4)
    # the heap of toys at the bottom of the case
    d.ellipse([cx - 46, 92, cx - 14, 118], fill=(150, 100, 60, 255), outline=OUTLINE, width=3)            # a teddy's tummy
    d.ellipse([cx - 40, 78, cx - 20, 98], fill=(150, 100, 60, 255), outline=OUTLINE, width=3)             # its head
    d.ellipse([cx - 44, 74, cx - 36, 82], fill=(150, 100, 60, 255), outline=OUTLINE, width=2)             # its ears
    d.ellipse([cx - 24, 74, cx - 16, 82], fill=(150, 100, 60, 255), outline=OUTLINE, width=2)
    d.ellipse([cx - 35, 85, cx - 32, 88], fill=OUTLINE); d.ellipse([cx - 28, 85, cx - 25, 88], fill=OUTLINE)
    d.rectangle([cx - 12, 92, cx + 20, 112], fill=(200, 50, 44, 255), outline=OUTLINE, width=3)            # a red bus
    for k in range(3): d.rectangle([cx - 8 + k * 9, 96, cx - 2 + k * 9, 102], fill=(220, 236, 240, 255))
    d.ellipse([cx - 8, 108, cx, 116], fill=OUTLINE); d.ellipse([cx + 10, 108, cx + 18, 116], fill=OUTLINE)
    d.rectangle([cx + 22, 82, cx + 40, 112], fill=(150, 160, 176, 255), outline=OUTLINE, width=3)          # a tin robot
    d.rectangle([cx + 25, 72, cx + 37, 84], fill=(150, 160, 176, 255), outline=OUTLINE, width=2)
    d.ellipse([cx + 27, 76, cx + 30, 79], fill=(250, 210, 90, 255)); d.ellipse([cx + 32, 76, cx + 35, 79], fill=(250, 210, 90, 255))
    d.line([(cx + 31, 72), (cx + 31, 66)], fill=OUTLINE, width=2)
    d.ellipse([cx + 40, 100, cx + 52, 116], fill=(70, 150, 80, 255), outline=OUTLINE, width=2)            # a green frog
    d.ellipse([cx - 52, 106, cx - 42, 116], fill=(70, 110, 200, 255), outline=OUTLINE, width=2)           # a blue ball
    # the gantry, chain and claw (holding nothing)
    d.line([(cx - 50, 42), (cx + 50, 42)], fill=(90, 90, 96, 255), width=4)
    gx = cx + rnd.randint(-14, 8)
    d.rectangle([gx - 8, 38, gx + 8, 48], fill=BRASS, outline=OUTLINE, width=2)                            # the carriage
    d.line([(gx, 48), (gx, 58)], fill=(110, 110, 116, 255), width=3)                                       # the chain
    for y in range(48, 58, 4): d.ellipse([gx - 2, y, gx + 2, y + 4], outline=OUTLINE, width=1)
    d.ellipse([gx - 8, 56, gx + 8, 66], fill=BRASS, outline=OUTLINE, width=2)                              # the claw's hub
    for side in (-1, 1):                                                                                   # its fingers, open
        d.line([(gx + side * 4, 64), (gx + side * 14, 74), (gx + side * 10, 82)], fill=OUTLINE, width=6)
        d.line([(gx + side * 4, 64), (gx + side * 14, 74), (gx + side * 10, 82)], fill=BRASS, width=3)
    d.line([(gx, 66), (gx, 80)], fill=OUTLINE, width=6); d.line([(gx, 66), (gx, 80)], fill=BRASS, width=3)
    d.line([(cx - 44, 50), (cx - 30, 76)], fill=(255, 255, 255, 150), width=4)                             # glint, upper left
    d.line([(cx - 36, 50), (cx - 28, 64)], fill=(255, 255, 255, 110), width=2)
    d.line([(cx + 36, 124), (cx + 40, 108)], fill=OUTLINE, width=6)                                       # the lever, in front
    d.line([(cx + 36, 124), (cx + 40, 108)], fill=(90, 90, 96, 255), width=3)
    d.ellipse([cx + 32, 98, cx + 48, 114], fill=(214, 50, 50, 255), outline=OUTLINE, width=2)
    d.ellipse([cx + 35, 101, cx + 40, 106], fill=(255, 190, 180, 255))
    # the sign
    d.rectangle([cx - 58, 12, cx + 58, 36], fill=dark + (255,), outline=OUTLINE, width=4)
    d.rectangle([cx - 50, 18, cx + 50, 30], fill=(250, 236, 200, 255), outline=OUTLINE, width=2)
    for k in range(7):                                                                                     # a little claw on the sign
        x = cx - 36 + k * 12
        d.ellipse([x - 3, 21, x + 3, 27], fill=(214, 50, 50, 255) if k % 2 else (70, 110, 200, 255))
    for k in range(10): d.ellipse([cx - 54 + k * 12, 7, cx - 48 + k * 12, 13], fill=(252, 226, 120, 255), outline=OUTLINE, width=1)
    return im


def clawmachine():
    # round 1491: the toyshop's claw machine, a feature (Graphic_Random, three cabinet colours)
    folder = OUT + 'Features/ClawMachine/'
    os.makedirs(folder, exist_ok=True)
    bodies = [(90, 170, 180), (220, 120, 150), (120, 180, 120)]
    for v in range(3):
        _claw(random.Random(1491 + v * 131), bodies[v]).resize((128, 128), Image.LANCZOS).save(folder + 'ClawMachine' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['clawmachine']
    for n in names: globals()[n]()
