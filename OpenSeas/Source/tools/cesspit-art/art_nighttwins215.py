# Round 215 of the perfect cesspit: night twins for the ropewalk's stakes and the mill's sack hoist, drawn over their
# day art (run art_batchD.py first). 128x128.
#   RopeStakeLit.png  a lantern hung from the stake head's crossbar, the yarns catching it.
#   SackHoistLit.png  light coming down the chain through the trap doors from the floor above, onto the hanging sack.
#   python art_nighttwins215.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
WAX = (246, 238, 214, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
IRON = (70, 72, 80, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def base(name, glows):
    day = Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    im.alpha_composite(day)
    return im, ImageDraw.Draw(im)


def candle(d, x, y, h=9):
    d.rectangle(sc([(x - 2.4, y - h), (x + 2.4, y)]), fill=WAX, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 7), (x + 2.8, y - h - 1.6), (x, y - h + 0.6), (x - 2.8, y - h - 1.6)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 4.4), (x + 1.2, y - h - 1.6), (x, y - h), (x - 1.2, y - h - 1.6)]), fill=FLAME2)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lantern(d, x, y, w=12, h=16, hook=6):
    if hook: d.line(sc([(x, y - h / 2 - hook), (x, y - h / 2)]), fill=OL, width=int(1.4 * S))
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))





# the stake: a lantern hung from the right of its crossbar
im, d = base('RopeStake', [(92, 46, 24, 200)])
lantern(d, 94, 46, 11, 15, 7)
d.line(sc([(60, 18), (110, 18)]), fill=(255, 226, 150, 255), width=int(1 * S))
save(im, 'RopeStakeLit')

# the hoist: lamplight from the floor above, down the chain onto the sack and the doors
day = Image.open(os.path.join(D, 'SackHoist.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
im = Image.new('RGBA', day.size, (0, 0, 0, 0))
beam = Image.new('RGBA', day.size, (0, 0, 0, 0))
ImageDraw.Draw(beam).polygon(sc([(52, -4), (76, -4), (96, 112), (32, 112)]), fill=(255, 206, 120, 110))
im.alpha_composite(beam.filter(ImageFilter.GaussianBlur(5 * S)))
im.alpha_composite(day)
lit = Image.new('RGBA', day.size, (0, 0, 0, 0))
ImageDraw.Draw(lit).polygon(sc([(54, -4), (74, -4), (90, 112), (38, 112)]), fill=(255, 214, 140, 70))
lit = lit.filter(ImageFilter.GaussianBlur(4 * S))
masked = Image.new('RGBA', day.size, (0, 0, 0, 0))
masked.paste(lit, (0, 0), day.split()[3])
im.alpha_composite(masked)
d = ImageDraw.Draw(im)
d.line(sc([(40, 110), (60, 109)]), fill=(255, 226, 160, 255), width=int(1.4 * S))
d.line(sc([(68, 109), (88, 110)]), fill=(255, 226, 160, 255), width=int(1.4 * S))
# fade the light in from the top edge, so the texture has no hard line there
fade = Image.linear_gradient('L').resize(im.size)
fade = fade.point(lambda v: min(255, int(v * 4.2)))
r, g, b, a = im.split()
a = Image.composite(a, Image.new('L', im.size, 0), fade)
keep = day.split()[3]
a = Image.composite(day.split()[3].point(lambda v: v), a, keep.point(lambda v: 255 if v > 200 else 0))
im = Image.merge('RGBA', (r, g, b, a))
save(im, 'SackHoistLit')
print('ok')
