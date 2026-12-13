# The jar of stick cards (PitLeviathanDishes.Jar, backlog 322). 128x128, in the cooking art's manner: thick dark
# outlines, flat colour with a highlight.
#   Cooking/BoardJar.png   a tall glass jar crammed with the bamboo sticks of leviathan moriawase, fanned out of the
#                          neck at all angles, each with its little paper card on top written over in black and red
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
rnd = random.Random(4322)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


im = new()
sh = new(); ImageDraw.Draw(sh).ellipse(sc([(30, 104), (98, 122)]), fill=(0, 0, 0, 110)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)
# the sticks, behind and through the jar's mouth, fanned out
sticks = []
for k in range(13):
    a = math.radians(-90 + (k - 6) * 8 + rnd.uniform(-3, 3))
    L = rnd.uniform(40, 56)
    x0, y0 = 64 + (k - 6) * 1.2, 70
    sticks.append(((x0, y0), (x0 + math.cos(a) * L, y0 + math.sin(a) * L)))
for (p0, p1) in sticks:
    d.line(sc([p0, p1]), fill=OL, width=int(3.2 * S))
    d.line(sc([p0, p1]), fill=(214, 180, 112, 255), width=int(1.6 * S))
for (p0, p1) in sticks:                                                   # the cards
    x, y = p1
    w, h = 9, 6
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=(246, 240, 224, 255), outline=OL, width=max(1, int(0.9 * S)))
    for j in range(3):
        d.line(sc([(x - w / 2 + 1.5, y - 1.6 + j * 1.6), (x - w / 2 + 1.5 + rnd.uniform(3, 6), y - 1.6 + j * 1.6)]), fill=(150, 30, 30, 255) if j == 0 else (30, 26, 24, 255), width=max(1, int(0.6 * S)))
# the jar: a tall rounded body, a thick lip
jar = [(40, 52), (88, 52), (92, 60), (92, 108), (86, 114), (42, 114), (36, 108), (36, 60)]
gl = new(); gd = ImageDraw.Draw(gl)
gd.polygon(sc(jar), fill=(170, 210, 210, 110))
for k in range(9):                                                        # the sticks seen through the glass
    x = 46 + k * 4.5
    gd.line(sc([(x, 110), (64 + (k - 4) * 1.2, 54)]), fill=(200, 168, 104, 150), width=int(1.4 * S))
gd.line(sc([(44, 62), (44, 104)]), fill=(255, 255, 255, 170), width=int(3 * S))
gd.line(sc([(50, 60), (50, 76)]), fill=(255, 255, 255, 110), width=int(1.6 * S))
im.alpha_composite(gl)
d = ImageDraw.Draw(im)
d.line(sc(jar + [jar[0]]), fill=OL, width=int(1.8 * S), joint='curve')
d.rectangle(sc([(38, 46), (90, 54)]), fill=(150, 196, 196, 255), outline=OL, width=int(1.6 * S))   # the lip
d.line(sc([(42, 48.5), (86, 48.5)]), fill=(230, 250, 250, 220), width=int(1.2 * S))
# a paper label on the jar
d.rectangle(sc([(52, 80), (78, 96)]), fill=(240, 230, 204, 255), outline=OL, width=max(1, int(1.0 * S)))
d.line(sc([(56, 85), (74, 85)]), fill=(150, 30, 30, 255), width=max(1, int(1.2 * S)))
d.line(sc([(56, 90), (70, 90)]), fill=(30, 26, 24, 255), width=max(1, int(0.9 * S)))
im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'BoardJar.png'))
print('ok')
