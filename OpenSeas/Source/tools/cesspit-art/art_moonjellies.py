# Round 349 of the perfect cesspit: moon jellies sunk out of the bloom (Graphic_Random, 128x128).
#   MoonJellies/MoonJellies{A,B,C}.png  two to four moon jellyfish lying flat on the silt where the current drops them:
#   clear bells gone milky, the four pink rings showing through, the margin frilled; one or two slack and torn.
#   python art_moonjellies.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4


def jelly(base, x, y, r, rot, slack=0.0, seed=0):
    rnd = random.Random(seed)
    W = 128 * S
    lay = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    pts = []
    for i in range(72):
        a = i / 72 * 2 * math.pi
        rr = r * (1 + 0.022 * math.sin(a * 22 + seed) + slack * 0.25 * math.sin(a * 2 + rot) + rnd.uniform(-0.02, 0.02))
        pts.append(((x + rr * math.cos(a)) * S, (y + rr * 0.92 * math.sin(a)) * S))
    d.polygon([(px + 1.5 * S, py + 2 * S) for px, py in pts], fill=(0, 0, 0, 40))                  # its shadow on the silt
    d.polygon(pts, fill=(214, 228, 240, 105), outline=(240, 246, 250, 200))
    d.line(pts + [pts[0]], fill=(250, 252, 255, 230), width=int(1.4 * S))
    # the bell's inner glow, milkier to the middle
    d.ellipse([((x - r * 0.62) * S), ((y - r * 0.57) * S), ((x + r * 0.62) * S), ((y + r * 0.57) * S)], fill=(232, 240, 248, 70))
    # the four pink rings
    for k in range(4):
        a = rot + k * math.pi / 2
        cx, cy = x + math.cos(a) * r * 0.34, y + math.sin(a) * r * 0.32
        rr = r * 0.2
        d.arc([((cx - rr) * S), ((cy - rr) * S), ((cx + rr) * S), ((cy + rr) * S)], math.degrees(a) + 40, math.degrees(a) + 320,
              fill=(226, 132, 176, 235), width=int(2.2 * S))
    # radial canals, faint
    for k in range(8):
        a = rot + k * math.pi / 4 + math.pi / 8
        d.line([((x + math.cos(a) * r * 0.2) * S, (y + math.sin(a) * r * 0.2) * S), ((x + math.cos(a) * r * 0.9) * S, (y + math.sin(a) * r * 0.85) * S)],
               fill=(200, 214, 230, 120), width=S)
    if slack > 0.5:                                    # torn: a bite out of the margin
        a = rot + 2.4
        bx, by = x + math.cos(a) * r, y + math.sin(a) * r * 0.92
        d.ellipse([((bx - r * 0.3) * S), ((by - r * 0.3) * S), ((bx + r * 0.3) * S), ((by + r * 0.3) * S)], fill=(0, 0, 0, 0))
    lay = lay.filter(ImageFilter.GaussianBlur(0.6 * S))
    base.alpha_composite(lay)


def make(name, spec):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    for i, (x, y, r, slack) in enumerate(spec):
        jelly(im, x, y, r, random.Random(i * 7 + len(name)).uniform(0, 6.3), slack, seed=i * 13 + ord(name[-1]))
    out = im.resize((128, 128), Image.LANCZOS)
    os.makedirs(os.path.join(ROOT, 'MoonJellies'), exist_ok=True)
    out.save(os.path.join(ROOT, 'MoonJellies', name + '.png'))


make('MoonJelliesA', [(44, 50, 20, 0.1), (84, 76, 17, 0.3), (60, 96, 10, 0.0)])
make('MoonJelliesB', [(64, 62, 26, 0.7)])
make('MoonJelliesC', [(38, 40, 12, 0.2), (74, 46, 14, 0.0), (52, 80, 16, 0.6), (92, 88, 11, 0.1)])
print('ok')
