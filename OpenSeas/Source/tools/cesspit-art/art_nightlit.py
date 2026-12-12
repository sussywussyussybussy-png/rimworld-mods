# Round 34 of the perfect cesspit: night versions of a piece in each of seven layers that had nothing change at night,
# each composited over the day piece's own art (so the two always match): a soft halo behind, and the light itself.
#   NurseryFire (nursery), HangingMirrorball (rink), ReadingDesk (library), ExhibitLamp (aquarium), SodaFountain
#   (ice-cream parlour), TarPot (boatyard), FlashStand (photographer's studio).
#   python art_nightlit.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]

def halo(size, cx, cy, r, col, alpha):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(g)
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(r / 3))

def lit(name, glows, extra=None):
    base = Image.open(os.path.join(D, name + '.png')).convert('RGBA')
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    for (cx, cy, r, col, a) in glows: out.alpha_composite(halo(base.size, cx, cy, r, col, a))
    out.alpha_composite(base)
    if extra: extra(ImageDraw.Draw(out), out)
    out.save(os.path.join(D, name + 'Lit.png'))

def fire(d, im):
    for (x, y, w, h, c) in ((52, 62, 32, 26, (255, 150, 40, 230)), (58, 56, 20, 26, (255, 210, 80, 240)), (63, 62, 10, 16, (255, 250, 200, 255))):
        d.ellipse((x, y, x + w, y + h), fill=c)

def sparkle(d, im):
    rnd = random.Random(7)
    cols = [(255, 120, 200, 220), (120, 220, 255, 220), (255, 240, 140, 220), (160, 255, 160, 220), (255, 255, 255, 240)]
    for i in range(40):
        x, y = rnd.randint(4, 124), rnd.randint(4, 124)
        if (x - 64) ** 2 + (y - 64) ** 2 < 42 ** 2: continue
        c = cols[i % len(cols)]; s = rnd.choice((2, 3, 3, 4))
        d.ellipse((x - s, y - s, x + s, y + s), fill=c)
    for (x, y) in ((50, 44), (72, 58), (60, 80), (84, 40), (44, 70)):
        d.rectangle((x, y, x + 5, y + 5), fill=(255, 255, 255, 255))

def lamp_pool(d, im):
    d.ellipse((70, 62, 116, 74), fill=(255, 240, 170, 90))
    d.ellipse((89, 31, 103, 37), fill=(255, 250, 210, 255))

def shade(d, im):
    d.polygon([(52, 22), (76, 22), (84, 48), (44, 48)], fill=(255, 236, 170, 120))
    d.ellipse((54, 40, 74, 52), fill=(255, 250, 220, 255))

def bottles(d, im):
    for x in (36, 48, 60, 72, 84):
        d.rectangle((x - 2, 22, x + 4, 40), fill=(255, 255, 230, 70))

def brazier(d, im):
    for (x, y, w, h, c) in ((44, 92, 40, 14, (255, 140, 40, 230)), (52, 86, 24, 14, (255, 200, 80, 240)), (58, 90, 12, 8, (255, 250, 200, 255))):
        d.ellipse((x, y, x + w, y + h), fill=c)

def flash(d, im):
    cx, cy = 64, 18
    for a in range(0, 360, 30):
        r = 16 if a % 60 == 0 else 10
        d.line((cx, cy, cx + r * math.cos(math.radians(a)), cy + r * math.sin(math.radians(a))), fill=(255, 255, 235, 230), width=2)
    d.ellipse((cx - 9, cy - 6, cx + 9, cy + 6), fill=(255, 255, 255, 255))

lit('NurseryFire', [(68, 76, 36, (255, 150, 60), 130)], fire)
lit('HangingMirrorball', [(64, 64, 44, (200, 160, 255), 90)], sparkle)
lit('ReadingDesk', [(94, 50, 26, (255, 236, 150), 130)], lamp_pool)
lit('ExhibitLamp', [(64, 42, 34, (255, 230, 160), 140)], shade)
lit('SodaFountain', [(64, 34, 30, (200, 240, 255), 110)], bottles)
lit('TarPot', [(64, 96, 26, (255, 140, 50), 140)], brazier)
lit('FlashStand', [(64, 24, 22, (255, 255, 240), 170)], flash)
print('ok')
