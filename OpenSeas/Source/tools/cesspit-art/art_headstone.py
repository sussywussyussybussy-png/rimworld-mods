# Round 153 of the perfect cesspit: Headstone.png, a churchyard headstone seen from a little to the front: a grey
# slate with a rounded top, leaning a little, lichen on its shoulder, the lettering cut in lines too worn to read, a
# jam jar of flowers at its foot. 128x128, in the cesspit features' flat style.
# (Round 154) also HeadstoneCandle.png, its night twin: the flowers out of the jar and a night-light burning in it,
# its glow up the face of the slate.
#   python art_headstone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
def draw(candle):
    im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse((30, 98, 98, 116), fill=(70, 80, 60, 120))                                    # its shadow, the grass mound
    stone = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
    s = ImageDraw.Draw(stone)
    s.rectangle((40, 40, 88, 104), fill=(150, 152, 150, 255), outline=OUT, width=3)
    s.pieslice((40, 16, 88, 64), 180, 360, fill=(150, 152, 150, 255), outline=OUT, width=3)
    s.rectangle((43, 38, 85, 44), fill=(150, 152, 150, 255))
    for y in (50, 60, 68, 76, 84):
        w = 16 if y == 50 else 12 if y in (60, 84) else 18
        s.line((64 - w, y, 64 + w, y), fill=(110, 112, 112, 255), width=2)
    s.ellipse((44, 24, 60, 38), fill=(170, 176, 110, 255))                                   # lichen
    s.ellipse((52, 20, 64, 30), fill=(190, 186, 120, 255))
    stone = stone.rotate(-5, resample=Image.NEAREST, center=(64, 104))
    im.alpha_composite(stone)
    d = ImageDraw.Draw(im)
    if candle:
        px = im.load()
        for y in range(128):
            for x in range(128):
                r, g, b, al = px[x, y]
                if al == 0: continue
                k = max(0.0, 1.0 - math.hypot(x - 83, (y - 104) * 1.2) / 60.0)
                f = 0.5 + 0.7 * k
                px[x, y] = (min(255, int(r * f + 50 * k)), min(255, int(g * f + 30 * k)), min(255, int(b * f * 0.85)), al)
        d.rectangle((78, 98, 88, 112), fill=(250, 220, 150, 230), outline=OUT)               # the jar, lit
        d.rectangle((81, 104, 85, 110), fill=(250, 250, 240, 255))                           # the night-light
        d.polygon([(82, 104), (83, 97), (84, 104)], fill=(255, 190, 70, 255))                # its flame
        return im
    d.rectangle((78, 98, 88, 112), fill=(200, 220, 225, 200), outline=OUT)                   # the jam jar
    for (fx, fy, c) in ((80, 92, (220, 80, 90, 255)), (86, 90, (240, 220, 90, 255)), (83, 88, (240, 240, 240, 255))):
        d.line((fx, fy + 3, 83, 100), fill=(70, 110, 60, 255), width=1)
        d.ellipse((fx - 3, fy - 3, fx + 3, fy + 3), fill=c, outline=OUT)
    return im

draw(False).save(os.path.join(D, 'Headstone.png'))
draw(True).save(os.path.join(D, 'HeadstoneCandle.png'))
print('ok')
