# Night versions of furniture for the day/night transformations (round 2 of the perfect cesspit, PitNightShift.cs):
# the lights come on. Each is drawn from its day texture with the lights lit, or redrawn where the thing itself changes.
#   python art_night.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter
D = sys.argv[1]
WARM = (255, 214, 120); HOT = (255, 244, 200); FIRE = (255, 140, 40); PALE = (220, 240, 255)

def load(n): return Image.open(os.path.join(D, n + '.png')).convert('RGBA')

def glow(im, spots, col, blur):
    """spots: list of (x, y, r). A soft halo under, then bright cores."""
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(g)
    for x, y, r in spots: d.ellipse([x - r * 2.6, y - r * 2.6, x + r * 2.6, y + r * 2.6], fill=col + (120,))
    g = g.filter(ImageFilter.GaussianBlur(blur))
    out = Image.alpha_composite(im, g); d = ImageDraw.Draw(out)
    for x, y, r in spots:
        d.ellipse([x - r, y - r, x + r, y + r], fill=col + (255,), outline=(60, 40, 20, 255))
        d.ellipse([x - r * 0.45, y - r * 0.45, x + r * 0.45, y + r * 0.45], fill=HOT + (255,))
    return out

def relight(im, test, lit, blur, halo):
    """every pixel where test(r,g,b) is lit up, and a halo round them"""
    px = im.load(); w, h = im.size; mask = Image.new('L', im.size, 0); m = mask.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a > 0 and test(r, g, b): px[x, y] = lit + (255,); m[x, y] = 255
    hal = Image.new('RGBA', im.size, lit + (0,)); hal.putalpha(mask.filter(ImageFilter.GaussianBlur(blur)).point(lambda v: min(255, int(v * halo))))
    under = Image.alpha_composite(Image.new('RGBA', im.size, (0, 0, 0, 0)), hal)
    return Image.alpha_composite(under, Image.alpha_composite(im, Image.new('RGBA', im.size, (0, 0, 0, 0))))

def save(im, n): im.save(os.path.join(D, n + '.png')); print('saved', n)

# the big wheel: bulbs all round the rim and along the spokes
import math
im = load('BigWheel'); cx, cy = 64, 50
spots = [(cx + 46 * math.sin(a * math.pi / 12), cy - 46 * math.cos(a * math.pi / 12), 2.6) for a in range(24)]
spots += [(cx + 24 * math.sin(a * math.pi / 4 + 0.39), cy - 24 * math.cos(a * math.pi / 4 + 0.39), 2.0) for a in range(8)]
save(glow(im, spots, WARM, 4), 'BigWheelLit')
# the prize stall: a string of bulbs along the awning, and the prizes lit
im = load('PrizeStall'); save(glow(im, [(x, 40, 2.6) for x in range(10, 122, 9)], WARM, 4), 'PrizeStallLit')
# the showman's wagon: the windows lit, a lantern by the door
im = load('ShowmansWagon')
im = relight(im, lambda r, g, b: r > 200 and g > 190 and b < 170, (255, 196, 90), 6, 1.6)
save(glow(im, [(70, 60, 2.4)], WARM, 4), 'ShowmansWagonLit')
# the lighthouse lantern pane: the great lamp behind it lit
im = load('LanternPane'); im = relight(im, lambda r, g, b: r > 200 and g > 200 and b > 150, (255, 250, 220), 14, 2.2)
save(glow(im, [(64, 64, 6)], HOT, 10), 'LanternPaneLit')
# the music stand: a little brass lamp clipped to the top, lit over the music
im = load('MusicStand'); d = ImageDraw.Draw(im); d.rectangle([60, 2, 68, 8], fill=(200, 164, 76, 255), outline=(40, 30, 20, 255))
save(glow(im, [(64, 10, 2.6)], WARM, 5), 'MusicStandLit')
# the iron lamppost: the gas mantle lit
im = load('IronLamppost'); im = relight(im, lambda r, g, b: r > 200 and g > 170 and b < 190, HOT, 8, 1.8)
save(glow(im, [(64, 14, 3.4)], WARM, 8), 'IronLamppostLit')
# the motor car: its headlamps on, its tail lights red
im = load('MotorCar'); im = glow(im, [(33, 8, 3.2), (95, 8, 3.2)], HOT, 5)
save(glow(im, [(30, 122, 2), (98, 122, 2)], (230, 60, 50), 3), 'MotorCarLit')
# the narrowboat: lamplight in the cabin portholes, a lamp on the stern
im = load('Narrowboat'); spots = [(5, y, 1.8) for y in range(40, 150, 18)] + [(43, y, 1.8) for y in range(40, 150, 18)]
save(glow(im, spots + [(24, 214, 2.4)], WARM, 3), 'NarrowboatLit')
# the hearth: a fire in the grate
im = load('HouseHearth'); im = glow(im, [(56, 100, 4), (72, 102, 3.5), (64, 96, 4.5)], FIRE, 8)
d = ImageDraw.Draw(im)
for x, top in [(50, 80), (58, 74), (66, 78), (74, 84)]: d.polygon([(x - 5, 106), (x, top), (x + 5, 106)], fill=(255, 170, 50, 255), outline=(150, 60, 20, 255))
for x, top in [(56, 88), (68, 90)]: d.polygon([(x - 3, 106), (x, top), (x + 3, 106)], fill=(255, 236, 150, 255))
save(im, 'HouseHearthLit')
# the great egg: lit from inside, the shape in it plain
im = load('GreatEgg'); px = im.load()
for y in range(im.size[1]):
    for x in range(im.size[0]):
        r, g, b, a = px[x, y]
        if 0 < a < 200 and r > g + 15 and ((x - 64) / 34.0) ** 2 + ((y - 74) / 34.0) ** 2 < 1: px[x, y] = (96, 116, 80, 235)          # the shape inside, dark against the light
        elif a == 255 and r > 225 and g > 215: px[x, y] = (255, 250, 214, 255)   # the shell, lit through
g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse([14, 14, 114, 118], fill=(240, 250, 200, 150))
save(Image.alpha_composite(g.filter(ImageFilter.GaussianBlur(10)), im), 'GreatEggGlow')
# the sunk dinghy: a storm lantern standing in it, lit
im = load('SunkDinghy'); d = ImageDraw.Draw(im); d.rectangle([62, 128, 78, 152], fill=(60, 60, 64, 255), outline=(20, 20, 24, 255), width=2)
save(glow(im, [(70, 140, 5)], WARM, 8), 'SunkDinghyLantern')

# redrawn: the tea room shutter rolled up and the counter lit; the horrors curtain drawn back; the coat pegs empty
from furniture_base import *
c = C()
c.r(2, 10, 126, 126, (60, 50, 44, 255), rad=2); c.r(6, 14, 122, 24, (200, 190, 160, 255), w=1.5)        # the rolled shutter
c.r(8, 26, 120, 84, (120, 84, 52, 255), w=1.5)                                                           # the room behind, lamplit
for x in range(14, 116, 12): c.e(x, 34, x + 8, 42, (240, 240, 236, 255), w=1); c.e(x, 50, x + 8, 58, (240, 240, 236, 255), w=1)
c.r(48, 60, 80, 84, (200, 164, 76, 255), rad=4); c.l([(64, 60), (64, 52)], (200, 164, 76, 255), 3); c.r(80, 70, 88, 74, (200, 164, 76, 255))  # the urn
c.r(4, 84, 124, 104, (176, 140, 96, 255), w=1.5)                                                        # the counter
for x in range(16, 116, 20): c.e(x, 88, x + 10, 98, (236, 236, 230, 255), w=1); c.e(x + 2, 90, x + 8, 96, (150, 100, 60, 255), w=0)
c.save('TeaShutterOpen')
im = glow(load('TeaShutterOpen'), [(64, 30, 3)], WARM, 8); save(im, 'TeaShutterOpen')

c = C()
c.r(0, 3, 128, 12, (200, 164, 76, 255))
c.r(18, 12, 110, 124, (14, 12, 16, 255))
c.e(46, 54, 52, 58, (230, 226, 210, 255), w=0); c.e(62, 54, 68, 58, (230, 226, 210, 255), w=0)           # eyes in the dark
for side in (0, 1):
    x0 = 1 if side == 0 else 98
    c.p([(x0, 12), (x0 + 29, 12), (x0 + 22 if side == 0 else x0 + 7, 70), (x0 + 29, 124), (x0, 124)] if side == 0 else [(x0, 12), (x0 + 29, 12), (x0 + 29, 124), (x0, 124), (x0 + 7, 70)], (140, 24, 34, 255))
    for k in range(4): c.l([(x0 + 4 + k * 7, 14), (x0 + 4 + k * 7, 122)], (100, 16, 24, 255), 1.5)
    c.l([(x0 + (20 if side == 0 else 9), 66), (x0 + (20 if side == 0 else 9), 76)], (200, 164, 76, 255), 3)   # tie-backs
c.save('HorrorsCurtainOpen')

c = C()
c.r(4, 16, 124, 30, (168, 120, 74, 255), rad=2)
for i, x in enumerate(range(14, 120, 22)):
    c.e(x - 3, 20, x + 3, 26, (60, 60, 66, 255), w=1); c.l([(x, 26), (x, 32)], (60, 60, 66, 255), 2)
c.p([(90, 96), (118, 92), (120, 100), (92, 104)], (170, 52, 48, 255), w=1)                              # a scarf, dropped
c.save('CoatPegsEmpty')
print('ok')
