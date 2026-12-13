# Fireworks to order (backlog 32, Design/CookingBacklog.md): a crate of fireworks made at the crafting spot, 128x128.
#   Cooking/FireworksCrate.png   a small slatted crate, a red burst stencilled on its side, the paper-wrapped rockets
#                                standing up out of it in red, gold, white and blue with their sticks and twisted fuses,
#                                and straw packed between them.
#   python art_fireworkscrate.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
W = 128
OL = (24, 18, 14, 255)
rnd = random.Random(32)


def sc(pts): return [(x * S, y * S) for x, y in pts]


im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# shadow
sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(sh).ellipse(sc([(22, 104), (112, 122)]), fill=(0, 0, 0, 90))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)

# the rockets, behind the crate's front: paper tubes with cone tops, sticks down into the crate
cols = [(196, 40, 40), (226, 178, 52), (236, 232, 220), (52, 92, 176), (196, 40, 40), (226, 178, 52), (52, 92, 176)]
xs = [34, 44, 54, 64, 74, 84, 94]
for i, x in enumerate(xs):
    x += rnd.uniform(-1.5, 1.5)
    top = rnd.uniform(18, 34)
    lean = rnd.uniform(-2.5, 2.5)
    c = cols[i]
    tube = [(x - 4 + lean, top + 8), (x + 4 + lean, top + 8), (x + 4, 66), (x - 4, 66)]
    d.polygon(sc(tube), fill=c + (255,), outline=OL)
    # a pale band of paper round each, and the cone on top
    d.line(sc([(x - 4 + lean * 0.7, top + 18), (x + 4 + lean * 0.7, top + 18)]), fill=(250, 244, 230, 255), width=int(1.6 * S))
    d.polygon(sc([(x - 4.5 + lean, top + 8), (x + 4.5 + lean, top + 8), (x + lean * 1.1, top)]), fill=tuple(int(v * 0.8) for v in c) + (255,), outline=OL)
    # the twisted fuse out of the cone
    f = [(x + lean * 1.1, top)]
    for k in range(4):
        f.append((f[-1][0] + (1.4 if k % 2 else -1.4), f[-1][1] - 1.8))
    d.line(sc(f), fill=(90, 70, 50, 255), width=int(0.9 * S), joint='curve')
    # a star or two stamped on the paper
    if i % 2 == 0:
        sx, sy = x + lean * 0.5, top + 26
        pts = []
        for k in range(10):
            a = -math.pi / 2 + k * math.pi / 5
            r = 2.4 if k % 2 == 0 else 1.0
            pts.append((sx + math.cos(a) * r, sy + math.sin(a) * r))
        d.polygon(sc(pts), fill=(250, 240, 200, 255))

# straw packed between them, over the rim
for k in range(60):
    x = rnd.uniform(24, 104); y = rnd.uniform(56, 66)
    a = rnd.uniform(-0.8, 0.8) + (math.pi if rnd.random() < 0.5 else 0)
    L = rnd.uniform(4, 9)
    d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L * 0.5)]), fill=(214, 186, 104, 255), width=int(0.8 * S))

# the crate: a slatted front and the top edge, in pale pine
WOOD, WOOD2, WOOD3 = (196, 156, 102), (162, 122, 76), (226, 194, 140)
d.polygon(sc([(20, 62), (108, 62), (110, 68), (18, 68)]), fill=WOOD3 + (255,), outline=OL)
for j in range(3):
    y0 = 68 + j * 12
    d.rectangle(sc([(18, y0), (110, y0 + 11)]), fill=(WOOD if j % 2 == 0 else WOOD2) + (255,), outline=OL)
    for k in range(5):
        gx = 24 + rnd.uniform(0, 80)
        d.line(sc([(gx, y0 + 3 + rnd.uniform(0, 4)), (gx + rnd.uniform(8, 16), y0 + 3 + rnd.uniform(0, 4))]), fill=WOOD2 + (180,), width=int(0.6 * S))
for x in (18, 104):
    d.rectangle(sc([(x, 66), (x + 6, 104)]), fill=WOOD2 + (255,), outline=OL)
for x, y in ((21, 71), (21, 99), (107, 71), (107, 99)):
    d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(70, 60, 56, 255))

# a red burst stencilled on the front, and a band of "do not drop" stripes under it
cx, cy = 64, 86
st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
for k in range(12):
    a = k * math.pi / 6
    sd.line(sc([(cx + math.cos(a) * 3, cy + math.sin(a) * 3), (cx + math.cos(a) * 11, cy + math.sin(a) * 11)]), fill=(170, 30, 26, 230), width=int(2 * S))
    sd.ellipse(sc([(cx + math.cos(a) * 12.5 - 1.2, cy + math.sin(a) * 12.5 - 1.2), (cx + math.cos(a) * 12.5 + 1.2, cy + math.sin(a) * 12.5 + 1.2)]), fill=(170, 30, 26, 230))
sd.ellipse(sc([(cx - 3, cy - 3), (cx + 3, cy + 3)]), fill=(170, 30, 26, 230))
im.alpha_composite(st)

im.resize((W, W), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'FireworksCrate.png'))
print('ok')
