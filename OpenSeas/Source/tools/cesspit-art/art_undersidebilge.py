# Round 405 of the perfect cesspit: the upside-down sea's bilge slicks and falling bubbles (PitPlacesH.cs,
# UndersideLayout).
#   BilgeSlick A/B/C       in the calm beside the two ships: what their pumps put over the side, spread out thin on
#                          the surface and seen from underneath, a sheen of every colour in bands round a darker brown
#                          heart, ragged at the edges where the swell has pulled it about
#   FallingBubbles A/B/C   out on the open surface: the bubbles of this sea fall, away from the bright floor into the
#                          dark; a trail of them coming loose, big ones clinging to the surface still, the rest smaller
#                          and smaller going away, each with its little crescent of light
#   128x128 each, drawn at 512 and brought down.
#   python art_undersidebilge.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random, colorsys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
N = 512
yy, xx = np.mgrid[0:N, 0:N] / (N / 128.0)
BG = np.array([130, 170, 182], float)


def save(arr, folder, name):
    os.makedirs(os.path.join(D, folder), exist_ok=True)
    Image.fromarray(np.clip(arr, 0, 255).astype('uint8'), 'RGBA').resize((128, 128), Image.LANCZOS).save(os.path.join(D, folder, name + '.png'))


def slick(seed):
    rng = random.Random(seed)
    # a ragged blob: a radius that wanders with the angle, and a swirl through it
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    ang = np.arctan2(yy - cy, xx - cx)
    rad = np.hypot((xx - cx) / 1.0, (yy - cy) / rng.uniform(0.7, 0.95))
    R = 40 + sum(rng.uniform(2, 6) * np.sin(k * ang + rng.uniform(0, 6.28)) for k in (2, 3, 5, 7))
    edge = np.clip((R - rad) / 7.0, 0, 1)
    # thin-film bands: the thickness falls off from the heart, twisted by the swell
    sw = sum(rng.uniform(1.0, 2.2) * np.sin(xx * rng.uniform(0.08, 0.2) + yy * rng.uniform(0.05, 0.2) + rng.uniform(0, 6.28)) for _ in range(3))
    thick = (1 - rad / np.maximum(R, 1)) * 4.6 + sw * 0.3
    hue = (thick * 0.6) % 1.0
    rgb = np.zeros((N, N, 3))
    h = hue.ravel()
    cols = np.array([colorsys.hsv_to_rgb(v, 0.32, 0.92) for v in np.linspace(0, 1, 256)]) * 255
    rgb[:] = cols[(h * 255).astype(int)].reshape(N, N, 3)
    # the heart, where it is thickest, goes a dirty brown
    heart = np.clip((thick - 3.6) / 1.0, 0, 1)
    rgb = rgb * (1 - heart[..., None] * 0.8) + np.array([70, 56, 34]) * heart[..., None] * 0.8
    # the sheen is brightest in its bands
    band = 0.5 + 0.5 * np.sin(thick * 6.0)
    a = edge * (0.18 + 0.3 * band + heart * 0.5) * 255
    # a few lighter swirls pulled out where it was dragged
    return np.dstack([rgb, a])


def bubbles(seed, n, spread):
    rng = random.Random(seed)
    im = Image.new('RGBA', (N, N), (int(BG[0]), int(BG[1]), int(BG[2]), 0))
    S = N / 128.0
    def P(x): return x * S
    # the trail: big ones where they cling at the start, falling away smaller along a curve
    pts = []
    x, y = rng.uniform(26, 40), rng.uniform(26, 40)
    a = rng.uniform(0.4, 1.2)
    for k in range(n):
        r = max(1.0, 7.5 * (1 - k / n) ** 0.8 + rng.uniform(-0.8, 0.8))
        pts.append((x + rng.uniform(-spread, spread), y + rng.uniform(-spread, spread), r))
        a += rng.uniform(-0.35, 0.35)
        step = r * 1.05 + rng.uniform(0.5, 2.2)
        x += math.cos(a) * step; y += math.sin(a) * step
        if not (10 < x < 118 and 10 < y < 118): break
    # shadows first, offset, soft
    sh = Image.new('RGBA', (N, N), (40, 60, 70, 0)); sd = ImageDraw.Draw(sh)
    for x, y, r in pts:
        sd.ellipse([P(x - r + 1.5), P(y - r + 2.2), P(x + r + 1.5), P(y + r + 2.2)], fill=(40, 60, 70, 70))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.5 * S)))
    d = ImageDraw.Draw(im)
    for x, y, r in pts:
        # a faint body, a bright rim, a darker rim inside it, the crescent of light
        d.ellipse([P(x - r), P(y - r), P(x + r), P(y + r)], fill=(210, 236, 244, 60), outline=(236, 250, 255, 235), width=max(2, int(0.55 * S)))
        d.ellipse([P(x - r * 0.82), P(y - r * 0.82), P(x + r * 0.82), P(y + r * 0.82)], outline=(90, 130, 150, 120), width=max(1, int(0.35 * S)))
        d.arc([P(x - r * 0.62), P(y - r * 0.62), P(x + r * 0.62), P(y + r * 0.62)], 200, 290, fill=(255, 255, 255, 250), width=max(2, int(0.5 * S)))
        if r > 3:
            d.ellipse([P(x + r * 0.25), P(y + r * 0.25), P(x + r * 0.45), P(y + r * 0.45)], fill=(255, 255, 255, 180))
    return np.array(im).astype(float)


for i, L in enumerate('ABC'):
    save(slick(4051 + i), 'BilgeSlick', 'BilgeSlick' + L)
save(bubbles(4061, 16, 2.0), 'FallingBubbles', 'FallingBubblesA')
save(bubbles(4062, 22, 4.5), 'FallingBubbles', 'FallingBubblesB')
b = bubbles(4063, 10, 1.0); c = bubbles(4064, 12, 3.0)
im = Image.fromarray(b.astype('uint8'), 'RGBA'); im.alpha_composite(Image.fromarray(c.astype('uint8'), 'RGBA'))
save(np.array(im).astype(float), 'FallingBubbles', 'FallingBubblesC')
print('done')
