# Round 173 of the perfect cesspit: the jellyfish bloom gets glass fishing floats settled among the jellies. 128x128.
#   GlassFloats.png     (1x1, drawn at 1.4) three old glass fishing floats come to rest on the pink silt, each in its
#                       jacket of knotted net: green, aqua and amber glass, bubbles in it, a glint on each.
# And its night twin (the same round), GlassFloatsLit.png: dusked, and a little jelly has drifted into the biggest float's
# net and lights the glass from inside, the others glowing with it.
#   python art_bloom.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (34, 30, 40, 255)
NET = (176, 156, 120, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


FLOATS = ((50, 74, 26, (96, 170, 120)), (90, 64, 20, (110, 196, 204)), (78, 98, 15, (214, 160, 70)))


def floats(lit):
    im, d = canvas()
    for (x, y, r, c) in FLOATS:
        d.ellipse(sc([(x - r + 4, y - r * 0.4 + r + 2), (x + r + 6, y + r * 0.5 + r + 4)]), fill=(30, 20, 30, 70))   # shadow
    for (x, y, r, c) in sorted(FLOATS, key=lambda q: q[1]):
        k = 0.55 if lit else 1.0
        base = (int(c[0] * k), int(c[1] * k), int(c[2] * k), 230)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=base, outline=OL, width=int(2.4 * S))
        for (bx, by, br) in ((0.3, 0.2, 0.08), (-0.2, 0.4, 0.06), (0.1, -0.3, 0.05)):           # bubbles in the glass
            d.ellipse(sc([(x + bx * r - br * r, y + by * r - br * r), (x + bx * r + br * r, y + by * r + br * r)]), outline=(255, 255, 255, 150), width=S)
        # the net jacket: meridians and parallels of knotted twine
        for t in (-0.55, 0.0, 0.55):
            d.arc(sc([(x - r * abs(math.cos(t * 1.2)) - 1, y - r), (x + r * abs(math.cos(t * 1.2)) + 1, y + r)]), 0, 360, fill=NET if not lit else (120, 104, 80, 255), width=int(1.4 * S))
        for t in (-0.5, 0.5):
            yy = y + t * r
            w = r * math.sqrt(1 - t * t)
            d.line(sc([(x - w, yy), (x + w, yy)]), fill=NET if not lit else (120, 104, 80, 255), width=int(1.4 * S))
        d.ellipse(sc([(x - 2, y - r - 3), (x + 2, y - r + 1)]), fill=NET, outline=OL, width=S)  # the knot at the top
        d.arc(sc([(x - r * 0.7, y - r * 0.75), (x + r * 0.2, y + r * 0.1)]), 200, 260, fill=(255, 255, 255, 220), width=int(2 * S))   # glint
    if not lit:
        return im
    # a little jelly inside the big float, lighting it; the light runs into the others
    x, y, r, c = FLOATS[0]
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    g.ellipse(sc([(x - r * 1.6, y - r * 1.6), (x + r * 1.6, y + r * 1.6)]), fill=(150, 220, 255, 90))
    for (x2, y2, r2, c2) in FLOATS[1:]:
        g.ellipse(sc([(x2 - r2, y2 - r2), (x2 + r2, y2 + r2)]), fill=(150, 220, 255, 60))
    glow = glow.filter(ImageFilter.GaussianBlur(7 * S))
    out = Image.alpha_composite(glow, im)
    d = ImageDraw.Draw(out)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.7, y + r * 0.7)]), fill=(190, 240, 255, 150))
    d.chord(sc([(x - 8, y - 8), (x + 8, y + 6)]), 180, 360, fill=(236, 250, 255, 255), outline=(120, 200, 240, 255), width=S)  # its bell
    for k in range(5):
        xx = x - 6 + k * 3
        d.line(sc([(xx, y - 1), (xx + math.sin(k) * 2, y + 10)]), fill=(200, 240, 255, 230), width=S)
    return out


save(floats(False), 'GlassFloats')
save(floats(True), 'GlassFloatsLit')
print('ok')
