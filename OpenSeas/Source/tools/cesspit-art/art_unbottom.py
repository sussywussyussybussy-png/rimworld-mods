# Round 192 of the perfect cesspit: the unbottom gets the people who tried to sound it. 128x128.
#   SoundingReel.png (1x1, drawn at 1.4) a wooden reel on an A-frame with a crank, its drum bare to the wood, the end of
#                    the line still knotted to it and running off over the lip; a slate tally of depths propped by it.
#   RopeCoils.png    (1x1, drawn at 1.3) coils of rope dropped by a hole's lip, a canvas bag of iron pitons spilling
#                    and a hammer.
#   python art_unbottom.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (22, 22, 28, 255)
WOOD, WOOD2, WOOD3 = (136, 100, 64, 255), (100, 74, 48, 255), (170, 134, 92, 255)
ROPE, ROPE2 = (206, 180, 124, 255), (160, 134, 86, 255)
IRON, IRON2 = (96, 98, 108, 255), (150, 154, 166, 255)
SLATE = (70, 74, 84, 255)
CANVAS, CANVAS2 = (186, 172, 136, 255), (150, 136, 102, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def stick(d, a, b, w, col):
    d.line(sc([a, b]), fill=OL, width=int((w + 2.6) * S))
    d.line(sc([a, b]), fill=col, width=int(w * S))


# ---------------------------------------------------------------- the reel
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(10, 10, 16, 100))
for x0, x1 in ((22, 40), (84, 66)):                                                         # the A-frames
    stick(d, (x0, 112), (52 if x0 < 50 else 62, 46), 4, WOOD)
    stick(d, (x1, 112), (52 if x0 < 50 else 62, 46), 4, WOOD)
stick(d, (24, 98), (84, 98), 3, WOOD2)
# the drum, bare
d.rectangle(sc([(40, 42), (76, 66)]), fill=WOOD3, outline=OL, width=3 * S)
for x in (46, 52, 58, 64, 70):
    d.line(sc([(x, 44), (x, 64)]), fill=WOOD2, width=S)
d.ellipse(sc([(32, 38), (46, 70)]), fill=WOOD, outline=OL, width=3 * S)
d.ellipse(sc([(70, 38), (84, 70)]), fill=WOOD, outline=OL, width=3 * S)
d.ellipse(sc([(74, 50), (80, 58)]), fill=IRON, outline=OL, width=S)
stick(d, (78, 54), (96, 62), 3, IRON2)                                                        # the crank
stick(d, (96, 62), (98, 52), 3, WOOD3)
# the line's last turn, knotted, running off over the lip
d.line(sc([(58, 64), (60, 72), (74, 84), (104, 96), (124, 112)]), fill=OL, width=int(4 * S), joint='curve')
d.line(sc([(58, 64), (60, 72), (74, 84), (104, 96), (124, 112)]), fill=ROPE, width=int(2.2 * S), joint='curve')
d.ellipse(sc([(55, 61), (63, 69)]), fill=ROPE2, outline=OL, width=S)
# the slate of depths
d.polygon(sc([(4, 74), (22, 70), (26, 100), (8, 104)]), fill=SLATE, outline=OL, width=2 * S)
for k in range(5):
    y = 78 + k * 4.6
    d.line(sc([(9, y + 0.6), (19 - (k % 2) * 3, y - 1)]), fill=(214, 214, 220, 255), width=S)
d.line(sc([(9, 101), (21, 92)]), fill=(214, 214, 220, 255), width=S)                            # the last struck through
save(im, 'SoundingReel')

# ---------------------------------------------------------------- the coils
im, d = canvas()
d.ellipse(sc([(8, 98), (120, 124)]), fill=(10, 10, 16, 100))


def coil(cx, cy, rx, ry, turns):
    for k in range(turns):
        f = 1 - k * 0.16
        d.ellipse(sc([(cx - rx * f, cy - ry * f - k * 2), (cx + rx * f, cy + ry * f - k * 2)]), outline=OL, width=int(5.6 * S))
        d.ellipse(sc([(cx - rx * f, cy - ry * f - k * 2), (cx + rx * f, cy + ry * f - k * 2)]), outline=ROPE if k % 2 == 0 else ROPE2, width=int(3 * S))


coil(42, 92, 30, 14, 4)
coil(80, 72, 24, 11, 3)
d.line(sc([(100, 72), (112, 84), (106, 100), (120, 110)]), fill=OL, width=int(5 * S), joint='curve')   # a loose end
d.line(sc([(100, 72), (112, 84), (106, 100), (120, 110)]), fill=ROPE, width=int(2.6 * S), joint='curve')
# the bag of pitons
d.polygon(sc([(76, 96), (98, 92), (106, 116), (78, 120)]), fill=CANVAS, outline=OL, width=3 * S)
d.polygon(sc([(76, 96), (98, 92), (94, 102), (80, 104)]), fill=CANVAS2)
for (x, y, a) in ((96, 112, 20), (104, 108, -30), (110, 118, 70)):
    dx, dy = math.cos(math.radians(a)) * 8, math.sin(math.radians(a)) * 8
    stick(d, (x, y), (x + dx, y + dy), 1.6, IRON2)
    d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), outline=OL, width=int(1.4 * S))
# the hammer
stick(d, (10, 118), (38, 112), 2.6, WOOD3)
d.polygon(sc([(34, 104), (44, 102), (46, 120), (36, 122)]), fill=IRON, outline=OL, width=2 * S)
save(im, 'RopeCoils')
print('ok')
