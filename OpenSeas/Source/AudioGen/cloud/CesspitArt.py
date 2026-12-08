# Art for the cesspit (Source/Cesspit*.cs), made in a cloud session with Pillow. Run from the mod's root:
#   python3 Source/AudioGen/cloud/CesspitArt.py            (everything)
#   python3 Source/AudioGen/cloud/CesspitArt.py world      (one piece, by its function's name)
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter

OUT = 'Textures/OpenSeas/Cesspit/'

def spiral(size, arms, turns, colours, width, fade=True):
    # a whirlpool seen from above: arms of foam curling in to a dark eye
    im = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = size / 2.0
    for a in range(arms):
        base = a * 2 * math.pi / arms
        pts = []
        steps = 220
        for k in range(steps):
            t = k / float(steps - 1)
            r = c * 0.95 * (1 - t) + c * 0.06
            ang = base + t * turns * 2 * math.pi
            pts.append((c + r * math.cos(ang), c + r * math.sin(ang), t))
        for k in range(len(pts) - 1):
            x0, y0, t = pts[k]; x1, y1, _ = pts[k + 1]
            col = colours[min(len(colours) - 1, int(t * len(colours)))]
            alpha = int(255 * (0.25 + 0.75 * t)) if fade else 255
            wd = max(1, int(width * (0.4 + 0.8 * t)))
            d.line([(x0, y0), (x1, y1)], fill=col + (alpha,), width=wd)
    return im

def world():
    # the overlay on the cesspit's tile: a soft ring of clear green-blue water, white foam arms, a dark centre
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for r in range(120, 0, -2):
        t = r / 120.0
        col = (int(90 + 80 * t), int(230 - 40 * t), int(210 - 10 * t), int(170 * (1 - t) ** 0.5))
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=col)
    sp = spiral(S, 4, 1.3, [(170, 250, 235), (220, 255, 250), (255, 255, 255)], 7)
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    for r in range(22, 0, -1):
        t = r / 22.0
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=(int(10 + 30 * t), int(40 + 60 * t), int(50 + 60 * t), 255))
    im = im.filter(ImageFilter.GaussianBlur(0.8))
    im.save(OUT + 'World.png')

def world_icon():
    # the icon when the world map is zoomed out: the whirlpool on a round tile of crystal water, outlined
    S = 64
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([2, 2, 61, 61], fill=(18, 60, 70, 255))
    d.ellipse([5, 5, 58, 58], fill=(110, 225, 205, 255))
    sp = spiral(S, 3, 1.2, [(200, 255, 245), (255, 255, 255)], 3, fade=False)
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    d.ellipse([27, 27, 37, 37], fill=(14, 40, 50, 255))
    im.save(OUT + 'WorldIcon.png')

def dive_button(down):
    # the dive and surface buttons: a little whirlpool in clear green water, a white arrow through it
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for r in range(112, 0, -2):
        t = r / 112.0
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], fill=(int(40 + 60 * t), int(150 + 70 * t), int(150 + 50 * t), 255))
    im.alpha_composite(spiral(S, 3, 1.2, [(150, 240, 225), (210, 255, 248), (255, 255, 255)], 6))
    ring = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(ring).ellipse([16, 16, 240, 240], outline=(20, 60, 70, 255), width=8)
    im.alpha_composite(ring)
    a = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    ad = ImageDraw.Draw(a)
    tip, tail = (196, 60) if down else (60, 196)
    sgn = 1 if down else -1
    ad.rectangle([116, min(tip, tail) + (0 if down else 46), 140, max(tip, tail) - (46 if down else 0)], fill=(255, 255, 255, 255))
    ad.polygon([(128, tip), (128 - 50, tip - sgn * 58), (128 + 50, tip - sgn * 58)], fill=(255, 255, 255, 255))
    shadow = a.filter(ImageFilter.GaussianBlur(5))
    sh = Image.new('RGBA', (S, S), (10, 30, 40, 0)); sh.putalpha(shadow.split()[3].point(lambda v: int(v * 0.7)))
    im.alpha_composite(sh, (4, 6)); im.alpha_composite(a)
    im.resize((128, 128), Image.LANCZOS).save(OUT + ('DiveDown.png' if down else 'DiveUp.png'))

def dive_down(): dive_button(True)
def dive_up(): dive_button(False)

if __name__ == '__main__':
    names = sys.argv[1:] or [n for n in ('world', 'world_icon', 'dive_down', 'dive_up')]
    for n in names: globals()[n]()
