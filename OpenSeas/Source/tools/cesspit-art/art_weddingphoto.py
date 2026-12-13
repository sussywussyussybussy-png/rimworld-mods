# The wedding photograph (backlog 31, BarWeddingPhoto.cs): a small framed photograph on a stand, left by a couple
# after their wedding at the bar under fireworks. 128x128.
#   Cooking/WeddingPhotograph.png   a black lacquer frame with a gold fillet, standing on its strut; in it the night
#   over the bar: the counter's lit roof and lanterns, the couple and their families small against it, and the
#   fireworks caught white and gold above them, a little faded to sepia at the edges like an old print.
#   python art_weddingphoto.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
N = 128 * S
OL = (14, 10, 10, 255)
LAC, LAC2 = (28, 22, 24, 255), (70, 54, 56, 255)
GOLD, GOLD2 = (214, 176, 96, 255), (150, 114, 54, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def burst(d, cx, cy, r, col, rnd, rays=18):
    for i in range(rays):
        a = 2 * math.pi * i / rays + rnd.uniform(-0.08, 0.08)
        rr = r * rnd.uniform(0.75, 1.0)
        for k in range(5):
            t = 0.35 + 0.65 * k / 4
            x, y = cx + math.cos(a) * rr * t, cy + math.sin(a) * rr * t + 1.2 * t * t
            w = 0.55 + 0.25 * (1 - t)
            d.ellipse(sc([(x - w, y - w), (x + w, y + w)]), fill=col + (int(255 * (1.15 - t * 0.6)),))
    d.ellipse(sc([(cx - 1.4, cy - 1.4), (cx + 1.4, cy + 1.4)]), fill=(255, 250, 230, 255))


def photo(w, h):
    rnd = random.Random(31)
    im = Image.new('RGBA', (w * S, h * S), (20, 22, 40, 255))
    d = ImageDraw.Draw(im)
    # night sky, a little lighter low down where the bar's lamps are
    for y in range(h):
        t = y / h
        c = (int(18 + 40 * t * t), int(20 + 30 * t * t), int(40 + 24 * t))
        d.rectangle([0, y * S, w * S, (y + 1) * S], fill=c + (255,))
    burst(d, w * 0.3, h * 0.26, 10, (255, 246, 220), rnd)
    burst(d, w * 0.7, h * 0.2, 12, (240, 196, 100), rnd, 22)
    burst(d, w * 0.55, h * 0.42, 6, (255, 236, 190), rnd, 14)
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse([int(w * 0.1 * S), int(h * 0.62 * S), int(w * 0.9 * S), int(h * 1.1 * S)], fill=(255, 190, 110, 120))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    # the bar's roof and counter, its lanterns lit
    d.polygon(sc([(w * 0.12, h * 0.7), (w * 0.5, h * 0.58), (w * 0.88, h * 0.7)]), fill=(30, 22, 20, 255))
    d.rectangle(sc([(w * 0.18, h * 0.7), (w * 0.82, h * 0.86)]), fill=(48, 34, 28, 255))
    d.rectangle(sc([(w * 0.18, h * 0.78), (w * 0.82, h * 0.8)]), fill=(120, 84, 50, 255))
    for k in range(4):
        x = w * (0.24 + k * 0.17)
        d.ellipse(sc([(x - 1.2, h * 0.71), (x + 1.2, h * 0.75)]), fill=(255, 200, 110, 255))
    # the couple in the middle, white and black, the families round them, all small against the lit counter
    figs = [(0.26, 0), (0.33, 0), (0.4, 0), (0.47, 1), (0.53, 2), (0.6, 0), (0.67, 0), (0.74, 0)]
    for (fx, kind) in figs:
        x = w * fx
        top = h * (0.8 if kind == 0 else 0.78)
        col = (24, 18, 18, 255) if kind != 1 else (246, 240, 228, 255)
        if kind == 1:
            d.polygon(sc([(x - 2.4, h * 0.98), (x, top + 1.5), (x + 2.4, h * 0.98)]), fill=col)
        else:
            d.rectangle(sc([(x - 1.3, top + 2), (x + 1.3, h * 0.98)]), fill=col)
        d.ellipse(sc([(x - 1.1, top - 0.4), (x + 1.1, top + 1.9)]), fill=(214, 180, 150, 255) if kind else (60, 46, 40, 255))
    # an old print: warm cast and a sepia fade at the edges
    warm = Image.new('RGBA', im.size, (120, 90, 50, 50))
    im.alpha_composite(warm)
    vig = Image.new('L', im.size, 0)
    ImageDraw.Draw(vig).rectangle([int(3 * S), int(3 * S), int((w - 3) * S), int((h - 3) * S)], fill=255)
    vig = vig.filter(ImageFilter.GaussianBlur(4 * S))
    sep = Image.new('RGBA', im.size, (176, 140, 96, 255))
    sep.putalpha(ImageChops.invert(vig).point(lambda v: int(v * 0.8)))
    im.alpha_composite(sep)
    return im


def main():
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # a soft shadow and the strut behind
    sh = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(30, 98), (104, 116)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(60, 60), (68, 60), (88, 108), (82, 110)]), fill=LAC, outline=OL)
    # the frame, slightly leaning back: the top a little narrower
    x0, x1, y0, y1 = 28, 100, 18, 104
    frame = [(x0 + 3, y0), (x1 - 3, y0), (x1, y1), (x0, y1)]
    d.polygon(sc(frame), fill=OL)
    d.polygon(sc([(x0 + 4.5, y0 + 1.5), (x1 - 4.5, y0 + 1.5), (x1 - 1.5, y1 - 1.5), (x0 + 1.5, y1 - 1.5)]), fill=LAC)
    # lacquer shine down the left and along the top
    d.line(sc([(x0 + 6, y0 + 4), (x0 + 4, y1 - 6)]), fill=LAC2, width=int(1.6 * S))
    d.line(sc([(x0 + 8, y0 + 3.2), (x1 - 10, y0 + 3.2)]), fill=LAC2, width=int(1.2 * S))
    # the gold fillet
    gx0, gx1, gy0, gy1 = x0 + 10, x1 - 10, y0 + 9, y1 - 10
    d.polygon(sc([(gx0 + 1, gy0), (gx1 - 1, gy0), (gx1, gy1), (gx0, gy1)]), fill=GOLD, outline=GOLD2)
    # the photograph
    pw, ph = int(gx1 - gx0 - 4), int(gy1 - gy0 - 4)
    pic = photo(pw, ph)
    im.alpha_composite(pic, (int((gx0 + 2) * S), int((gy0 + 2) * S)))
    d = ImageDraw.Draw(im)
    # glass glint across the corner
    gl = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    ImageDraw.Draw(gl).polygon(sc([(gx0 + 4, gy0 + 2), (gx0 + 16, gy0 + 2), (gx0 + 4, gy0 + 22)]), fill=(255, 255, 255, 50))
    im.alpha_composite(gl)
    out = im.resize((128, 128), Image.LANCZOS)
    out.save(os.path.join(T, 'Cooking', 'WeddingPhotograph.png'))


main()
