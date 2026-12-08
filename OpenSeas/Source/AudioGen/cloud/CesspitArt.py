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

def hole():
    # the hole in the middle of every layer, from above: a ring of pale glassy stones round dark water that spirals down
    S = 320
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = S / 2.0
    for r in range(150, 0, -2):              # a soft halo of disturbed silt
        t = r / 150.0
        a = int(120 * (1 - t) ** 0.7) if t > 0.62 else 0
        if a: d.ellipse([c - r, c - r, c + r, c + r], fill=(70, 96, 104, a))
    for r in range(94, 0, -1):               # the water going down, darker to the middle
        t = r / 94.0
        d.ellipse([c - r, c - r, c + r, c + r], fill=(int(6 + 40 * t), int(18 + 70 * t), int(30 + 80 * t), 255))
    sp = spiral(188, 3, 1.6, [(60, 140, 150), (110, 200, 200), (170, 240, 235)], 4)
    im.alpha_composite(sp, (int(c - 94), int(c - 94)))
    rnd = random.Random(524)
    stones = 30
    for k in range(stones):                  # the ring of clear stones
        ang = k * 2 * math.pi / stones + rnd.uniform(-0.05, 0.05)
        rr = rnd.uniform(98, 112)
        x, y = c + rr * math.cos(ang), c + rr * math.sin(ang)
        w = rnd.uniform(10, 17)
        base = (rnd.randint(150, 190), rnd.randint(215, 240), rnd.randint(215, 235))
        d.ellipse([x - w + 2, y - w * 0.8 + 4, x + w + 2, y + w * 0.8 + 4], fill=(20, 40, 50, 150))
        d.ellipse([x - w, y - w * 0.8, x + w, y + w * 0.8], fill=base + (255,), outline=(70, 120, 130, 255), width=2)
        d.ellipse([x - w * 0.45, y - w * 0.55, x, y - w * 0.1], fill=(240, 255, 252, 220))
    im = im.resize((256, 256), Image.LANCZOS)
    im.save(OUT + 'Hole.png')

if __name__ == '__main__':
    names = sys.argv[1:] or [n for n in ('world', 'world_icon', 'dive_down', 'dive_up', 'hole')]
    for n in names: globals()[n]()
