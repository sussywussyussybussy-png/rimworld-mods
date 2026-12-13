# Round 360 of the perfect cesspit: the brinicle field's frozen bubbles (Graphic_Random, 128x128).
#   FrozenBubbles/FrozenBubbles{A,B,C}.png  a window of black-clear new ice in the salt flat with bubbles of marsh gas
#   frozen in it as they rose, white discs stacked in columns, the deep ones small and faint and the near ones big and
#   bright; a frosted rim where it meets the salt, and a crack or two. One round, one long, one with a pressure crack
#   through it.
#   python art_frozenbubbles.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
N = 128 * S


def make(name, seed, rx, ry, cols, crack=False):
    rnd = random.Random(seed)
    cx, cy = N / 2, N / 2
    mask = Image.new('L', (N, N), 0)
    md = ImageDraw.Draw(mask)
    # a wobbly outline
    pts = []
    for i in range(48):
        a = i / 48 * 2 * math.pi
        k = 1 + 0.06 * math.sin(a * 3 + seed) + rnd.uniform(-0.03, 0.03)
        pts.append((cx + math.cos(a) * rx * S * k, cy + math.sin(a) * ry * S * k))
    md.polygon(pts, fill=255)
    # the ice: very dark blue-green, lighter toward the top-left where the light catches it
    yy, xx = np.mgrid[0:N, 0:N]
    u, v = (xx - cx) / (rx * S), (yy - cy) / (ry * S)
    shade = np.clip(0.5 - (u + v) * 0.25, 0, 1)
    ice = np.zeros((N, N, 4), float)
    ice[..., 0] = 24 + 40 * shade
    ice[..., 1] = 48 + 56 * shade
    ice[..., 2] = 64 + 70 * shade
    ice[..., 3] = 255
    im = Image.fromarray(ice.astype('uint8'), 'RGBA')
    d = ImageDraw.Draw(im)
    # the bubbles: columns, each a stack of flat discs from small and dim (deep) to big and white (near)
    for c in range(cols):
        for t in range(40):
            bx = rnd.uniform(-0.75, 0.75)
            by = rnd.uniform(-0.75, 0.75)
            if bx * bx + by * by < 0.5: break
        bx, by = cx + bx * rx * S, cy + by * ry * S
        n = rnd.randint(3, 6)
        drift = rnd.uniform(-2.2, 2.2) * S
        y = by
        for k in range(n):
            f = k / max(1, n - 1)                       # 0 deep .. 1 near
            r = (1.2 + 2.6 * f * rnd.uniform(0.8, 1.1)) * S
            a = int(60 + 150 * f)
            x = bx + drift * k
            d.ellipse([x - r, y - r * 0.6, x + r, y + r * 0.6], fill=(220, 236, 246, int(a * 0.55)), outline=(250, 252, 255, a), width=max(1, int(0.7 * S)))
            d.ellipse([x - r * 0.5, y - r * 0.35, x - r * 0.05, y - r * 0.05], fill=(255, 255, 255, min(255, a + 30)))
            y -= r * 1.2 + rnd.uniform(1.6, 2.8) * S
    if crack:
        x, y = cx - rx * S, cy + rnd.uniform(-0.3, 0.3) * ry * S
        cpts = [(x, y)]
        while x < cx + rx * S:
            x += rnd.uniform(4, 9) * S
            y += rnd.uniform(-3, 3) * S
            cpts.append((x, y))
        d.line(cpts, fill=(200, 230, 240, 230), width=int(1.2 * S))
        d.line([(px, py + S) for px, py in cpts], fill=(10, 20, 30, 160), width=S)
    # fine crackle lines in the ice
    for k in range(5):
        a = rnd.uniform(0, 6.3); r0 = rnd.uniform(0.2, 0.7)
        x0, y0 = cx + math.cos(a) * rx * S * r0, cy + math.sin(a) * ry * S * r0
        a2 = a + rnd.uniform(-1, 1)
        d.line([x0, y0, x0 + math.cos(a2) * 10 * S, y0 + math.sin(a2) * 10 * S], fill=(150, 190, 210, 90), width=S)
    # cut to shape, with a frosted white rim
    out = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    rim = mask.filter(ImageFilter.MaxFilter(13))
    frost = Image.new('RGBA', (N, N), (240, 246, 250, 255))
    out.paste(frost, (0, 0), rim.filter(ImageFilter.GaussianBlur(3 * S)))
    out.paste(im, (0, 0), mask)
    inner = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    ImageDraw.Draw(inner).polygon(pts, outline=(255, 255, 255, 150), width=int(1.6 * S))
    out.alpha_composite(inner.filter(ImageFilter.GaussianBlur(S)))
    out = out.resize((128, 128), Image.LANCZOS)
    a = np.array(out).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    a[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    os.makedirs(os.path.join(ROOT, 'FrozenBubbles'), exist_ok=True)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(ROOT, 'FrozenBubbles', name + '.png'))


make('FrozenBubblesA', 1, 40, 38, 13)
make('FrozenBubblesB', 2, 50, 28, 14)
make('FrozenBubblesC', 3, 44, 36, 11, crack=True)
print('ok')
