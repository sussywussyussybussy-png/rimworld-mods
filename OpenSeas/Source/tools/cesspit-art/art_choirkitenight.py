# Round 95 of the perfect cesspit: the bone choir and the drowned sky at night.
#  - ChoirStallLit: a candle lit on the stall's arm, as for an evening service; nobody seen lighting it.
#  - LostKiteLantern: a paper lantern tied on the kite's string and lit, the way night kites are flown.
#   python art_choirkitenight.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
def glowed(base, glow, blur, k):
    h = glow.filter(ImageFilter.GaussianBlur(blur)); p = h.load()
    for y in range(h.size[1]):
        for x in range(h.size[0]):
            r, g, b, a = p[x, y]; p[x, y] = (r, g, b, min(235, int(a * k)))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0)); out.alpha_composite(h); out.alpha_composite(base); return out
K = (28, 26, 30, 255)
# the candle on the stall's right arm
base = Image.open(os.path.join(D, 'ChoirStall.png')).convert('RGBA')
d = ImageDraw.Draw(base)
cx, top = 111, 34
d.rectangle((cx - 4, top, cx + 4, top + 14), fill=K); d.rectangle((cx - 2, top + 1, cx + 2, top + 13), fill=(246, 240, 222, 255))
d.line((cx, top - 1, cx, top - 3), fill=K, width=1)
d.ellipse((cx - 3, top - 12, cx + 3, top - 2), fill=(255, 200, 90, 255)); d.ellipse((cx - 1, top - 8, cx + 1, top - 3), fill=(255, 250, 220, 255))
g = Image.new('RGBA', base.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse((cx - 14, top - 22, cx + 14, top + 6), fill=(255, 200, 110, 255))
glowed(base, g, 8, 1.6).save(os.path.join(D, 'ChoirStallLit.png'))
# the lantern on the kite's string
base = Image.open(os.path.join(D, 'LostKite.png')).convert('RGBA')
d = ImageDraw.Draw(base)
lx, ly = 112, 30
d.line((lx, ly - 8, lx, ly - 2), fill=(230, 230, 230, 255), width=1)
d.ellipse((lx - 7, ly - 3, lx + 7, ly + 13), fill=K); d.ellipse((lx - 5, ly - 1, lx + 5, ly + 11), fill=(236, 92, 60, 255))
d.ellipse((lx - 3, ly + 1, lx + 3, ly + 9), fill=(255, 220, 120, 255))
d.rectangle((lx - 3, ly - 3, lx + 3, ly - 1), fill=K); d.rectangle((lx - 3, ly + 12, lx + 3, ly + 14), fill=K)
g = Image.new('RGBA', base.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse((lx - 16, ly - 12, lx + 16, ly + 22), fill=(255, 170, 90, 255))
glowed(base, g, 8, 1.6).save(os.path.join(D, 'LostKiteLantern.png'))
print('ok')
