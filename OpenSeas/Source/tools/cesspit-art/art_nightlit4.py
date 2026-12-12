# Round 64 of the perfect cesspit: the barber's night. At dusk the pole lights up inside its glass and turns, though
# the motor is rusted solid: the stripes brighter, the case glowing, a light at its cap.
#   python art_nightlit4.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance

D = sys.argv[1]

def halo(size, box, col, alpha, blur):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    ImageDraw.Draw(g).rounded_rectangle(box, 10, fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(blur))

base = Image.open(os.path.join(D, 'BarberPole.png')).convert('RGBA')
px = base.load()
w, h = base.size
for y in range(h):
    for x in range(w):
        r, g, b, a = px[x, y]
        if a == 0: continue
        if r > 150 and g < 90 and b < 90: px[x, y] = (255, 70, 60, a)                       # the red, lit from behind
        elif r > 200 and g > 200 and b > 200: px[x, y] = (255, 252, 240, a)                  # the white, glowing
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(halo(base.size, (40, 10, 88, 118), (255, 230, 200), 120, 10))
out.alpha_composite(base)
d = ImageDraw.Draw(out)
d.ellipse((58, 4, 70, 12), fill=(255, 250, 210, 255))                                           # the lamp in the cap
d.line((56, 20, 56, 110), fill=(255, 255, 255, 150), width=2)                                   # the shine on the glass
out.save(os.path.join(D, 'BarberPoleLit.png'))
print('ok')
