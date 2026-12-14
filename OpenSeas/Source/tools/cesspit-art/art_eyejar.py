# The eye in brine (PitEyeInBrine.cs, backlog 346). 128x128, in the cooking art's manner: thick dark outlines, flat
# colour with a highlight.
#   Cooking/EyeJar.png   a squat glass jar of yellow-green brine with a waxed cloth tied over its mouth, and in it,
#                        filling it, a leviathan's eye: a great pale ball veined red, a gold iris, a black slit pupil
#                        turned a little to one side, a strand of nerve trailing down
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
rnd = random.Random(4346)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


im = new()
sh = new(); ImageDraw.Draw(sh).ellipse(sc([(26, 104), (102, 122)]), fill=(0, 0, 0, 110)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
jar = [(34, 40), (94, 40), (100, 50), (100, 106), (92, 114), (36, 114), (28, 106), (28, 50)]
# the brine
br = new(); bd = ImageDraw.Draw(br)
bd.polygon(sc([(30, 52), (98, 52), (98, 106), (91, 112), (37, 112), (30, 106)]), fill=(186, 190, 92, 200))
im.alpha_composite(br)
d = ImageDraw.Draw(im)
# the nerve, trailing down
d.line(sc([(70, 96), (74, 104), (70, 110)]), fill=OL, width=int(4 * S), joint='curve')
d.line(sc([(70, 96), (74, 104), (70, 110)]), fill=(196, 120, 118, 255), width=int(2.2 * S), joint='curve')
# the eye
cx, cy, R = 64, 77, 23
d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=(226, 218, 196, 255), outline=OL, width=int(1.6 * S))
for k in range(11):                                                       # the veins
    a = rnd.uniform(0, 6.28); r0 = R - 0.5
    pts = [(cx + math.cos(a) * r0, cy + math.sin(a) * r0)]
    for j in range(4):
        a += rnd.uniform(-0.25, 0.25); r0 -= rnd.uniform(2.5, 4)
        pts.append((cx + math.cos(a) * r0, cy + math.sin(a) * r0))
    d.line(sc(pts), fill=(176, 58, 52, 255), width=max(1, int(0.7 * S)))
ix, iy, ir = cx - 5, cy - 2, 12                                           # turned a little, to follow you
d.ellipse(sc([(ix - ir, iy - ir), (ix + ir, iy + ir)]), fill=(206, 156, 46, 255), outline=OL, width=int(1.2 * S))
for k in range(18):
    a = k * 6.283 / 18
    d.line(sc([(ix + math.cos(a) * 4, iy + math.sin(a) * 4), (ix + math.cos(a) * (ir - 1), iy + math.sin(a) * (ir - 1))]), fill=(150, 100, 24, 255), width=max(1, int(0.6 * S)))
d.ellipse(sc([(ix - 2.4, iy - 9), (ix + 2.4, iy + 9)]), fill=(16, 12, 12, 255))
d.ellipse(sc([(ix + 3, iy - 7), (ix + 7, iy - 3)]), fill=(255, 255, 250, 235))
# the glass over it all
gl = new(); gd = ImageDraw.Draw(gl)
gd.polygon(sc(jar), fill=(180, 214, 210, 60))
gd.line(sc([(35, 58), (35, 102)]), fill=(255, 255, 255, 170), width=int(3 * S))
gd.line(sc([(41, 56), (41, 70)]), fill=(255, 255, 255, 110), width=int(1.6 * S))
im.alpha_composite(gl)
d = ImageDraw.Draw(im)
d.line(sc(jar + [jar[0]]), fill=OL, width=int(1.8 * S), joint='curve')
d.line(sc([(30, 52), (98, 52)]), fill=(230, 236, 150, 255), width=max(1, int(1.0 * S)))
# the waxed cloth over the mouth, tied with string
d.polygon(sc([(30, 30), (98, 30), (104, 44), (96, 46), (90, 42), (76, 47), (62, 42), (48, 47), (36, 42), (24, 46)]), fill=(166, 120, 70, 255), outline=OL)
d.line(sc([(32, 33), (96, 33)]), fill=(206, 164, 110, 255), width=int(1.2 * S))
d.line(sc([(30, 41), (98, 41)]), fill=(232, 222, 196, 255), width=int(1.6 * S))
d.line(sc([(96, 41), (104, 50), (100, 54)]), fill=(232, 222, 196, 255), width=int(1.2 * S))
im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'EyeJar.png'))
print('ok')
