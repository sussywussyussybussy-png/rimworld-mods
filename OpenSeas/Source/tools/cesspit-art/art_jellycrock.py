# Round 213 of the perfect cesspit: the jelly-catcher's crock for the jellyfish bloom. 128x128, 1x1.
#   JellyCrock.png  a stoneware crock, open, full of jellyfish cut in strips and packed in salt; its lid on the silt
#                   beside it with the stone that held it down; a hoop net on a long pole leaned against it, a jelly
#                   still caught in the mesh.
#   python art_jellycrock.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 26, 30, 255)
GLAZE, GLAZE2, POT, POT2 = (214, 200, 166, 255), (186, 170, 136, 255), (150, 108, 76, 255), (118, 82, 56, 255)
JELLY, JELLY2, SALT = (240, 196, 196, 255), (214, 156, 170, 255), (250, 250, 246, 255)
WOOD, WOOD2 = (150, 110, 70, 255), (108, 78, 48, 255)
STONE = (128, 126, 130, 255)
NET = (60, 56, 60, 255)
PINK = (255, 170, 220, 200)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(sh).ellipse(sc([(22, 92), (96, 118)]), fill=(0, 0, 0, 70))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)

# the net's pole, behind the crock: from the silt at the right up to the hoop at the top
d.line(sc([(116, 118), (92, 30)]), fill=OL, width=int(5 * S))
d.line(sc([(116, 118), (92, 30)]), fill=WOOD, width=int(3 * S))
d.line(sc([(113, 110), (100, 62)]), fill=WOOD2, width=int(1 * S))

# the crock: a rounded body, the glaze over the top half
cx, top, bot, hw = 54, 46, 104, 24
body = [(cx - hw + 4, top), (cx + hw - 4, top), (cx + hw + 3, top + 16), (cx + hw, bot - 8), (cx + hw - 8, bot),
        (cx - hw + 8, bot), (cx - hw, bot - 8), (cx - hw - 3, top + 16)]
d.polygon(sc(body), fill=POT, outline=OL, width=int(2.4 * S))
glaze = [(cx - hw + 4, top), (cx + hw - 4, top), (cx + hw + 3, top + 16), (cx + hw + 2, top + 30)]
gl = [(cx - hw + 5, top + 1), (cx + hw - 5, top + 1), (cx + hw + 2, top + 16), (cx + hw + 1, top + 28)]
for i in range(9):
    x = cx + hw + 1 - i * 6.3
    gl.append((x, top + 28 + (4 if i % 2 else 0)))
gl.append((cx - hw - 2, top + 28)); gl.append((cx - hw - 2, top + 16))
d.polygon(sc(gl), fill=GLAZE)
d.line(sc([(cx - hw + 2, top + 40), (cx + hw - 2, top + 40)]), fill=POT2, width=int(1.6 * S))
d.line(sc([(cx + hw - 6, top + 8), (cx + hw - 2, top + 26)]), fill=(240, 232, 206, 255), width=int(1.8 * S))
d.polygon(sc(body), outline=OL, width=int(2.4 * S))
# its mouth, full of the strips in their salt
d.ellipse(sc([(cx - hw + 3, top - 6), (cx + hw - 3, top + 6)]), fill=GLAZE2, outline=OL, width=int(2 * S))
d.ellipse(sc([(cx - hw + 7, top - 3.6), (cx + hw - 7, top + 3.6)]), fill=JELLY2)
rnd = random.Random(4)
for i in range(7):
    x = cx - 14 + i * 4.6 + rnd.uniform(-1, 1)
    d.line(sc([(x - 2, top + 1.6), (x + 2.4, top - 2.6)]), fill=JELLY, width=int(2 * S))
for i in range(14):
    x = cx + rnd.uniform(-15, 15); y = top + rnd.uniform(-2.6, 2.6)
    d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=SALT)

# the lid on the silt at the left, and its stone
d.ellipse(sc([(4, 100), (34, 112)]), fill=WOOD, outline=OL, width=int(2 * S))
d.line(sc([(10, 106), (28, 106)]), fill=WOOD2, width=int(1.2 * S))
d.ellipse(sc([(12, 92), (26, 104)]), fill=STONE, outline=OL, width=int(1.8 * S))
d.arc(sc([(14, 94), (24, 102)]), 200, 280, fill=(170, 168, 172, 255), width=int(1.2 * S))

# the hoop and its net, leaned against the crock's shoulder
hx, hy, rx, ry = 88, 26, 17, 13
d.ellipse(sc([(hx - rx, hy - ry), (hx + rx, hy + ry)]), fill=(120, 140, 150, 60))
for k in range(-3, 4):
    x = hx + k * 4.6
    h = ry * math.sqrt(max(0.0, 1 - (k * 4.6 / rx) ** 2))
    d.line(sc([(x, hy - h), (x, hy + h)]), fill=NET, width=int(0.8 * S))
for k in range(-2, 3):
    y = hy + k * 4.6
    wdt = rx * math.sqrt(max(0.0, 1 - (k * 4.6 / ry) ** 2))
    d.line(sc([(hx - wdt, y), (hx + wdt, y)]), fill=NET, width=int(0.8 * S))
# the jelly still caught in it
jl = Image.new('RGBA', im.size, (0, 0, 0, 0))
jd = ImageDraw.Draw(jl)
jd.pieslice(sc([(hx - 8, hy - 8), (hx + 6, hy + 6)]), 180, 360, fill=PINK)
for k in range(4):
    jd.line(sc([(hx - 6 + k * 3.4, hy - 1), (hx - 7 + k * 3.4, hy + 7)]), fill=PINK, width=int(1 * S))
im.alpha_composite(jl.filter(ImageFilter.GaussianBlur(0.6 * S)))
d = ImageDraw.Draw(im)
d.ellipse(sc([(hx - rx, hy - ry), (hx + rx, hy + ry)]), outline=OL, width=int(3.6 * S))
d.ellipse(sc([(hx - rx, hy - ry), (hx + rx, hy + ry)]), outline=(170, 150, 110, 255), width=int(1.6 * S))

save(im, 'JellyCrock')
print('ok')
