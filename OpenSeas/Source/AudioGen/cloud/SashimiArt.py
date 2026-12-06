# Item art for the leviathan sashimi and the Carve button. Made in a cloud session, where PowerShell and
# System.Drawing are not to be had: this does what the .ps1 art scripts do (paint at 4x, save 256 px PNGs), with
# Pillow. Run from the mod's root:  python3 Source/AudioGen/cloud/SashimiArt.py
import math, random
from PIL import Image, ImageDraw, ImageFilter

S = 1024
OUT = 'Textures/OpenSeas/'

def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))

def slice_(d, cx, cy, w, h, ang, flesh, fat, edge, rnd, stripes=5):
    # one slice of raw fish: a leaning slab with fat lines across it and a darker edge
    layer = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    box = [cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2]
    ld.rounded_rectangle([box[0] + 10, box[1] + 22, box[2] + 10, box[3] + 22], radius=h * 0.42, fill=(0, 0, 0, 70))
    ld.rounded_rectangle(box, radius=h * 0.42, fill=edge + (255,))
    ld.rounded_rectangle([box[0] + 9, box[1] + 7, box[2] - 9, box[3] - 13], radius=h * 0.38, fill=flesh + (255,))
    for k in range(stripes):
        x = box[0] + w * (k + 0.8) / (stripes + 0.6) + rnd.uniform(-6, 6)
        ld.line([(x - h * 0.22, box[3] - 16), (x + h * 0.22, box[1] + 10)], fill=fat + (235,), width=int(max(5, w * 0.022)))
    # the wet shine along the top
    ld.rounded_rectangle([box[0] + w * 0.12, box[1] + 12, box[2] - w * 0.12, box[1] + 12 + h * 0.16], radius=h * 0.08, fill=(255, 255, 255, 80))
    layer = layer.rotate(ang, resample=Image.BICUBIC, center=(cx, cy))
    return layer

def leaf(img, col):
    d = ImageDraw.Draw(img)
    pts = []
    for i in range(48):
        a = i / 48 * math.tau
        r = 400 + 36 * math.sin(a * 9) + 60 * math.cos(a) 
        pts.append((S / 2 + math.cos(a) * r, S / 2 + 60 + math.sin(a) * r * 0.62))
    d.polygon(pts, fill=col + (255,))
    dark = lerp(col, (0, 0, 0), 0.3)
    for k in range(-4, 5):
        d.line([(S / 2 + 380, S / 2 + 60), (S / 2 - 330, S / 2 + 60 + k * 52)], fill=dark + (200,), width=5)

def sashimi(name, flesh, fat, edge, leafcol, seed, garnish=None):
    rnd = random.Random(seed)
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    leaf(img, leafcol)
    n = 5
    for i in range(n):
        f = i / (n - 1)
        cx = 250 + f * 520
        cy = 610 - f * 150 + rnd.uniform(-10, 10)
        tone = lerp(flesh, (255, 255, 255), 0.06 * (i % 2))
        img.alpha_composite(slice_(None, cx, cy, 330, 150, 24 + rnd.uniform(-4, 4), tone, fat, edge, rnd))
    d = ImageDraw.Draw(img)
    if garnish:
        for k in range(7):
            x, y = 200 + rnd.uniform(0, 110), 300 + rnd.uniform(0, 110)
            d.ellipse([x, y, x + 46, y + 46], fill=garnish + (255,))
            d.ellipse([x + 9, y + 8, x + 22, y + 20], fill=(255, 255, 255, 120))
    img = img.resize((256, 256), Image.LANCZOS)
    img.save(OUT + 'Sashimi/' + name + '.png')

def carve():
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # a long carving knife over a slab of flesh
    d.rounded_rectangle([170, 520, 860, 800], radius=110, fill=(150, 40, 46, 255))
    d.rounded_rectangle([190, 536, 840, 770], radius=100, fill=(214, 74, 78, 255))
    for k in range(6):
        x = 260 + k * 100
        d.line([(x - 50, 770), (x + 50, 540)], fill=(246, 214, 206, 235), width=16)
    blade = [(140, 380), (760, 150), (880, 150), (300, 470)]
    d.polygon(blade, fill=(226, 232, 238, 255))
    d.line([(140, 380), (760, 150)], fill=(255, 255, 255, 255), width=10)
    d.line([(300, 470), (880, 150)], fill=(150, 160, 172, 255), width=8)
    d.polygon([(740, 130), (930, 60), (960, 130), (860, 190)], fill=(92, 62, 44, 255))
    d.ellipse([850, 96, 880, 126], fill=(200, 170, 120, 255))
    img = img.resize((256, 256), Image.LANCZOS)
    img.save(OUT + 'Carcass/Carve.png')

sashimi('Whale',   (176, 34, 44),   (238, 196, 190), (110, 18, 30),   (58, 120, 62), 11)
sashimi('Feeder',  (122, 44, 86),   (226, 200, 214), (64, 22, 50),    (52, 104, 70), 12, garnish=(240, 120, 40))
sashimi('Driller', (196, 176, 132), (236, 226, 196), (92, 122, 104),  (60, 112, 58), 13)
sashimi('Envoy',   (232, 238, 246), (255, 255, 255), (196, 60, 66),   (54, 116, 74), 14, garnish=(214, 40, 48))
sashimi('Crab',    (246, 240, 232), (236, 120, 70),  (214, 84, 46),   (62, 118, 60), 15)
sashimi('God',     (238, 206, 122), (255, 244, 204), (150, 104, 40),  (48, 96, 78),  16, garnish=(250, 230, 150))
sashimi('Gull',    (206, 150, 140), (240, 220, 210), (120, 70, 70),   (66, 116, 58), 17)
carve()
