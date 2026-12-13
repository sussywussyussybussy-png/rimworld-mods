# Round 365 of the perfect cesspit, the brine lake: salt polygons. 128x128.
#   SaltPolygon/SaltPolygon{A,B,C}.png   a patch of the dry flat where the salt crust has drawn up into polygons, five-
#   and six-sided plates a hand or two across, each with a raised white ridge round its edge where the salt pushed up
#   as it dried, a little shadow on one side; the plates themselves pale, cracked, the patch fading out at its edges.
#   python art_saltpolygons.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageFilter

D = sys.argv[1]
OUT = os.path.join(D, 'SaltPolygon')
os.makedirs(OUT, exist_ok=True)
N = 512


def make(name, cell, blobs, seed):
    rnd = random.Random(seed)
    np.random.seed(seed)
    pts = []
    rows = int(N / (cell * 0.87)) + 3
    for j in range(-1, rows):
        for i in range(-1, int(N / cell) + 3):
            x = (i + (0.5 if j % 2 else 0)) * cell + rnd.uniform(-0.28, 0.28) * cell
            y = j * cell * 0.87 + rnd.uniform(-0.28, 0.28) * cell
            pts.append((x, y))
    P = np.array(pts)
    yy, xx = np.mgrid[0:N, 0:N].astype(float)
    d1 = np.full((N, N), 1e9); d2 = np.full((N, N), 1e9)
    for (px, py) in P:
        d = np.hypot(xx - px, yy - py)
        m = d < d1
        d2 = np.where(m, d1, np.minimum(d2, d))
        d1 = np.where(m, d, d1)
    edge = d2 - d1                                   # 0 on a ridge
    ridge = np.clip(1 - edge / (cell * 0.09), 0, 1)
    shadow = np.roll(np.roll(ridge, 6, 0), 4, 1) * (1 - ridge)
    # the patch: a few blobs, edges noisy
    mask = np.zeros((N, N))
    for (bx, by, br) in blobs:
        mask = np.maximum(mask, np.clip(1.25 - np.hypot(xx - bx * 4, yy - by * 4) / (br * 4), 0, 1))
    noise = np.array(Image.fromarray((np.random.rand(32, 32) * 255).astype('uint8')).resize((N, N), Image.BICUBIC)).astype(float) / 255
    mask = np.clip(mask * 1.6 - 0.35 + (noise - 0.5) * 0.5, 0, 1)
    # hairline cracks inside some plates
    crack = np.zeros((N, N))
    img = Image.new('L', (N, N), 0)
    from PIL import ImageDraw
    dr = ImageDraw.Draw(img)
    for (px, py) in P:
        if rnd.random() < 0.35:
            a = rnd.uniform(0, math.pi)
            r = cell * 0.3
            dr.line([(px - math.cos(a) * r, py - math.sin(a) * r), (px + math.cos(a) * r * 0.6, py + math.sin(a) * r * 0.6)], fill=255, width=3)
    crack = np.array(img).astype(float) / 255
    out = np.zeros((N, N, 4))
    plate = np.array([236, 230, 214]); rid = np.array([252, 250, 244]); sh = np.array([150, 140, 124]); ck = np.array([176, 166, 148])
    col = plate[None, None, :] * np.ones((N, N, 1))
    col = col * (1 - shadow[..., None] * 0.9) + sh * shadow[..., None] * 0.9
    col = col * (1 - crack[..., None]) + ck * crack[..., None]
    col = col * (1 - ridge[..., None]) + rid * ridge[..., None]
    alpha = (0.42 + 0.58 * np.maximum(ridge, np.maximum(shadow * 0.8, crack * 0.6))) * mask
    out[..., :3] = col
    out[..., 3] = alpha * 255
    im = Image.fromarray(out.astype('uint8'), 'RGBA').resize((128, 128), Image.LANCZOS)
    a = np.array(im).astype(float)
    y, x = np.mgrid[0:128, 0:128]
    e = np.minimum(np.minimum(x, 127 - x), np.minimum(y, 127 - y))
    a[..., 3] *= np.clip(e / 6.0, 0, 1)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


make('SaltPolygonA', 64, [(64, 64, 40)], 51)
make('SaltPolygonB', 52, [(48, 56, 28), (84, 74, 26)], 52)
make('SaltPolygonC', 76, [(60, 66, 34), (74, 52, 24)], 53)
print('ok')
