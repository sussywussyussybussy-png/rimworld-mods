# Bar 337 (13 Dec): the item Pele's tears, a few black glass drops in a little heap, each with a dull red ember at its
# core and a glint on top, and their fine glass threads trailing.   Cesspit/PeleTearsItem.png 128x128
#   python art_peletearsitem.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter
T = sys.argv[1]; S = 4; W = 128
def sc(pts): return [(x * S, y * S) for x, y in pts]
rnd = random.Random(337)
im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(sh)
drops = []
for k in range(9):
    x, y = 64 + rnd.gauss(0, 14), 66 + rnd.gauss(0, 10); r = rnd.uniform(6, 10); a = rnd.uniform(0, 2 * math.pi)
    drops.append((y, x, r, a))
drops.sort()
for y, x, r, a in drops: sd.ellipse(sc([(x - r + 2, y - r * 0.8 + 3), (x + r + 2, y + r * 0.8 + 3)]), fill=(0, 0, 0, 120))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
glow = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(glow)
d = ImageDraw.Draw(im)
for y, x, r, a in drops:
    tx, ty = x + math.cos(a) * r * 2.6, y + math.sin(a) * r * 2.0                     # the glass thread trailing
    d.line(sc([(x, y), (tx, ty)]), fill=(40, 36, 34, 255), width=max(1, int(0.8 * S)))
    pts = [(x + math.cos(t) * r * (1 + 0.25 * max(0, math.cos(t - a))), y + math.sin(t) * r * 0.85 * (1 + 0.25 * max(0, math.cos(t - a)))) for t in [i * math.pi / 16 for i in range(32)]]
    d.polygon(sc(pts), fill=(26, 22, 22, 255), outline=(8, 6, 6, 255))
    gd.ellipse(sc([(x - r * 0.45, y - r * 0.35), (x + r * 0.45, y + r * 0.45)]), fill=(255, 90, 30, 255))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.25)]), fill=(220, 220, 230, 230))
g2 = glow.filter(ImageFilter.GaussianBlur(1.6 * S))
im.alpha_composite(Image.composite(g2, Image.new('RGBA', im.size, (0, 0, 0, 0)), im.split()[3].point(lambda v: 160 if v > 0 else 0)))
im = im.resize((W, W), Image.LANCZOS)
im.save(os.path.join(T, 'Cesspit', 'PeleTearsItem.png'))
print('ok')
