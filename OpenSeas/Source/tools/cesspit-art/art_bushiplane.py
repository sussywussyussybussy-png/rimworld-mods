# The bushi plane (PitLeviathanDishes.Shave, backlog 324). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/BushiPlane.png   a squat Japanese-style plane, a block of dark oak with a sole and a fist-sized knob of
#                            leviathan bone pegged at its nose, the steel iron wedged through its mouth at a slant, and
#                            out of the mouth a curl of bushi shaving, thin as paper, rose-amber and see-through
#   python art_bushiplane.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
W_, WD, WL = (128, 84, 50, 255), (86, 54, 32, 255), (170, 122, 78, 255)
BONE, BONED = (236, 226, 198, 255), (170, 152, 118, 255)
STEEL, STEELL = (130, 140, 150, 255), (214, 222, 230, 255)
FLAKE = (232, 160, 130, 190)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def P(d, pts, fill, w=1.6):
    d.polygon(sc(pts), fill=fill)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(w * S), joint='curve')


im = new()
shadow(im, [(10, 78), (118, 108)])
d = ImageDraw.Draw(im)
# the block: a long box seen from above and the near side, a little turned
top = [(14, 62), (92, 46), (112, 60), (34, 78)]
side = [(34, 78), (112, 60), (112, 71), (34, 89)]
end = [(14, 62), (34, 78), (34, 89), (14, 73)]
P(d, side, W_); P(d, end, WD); P(d, top, WL)
for k in range(5):                                                         # the grain along the top
    t = 0.15 + k * 0.17
    a = (14 + (34 - 14) * t, 62 + (78 - 62) * t); b = (92 + (112 - 92) * t, 46 + (60 - 46) * t)
    d.line(sc([a, ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2 + (1.2 if k % 2 else -1.0)), b]), fill=W_[:3] + (200,), width=max(1, int(0.8 * S)), joint='curve')
# the mouth and the iron through it, at a slant
mouth = [(58, 60), (66, 58), (72, 66), (64, 68)]
P(d, mouth, (40, 26, 18, 255), 1.0)
iron = [(54, 30), (66, 26), (70, 62), (62, 64)]
P(d, iron, STEEL)
d.line(sc([(57, 31), (64, 62)]), fill=STEELL, width=int(1.4 * S))
d.line(sc([(55, 34), (66, 30)]), fill=STEELL, width=max(1, int(0.8 * S)))
wedge = [(68, 34), (76, 32), (74, 60), (70, 62)]
P(d, wedge, WL)
# the knob of leviathan bone pegged at the nose
d.ellipse(sc([(88, 38), (106, 54)]), fill=OL)
d.ellipse(sc([(89.5, 39.5), (104.5, 52.5)]), fill=BONE)
d.ellipse(sc([(92, 41), (98, 46)]), fill=(252, 248, 236, 255))
d.arc(sc([(90, 42), (104, 54)]), 20, 160, fill=BONED, width=int(1.2 * S))
# the curl of bushi shaving out of the mouth: a broad thin ribbon rising and rolling back on itself
spine = []
for k in range(70):
    t = k / 69.0
    if t < 0.35:                                                            # up out of the mouth
        u = t / 0.35; spine.append((60 - 10 * u, 58 - 18 * u))
    else:                                                                   # and rolling over in a loose spiral
        u = (t - 0.35) / 0.65; a = math.pi * 0.1 + u * math.pi * 1.7; r = 14 * (1 - 0.55 * u)
        spine.append((36 + math.cos(a) * r, 40 - math.sin(a) * r * 0.9))
fl = new(); fd = ImageDraw.Draw(fl)
top, bot = [], []
for i in range(len(spine)):
    x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
    an = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(an), math.cos(an)
    w = (10 - 5 * i / len(spine)) / 2 * (1 + 0.12 * math.sin(i * 0.9))
    top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
for i in range(len(spine) - 1):
    shade = 0.75 + 0.25 * math.sin(i * 0.35)
    fd.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=(int(240 * shade), int(170 * shade), int(140 * shade), 200))
fd.line(sc(top), fill=(140, 66, 52, 230), width=max(1, int(0.9 * S)), joint='curve')
fd.line(sc(bot), fill=(140, 66, 52, 230), width=max(1, int(0.9 * S)), joint='curve')
for i in range(4, len(spine) - 2, 5):                                     # the fine ridges across it
    fd.line(sc([top[i], bot[i]]), fill=(255, 220, 200, 120), width=max(1, int(0.6 * S)))
im.alpha_composite(fl)
out = im.resize((128, 128), Image.LANCZOS)
out.save(os.path.join(T, 'Cooking', 'BushiPlane.png'))
print('ok')
