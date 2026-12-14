# The bowl of the deep (PitDeepBowl.cs, backlog 348). 128x128, in the cooking art's manner: thick dark outlines, flat
# colour with a highlight.
#   Cooking/DeepBowl.png   a deep black lacquer bowl, red inside the rim, full to the brim of a clear amber stock
#                          simmered a day from the bones of three leviathans: three colours of fat on it that will not
#                          run together (a blue, a gold, a red), a knuckle of white bone standing out of it, steam
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
rnd = random.Random(4348)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


im = new()
sh = new(); ImageDraw.Draw(sh).ellipse(sc([(18, 96), (110, 120)]), fill=(0, 0, 0, 110)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)
# the bowl: a deep black lacquer body, a foot
d.polygon(sc([(46, 104), (82, 104), (78, 112), (50, 112)]), fill=(30, 24, 26, 255), outline=OL)
d.chord(sc([(14, 38), (114, 112)]), 0, 180, fill=(34, 28, 30, 255), outline=OL, width=int(1.6 * S))
d.arc(sc([(20, 44), (108, 106)]), 20, 70, fill=(110, 90, 96, 255), width=int(2 * S))
# the rim, red inside
d.ellipse(sc([(14, 56), (114, 82)]), fill=(150, 34, 30, 255), outline=OL, width=int(1.6 * S))
# the stock
d.ellipse(sc([(19, 59), (109, 79)]), fill=(196, 140, 54, 255))
d.ellipse(sc([(30, 62), (98, 76)]), fill=(214, 164, 70, 255))
# three colours of fat on it, in their own rings
for (x, y, col) in ((44, 66, (110, 170, 220, 255)), (70, 72, (250, 210, 90, 255)), (86, 65, (220, 80, 60, 255))):
    for k in range(5):
        rx, ry = rnd.uniform(2, 4.5), rnd.uniform(1.2, 2.2)
        u, v = x + rnd.uniform(-6, 6), y + rnd.uniform(-2.5, 2.5)
        d.ellipse(sc([(u - rx, v - ry), (u + rx, v + ry)]), fill=col)
        d.ellipse(sc([(u - rx * 0.4, v - ry * 0.6), (u, v - ry * 0.1)]), fill=(255, 255, 240, 200))
# a knuckle of bone standing out of it
d.polygon(sc([(58, 70), (54, 50), (60, 44), (66, 48), (64, 70)]), fill=(240, 232, 214, 255), outline=OL)
d.ellipse(sc([(50, 40), (62, 50)]), fill=(240, 232, 214, 255), outline=OL)
d.ellipse(sc([(58, 42), (70, 52)]), fill=(232, 222, 202, 255), outline=OL)
d.line(sc([(57, 52), (59, 66)]), fill=(255, 255, 250, 255), width=int(1 * S))
# steam
st = new(); sd = ImageDraw.Draw(st)
for k, x0 in enumerate((38, 66, 90)):
    pts = [(x0 + math.sin(t * 0.5 + k) * 4, 56 - t * 3.2) for t in range(12)]
    sd.line(sc(pts), fill=(255, 255, 255, 120), width=int(3 * S), joint='curve')
im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.6 * S)))
im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'DeepBowl.png'))
print('ok')
