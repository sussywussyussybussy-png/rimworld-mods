# The slate on the wall (bar backlog 59, OS_TabSlate): a chalk slate in a wooden frame on a little easel by the bar,
# the running tabs chalked up on it by name with the sums against them, the top name underlined, a stub of chalk on
# the ledge and a rag hung off the corner. In the cooking pieces' style: flat colour, a dark outline. 128x128.
#   python art_tabslate.py "<mod>/Textures/OpenSeas"
import sys, os, random
from PIL import Image, ImageDraw

T = sys.argv[1]
S = 4
OL = (46, 32, 24, 255)
rng = random.Random(59)


def sc(pts): return [(x * S, y * S) for x, y in pts]


im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the easel's legs, behind
for x0, x1 in ((40, 30), (88, 98)):
    d.polygon(sc([(x0 - 3, 70), (x0 + 3, 70), (x1 + 3, 124), (x1 - 3, 124)]), fill=(120, 78, 46, 255), outline=OL)
d.polygon(sc([(61, 60), (67, 60), (70, 122), (64, 122)]), fill=(98, 62, 36, 255), outline=OL)
# the frame and the slate
d.rounded_rectangle(sc([(14, 10), (114, 90)]), radius=3 * S, fill=(150, 100, 58, 255), outline=OL, width=int(1.6 * S))
d.rectangle(sc([(20, 16), (108, 84)]), fill=(52, 58, 60, 255), outline=OL, width=int(1.0 * S))
d.rectangle(sc([(22, 18), (106, 30)]), fill=(60, 67, 70, 255))
# the grain of the frame
for y in (12, 87):
    d.line(sc([(18, y), (110, y)]), fill=(176, 124, 76, 255), width=int(0.7 * S))
# chalk: a heading, then four names with sums, the top one underlined
CH = (232, 230, 220, 255)
d.line(sc([(32, 22), (58, 22)]), fill=CH, width=int(1.4 * S))
d.line(sc([(70, 22), (96, 22)]), fill=CH, width=int(1.4 * S))
for k, (nl, sl) in enumerate(((30, 14), (24, 10), (28, 8), (20, 6))):
    y = 38 + k * 11
    x = 28
    while x < 28 + nl:
        w = rng.uniform(3, 7)
        d.line(sc([(x, y + rng.uniform(-0.4, 0.4)), (x + w, y + rng.uniform(-0.4, 0.4))]), fill=CH, width=int(1.2 * S))
        x += w + rng.uniform(1.2, 2.2)
    d.line(sc([(98 - sl, y), (98, y)]), fill=CH, width=int(1.2 * S))
    if k == 0:
        d.line(sc([(26, y + 4), (100, y + 4.6)]), fill=(240, 200, 120, 255), width=int(1.0 * S))      # the top name, underlined
# smudges where it was wiped
for _ in range(5):
    x, y = rng.uniform(26, 100), rng.uniform(34, 80)
    d.ellipse(sc([(x - 8, y - 1.6), (x + 8, y + 1.6)]), fill=(66, 72, 74, 90))
# the ledge, the chalk stub, the rag
d.rectangle(sc([(16, 90), (112, 95)]), fill=(132, 86, 50, 255), outline=OL, width=int(1.0 * S))
d.rounded_rectangle(sc([(80, 86), (92, 90)]), radius=S, fill=(244, 242, 232, 255), outline=OL, width=int(0.6 * S))
d.polygon(sc([(104, 10), (114, 12), (116, 32), (110, 38), (104, 30)]), fill=(196, 184, 150, 255), outline=OL)
d.line(sc([(107, 16), (111, 32)]), fill=(160, 148, 116, 255), width=int(0.7 * S))
out = im.resize((128, 128), Image.LANCZOS)
out.save(os.path.join(T, 'Cooking', 'TabSlate.png'))
print('done')
