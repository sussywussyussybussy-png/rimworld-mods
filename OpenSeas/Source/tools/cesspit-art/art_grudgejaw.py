# Bar backlog 296, the grudge trophy: Textures/OpenSeas/Cooking/GrudgeJaw.png, 128x128, drawn at 4x and brought down.
# The jaw of a legendary fish that held a grudge, mounted open on a dark wooden shield-plaque, its teeth in two rows,
# a brass plate under it (the name is in the inspect text, not drawn).
#   python art_grudgejaw.py "<OpenSeas>/Textures/OpenSeas/Cooking"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter
D = sys.argv[1]
S = 4
N = 128 * S
OL = (40, 28, 22, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
sh = Image.new('RGBA', (N, N), (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(22, 98), (106, 118)]), fill=(0, 0, 0, 90))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
d = ImageDraw.Draw(im)
# the shield-plaque
shield = [(24, 16), (104, 16), (106, 60), (96, 88), (64, 108), (32, 88), (22, 60)]
d.polygon(sc(shield), fill=(92, 58, 36, 255), outline=OL, width=int(1.4 * S))
inner = [(30, 22), (98, 22), (99, 59), (91, 83), (64, 101), (37, 83), (29, 59)]
d.polygon(sc(inner), fill=(116, 76, 46, 255))
rng = random.Random(296)
mask = Image.new('L', (N, N), 0); ImageDraw.Draw(mask).polygon(sc(inner), fill=255)
grain = Image.new('RGBA', (N, N), (0, 0, 0, 0)); gd = ImageDraw.Draw(grain)
for k in range(14):                                     # the grain
    y = 24 + k * 5.6 + rng.uniform(-1, 1)
    pts = [(30 + t * 5, y + math.sin(t * 0.7 + k) * 1.2) for t in range(14)]
    gd.line(sc(pts), fill=(98, 62, 38, 255), width=int(0.8 * S))
gm = Image.new('RGBA', (N, N), (0, 0, 0, 0)); gm.paste(grain, (0, 0), mask)
im.alpha_composite(gm)
# the jaw, open: two arcs of bone, upper and lower, teeth pointing in
jaw = Image.new('RGBA', (N, N), (0, 0, 0, 0)); j = ImageDraw.Draw(jaw)
BONE, BONED = (232, 222, 196, 255), (186, 170, 136, 255)
cx, cy = 64, 52
for up in (True, False):
    sgn = -1 if up else 1
    outer = [(cx + math.cos(a) * 33, cy + sgn * math.sin(a) * (25 if up else 27)) for a in [math.pi * t / 24 for t in range(25)]]
    innr = [(cx + math.cos(a) * 24, cy + sgn * math.sin(a) * (15 if up else 16)) for a in [math.pi * t / 24 for t in range(24, -1, -1)]]
    j.polygon(sc(outer + innr), fill=BONE, outline=OL, width=int(1.2 * S))
    j.line(sc([(cx + math.cos(a) * 28.5, cy + sgn * math.sin(a) * (20 if up else 21.5)) for a in [math.pi * t / 24 for t in range(3, 22)]]), fill=BONED, width=int(1.0 * S))
    for t in range(1, 12):                                # the teeth, long in the middle
        a = math.pi * t / 12
        bx, by = cx + math.cos(a) * 24, cy + sgn * math.sin(a) * (15 if up else 16)
        ln = 5 + 5 * math.sin(a)
        nx, ny = -math.cos(a), -sgn * math.sin(a)
        tx, ty = bx + nx * ln, by + ny * ln
        px, py = -ny * 1.9, nx * 1.9
        j.polygon(sc([(bx + px, by + py), (bx - px, by - py), (tx, ty)]), fill=(248, 244, 228, 255), outline=OL)
throat = Image.new('RGBA', (N, N), (0, 0, 0, 0)); ImageDraw.Draw(throat).ellipse(sc([(cx - 24, cy - 15), (cx + 24, cy + 16)]), fill=(46, 30, 22, 255))
throat.alpha_composite(jaw); jaw = throat; j = ImageDraw.Draw(jaw)
# the hinge knobs
for x in (cx - 34, cx + 34):
    j.ellipse(sc([(x - 4, cy - 4), (x + 4, cy + 4)]), fill=BONED, outline=OL, width=int(1.0 * S))
jsh = Image.new('RGBA', (N, N), (0, 0, 0, 0)); jsh.paste((30, 18, 10, 120), (0, 0), jaw.split()[3])
jsh = jsh.filter(ImageFilter.GaussianBlur(1.6 * S))
im.alpha_composite(jsh, (S * 2, S * 3))
im.alpha_composite(jaw)
d = ImageDraw.Draw(im)
# the brass plate
d.rounded_rectangle(sc([(44, 84), (84, 94)]), radius=2 * S, fill=(214, 172, 82, 255), outline=OL, width=int(1.0 * S))
for k in range(3): d.line(sc([(49 + k * 10, 89), (55 + k * 10, 89)]), fill=(150, 112, 50, 255), width=int(0.8 * S))
for x in (46.5, 81.5): d.ellipse(sc([(x - 1, 88), (x + 1, 90)]), fill=(120, 90, 40, 255))
im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, 'GrudgeJaw.png'))
print('ok')
