# The rival's signboard (RivalSign.cs): Textures/OpenSeas/Cooking/RivalSign.png, 256x128, drawn (2,1).
# A long board of dark lacquered wood on two hanging cords, a gold border and a run of gold brush-strokes for the name
# (no real letters), a painted carp in a roundel at the right end, and a red paper lantern tied on at the left.
#   python BarArt_RivalSign.py <Textures>/OpenSeas/Cooking
import sys, os, math, random
from PIL import Image, ImageDraw

OUT = sys.argv[1]
S = 4
W, H = 256, 128
OL = (30, 20, 18, 255)
WOOD, WOODH, WOODD = (70, 34, 28, 255), (104, 54, 42, 255), (44, 20, 18, 255)
GOLD, GOLDD = (226, 186, 92, 255), (170, 128, 54, 255)

im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
def sc(pts): return [(x * S, y * S) for x, y in pts]

x0, y0, x1, y1 = 14, 30, 242, 86
# the cords
for cx in (52, 204):
    d.line(sc([(cx, y0), (cx - 10 if cx < 128 else cx + 10, 6)]), fill=OL, width=int(2.6 * S))
    d.line(sc([(cx, y0), (cx - 10 if cx < 128 else cx + 10, 6)]), fill=(170, 150, 110, 255), width=int(1.2 * S))
# the shadow and the board
d.rounded_rectangle(sc([(x0 + 3, y0 + 4), (x1 + 3, y1 + 4)]), radius=6 * S, fill=(0, 0, 0, 60))
d.rounded_rectangle(sc([(x0, y0), (x1, y1)]), radius=6 * S, fill=WOOD, outline=OL, width=int(2 * S))
for k in range(5):                                                                    # the grain
    y = y0 + 9 + k * 10
    d.line(sc([(x0 + 6, y), (x1 - 6, y + random.Random(k).uniform(-2, 2))]), fill=WOODD, width=S)
d.line(sc([(x0 + 8, y0 + 4), (x1 - 8, y0 + 4)]), fill=WOODH, width=int(1.6 * S))
d.rounded_rectangle(sc([(x0 + 5, y0 + 5), (x1 - 5, y1 - 5)]), radius=4 * S, outline=GOLD, width=int(1.6 * S))
# the name: gold brush strokes, not letters: five glyphs of three to five strokes each in a box
rnd = random.Random(3)
for g in range(5):
    gx, gy, gw, gh = 40 + g * 30, 46, 22, 26
    for k in range(rnd.randint(3, 5)):
        kind = rnd.random()
        if kind < 0.35:                                  # a downstroke
            x = gx + rnd.uniform(3, gw - 3)
            d.line(sc([(x, gy + rnd.uniform(0, 6)), (x + rnd.uniform(-3, 3), gy + gh - rnd.uniform(0, 6))]), fill=GOLD, width=int(3 * S))
        elif kind < 0.7:                                 # a crossstroke
            y = gy + rnd.uniform(3, gh - 3)
            d.line(sc([(gx + rnd.uniform(0, 6), y), (gx + gw - rnd.uniform(0, 6), y + rnd.uniform(-2, 2))]), fill=GOLD, width=int(2.6 * S))
        elif kind < 0.85:                                # a hooked sweep
            d.arc(sc([(gx + rnd.uniform(0, 6), gy + rnd.uniform(4, 10)), (gx + gw - rnd.uniform(0, 4), gy + gh)]), rnd.choice([20, 110, 200]), rnd.choice([150, 240, 330]), fill=GOLD, width=int(2.6 * S))
        else:                                            # a dot
            x, y = gx + rnd.uniform(4, gw - 4), gy + rnd.uniform(2, gh - 4)
            d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=GOLD)
# the roundel with its carp
cx, cy, r = 212, 58, 20
d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(232, 222, 196, 255), outline=GOLD, width=int(2 * S))
body = [(cx - 13, cy + 2), (cx - 4, cy - 8), (cx + 8, cy - 6), (cx + 13, cy), (cx + 8, cy + 6), (cx - 4, cy + 8)]
d.polygon(sc(body), fill=(214, 92, 52, 255), outline=OL)
d.polygon(sc([(cx + 12, cy), (cx + 19, cy - 7), (cx + 17, cy), (cx + 19, cy + 7)]), fill=(214, 92, 52, 255), outline=OL)
d.ellipse(sc([(cx - 9, cy - 2), (cx - 6, cy + 1)]), fill=OL)
for k in range(3): d.arc(sc([(cx - 4 + k * 5, cy - 5), (cx + 2 + k * 5, cy + 5)]), 300, 60, fill=(240, 160, 110, 255), width=S)
# the red paper lantern tied on at the left end
lx, ly = 32, 106
d.line(sc([(lx, y1), (lx, ly - 14)]), fill=OL, width=int(1.6 * S))
d.ellipse(sc([(lx - 10, ly - 12), (lx + 10, ly + 12)]), fill=(204, 46, 40, 255), outline=OL, width=int(2 * S))
for k in (4, 8): d.ellipse(sc([(lx - 10 + k, ly - 12), (lx + 10 - k, ly + 12)]), outline=(150, 30, 28, 255), width=S)
d.rectangle(sc([(lx - 5, ly - 15), (lx + 5, ly - 11)]), fill=(40, 30, 28, 255))
d.rectangle(sc([(lx - 5, ly + 11), (lx + 5, ly + 15)]), fill=(40, 30, 28, 255))
d.ellipse(sc([(lx - 4, ly - 6), (lx + 1, ly + 1)]), fill=(250, 140, 110, 160))
os.makedirs(OUT, exist_ok=True)
im.resize((W, H), Image.LANCZOS).save(os.path.join(OUT, 'RivalSign.png'))
print('ok')
