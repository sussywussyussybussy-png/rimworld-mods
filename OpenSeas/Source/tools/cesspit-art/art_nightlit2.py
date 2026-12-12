# Round 48 of the perfect cesspit: night versions for two more layers that had nothing change at night, composited
# over the day art as art_nightlit.py does:
#   TarCopper (the ropewalk): a fire lit in the brick under the copper, the tar gone soft and shining;
#   StormCone (the weather station): the night storm signal. At night the black cone comes down and three lanterns go
#   up the mast in its place, hung in the same shape, point down.
#   python art_nightlit2.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]

def halo(size, cx, cy, r, col, alpha):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse((cx - r, cy - r, cx + r, cy + r), fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(r / 3))

def lit(name, out_name, glows, prep=None, extra=None):
    base = Image.open(os.path.join(D, name + '.png')).convert('RGBA')
    if prep: base = prep(base)
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    for (cx, cy, r, col, a) in glows: out.alpha_composite(halo(base.size, cx, cy, r, col, a))
    out.alpha_composite(base)
    if extra: extra(ImageDraw.Draw(out), out)
    out.save(os.path.join(D, out_name + '.png'))

def copper_fire(d, im):
    d.rounded_rectangle((52, 98, 76, 120), 6, fill=(255, 140, 40, 255))          # the fire door, glowing
    d.ellipse((56, 104, 72, 120), fill=(255, 210, 90, 255)); d.ellipse((60, 110, 68, 120), fill=(255, 250, 210, 255))
    d.ellipse((34, 44, 58, 52), fill=(120, 96, 70, 200)); d.ellipse((70, 46, 90, 52), fill=(110, 90, 66, 180))   # the tar, soft and shining

def no_cone(im):
    px = im.load()
    w, h = im.size
    mast = None
    for x in range(w):                                    # the mast's own colour, from below the cone
        r, g, b, a = px[x, 100]
        if a > 200 and r > 200 and g > 200 and b > 200: mast = (r, g, b, a); break
    xs = [x for x in range(w) if px[x, 100][3] > 200 and px[x, 100][0] > 200]
    for y in range(30, 80):
        for x in range(36, 92):
            r, g, b, a = px[x, y]
            if a > 0 and r < 70 and g < 70 and b < 70: px[x, y] = (0, 0, 0, 0)
    if mast and xs:
        for y in range(30, 80):
            for x in range(min(xs), max(xs) + 1): px[x, y] = mast
    return im

LAMPS = ((46, 36), (82, 36), (64, 70))
def lanterns(d, im):
    for (x, y) in LAMPS:
        d.line((x, y - 9, x, y - 5), fill=(40, 40, 44, 255), width=2)
        d.rounded_rectangle((x - 6, y - 6, x + 6, y + 8), 3, fill=(60, 30, 30, 255))
        d.ellipse((x - 4, y - 3, x + 4, y + 6), fill=(255, 70, 50, 255)); d.ellipse((x - 2, y, x + 2, y + 4), fill=(255, 200, 160, 255))
    d.line((46, 30, 82, 30), fill=(230, 230, 230, 255), width=2)                    # the yard they hang from

lit('TarCopper', 'TarCopperLit', [(64, 104, 20, (255, 140, 50), 150)], None, copper_fire)
lit('StormCone', 'StormConeLit', [(x, y, 13, (255, 90, 60), 140) for (x, y) in LAMPS], no_cone, lanterns)
print('ok')
