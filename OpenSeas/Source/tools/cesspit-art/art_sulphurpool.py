# Round 368 of the perfect cesspit, the vents: sulphur pools. 128x128.
#   SulphurPool/SulphurPool{A,B,C}.png   a shallow pool of molten sulphur welled up through the silt: black and glossy in
#   the middle where it is still liquid, skinned over yellow round it in wrinkled crust, the crust cracked to show the
#   dark beneath, a rim of bright lemon crystals, and a few bubbles bursting on the black.
#   python art_sulphurpool.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
OUT = os.path.join(D, 'SulphurPool')
os.makedirs(OUT, exist_ok=True)
N = 512


def noise(seed, n):
    rs = np.random.RandomState(seed)
    return np.array(Image.fromarray((rs.rand(n, n) * 255).astype('uint8')).resize((N, N), Image.BICUBIC)).astype(float) / 255


def make(name, blobs, seed):
    rnd = random.Random(seed)
    yy, xx = np.mgrid[0:N, 0:N].astype(float)
    f = np.full((N, N), -1.0)
    for (bx, by, rx, ry) in blobs:
        f = np.maximum(f, 1 - np.hypot((xx - bx * 4) / (rx * 4), (yy - by * 4) / (ry * 4)))
    f = f + (noise(seed, 10) - 0.5) * 0.3
    rim = np.clip((f + 0.02) * 12, 0, 1)
    crust = np.clip((f - 0.06) * 10, 0, 1)
    pool = np.clip((f - 0.56) * 9, 0, 1)
    wr = noise(seed + 2, 40)
    out = np.zeros((N, N, 4))
    lemon = np.array([240, 226, 120]); yellow = np.array([208, 182, 72]); ochre = np.array([150, 112, 40]); black = np.array([26, 22, 18])
    c = lemon * np.ones((N, N, 1))
    cr = yellow * (0.62 + 0.62 * wr[..., None]) * 1.0
    c = c * (1 - crust[..., None]) + np.clip(cr, 0, 255) * crust[..., None]
    c = c * (1 - pool[..., None]) + black * pool[..., None]
    # a darker ochre band between crust and pool, where it is cooling
    band = np.clip(1 - np.abs(f - 0.52) * 12, 0, 1) * (1 - pool)
    c = c * (1 - band[..., None] * 0.8) + ochre * band[..., None] * 0.8
    out[..., :3] = c
    out[..., 3] = rim * 255
    im = Image.fromarray(out.clip(0, 255).astype('uint8'), 'RGBA')
    d = ImageDraw.Draw(im)
    # a dark outline round the whole patch
    ol = np.clip(1 - np.abs(f - 0.0) * 30, 0, 1)
    oa = Image.fromarray((ol * 200).astype('uint8'), 'L')
    oim = Image.new('RGBA', (N, N), (60, 46, 20, 255)); oim.putalpha(oa)
    im.alpha_composite(oim)
    d = ImageDraw.Draw(im)
    # cracks across the crust
    for i in range(40):
        x, y = rnd.uniform(0, N), rnd.uniform(0, N)
        if not (0.1 < f[int(y), int(x)] < 0.5): continue
        a = rnd.uniform(0, 2 * math.pi); pts = [(x, y)]
        for k in range(4):
            a += rnd.uniform(-0.6, 0.6); x += math.cos(a) * 10; y += math.sin(a) * 10; pts.append((x, y))
        d.line(pts, fill=(70, 52, 22, 255), width=4)
    # crystals on the rim
    for i in range(260):
        x, y = rnd.uniform(0, N), rnd.uniform(0, N)
        if not (-0.01 < f[int(y), int(x)] < 0.08): continue
        r = rnd.uniform(2, 4.5)
        d.polygon([(x, y - r), (x + r * 0.6, y), (x, y + r), (x - r * 0.6, y)], fill=(255, 248, 150, 255), outline=(200, 170, 40, 255))
    # gloss and bubbles on the black
    for (bx, by, rx, ry) in blobs:
        d.ellipse([(bx - rx * 0.25) * 4, (by - ry * 0.3) * 4, (bx + rx * 0.05) * 4, (by - ry * 0.18) * 4], fill=(120, 110, 90, 120))
    for i in range(10):
        x, y = rnd.uniform(0, N), rnd.uniform(0, N)
        if f[int(y), int(x)] < 0.55: continue
        r = rnd.uniform(3, 7)
        d.ellipse([x - r, y - r, x + r, y + r], outline=(150, 130, 70, 255), width=2)
        d.ellipse([x - r * 0.4, y - r * 0.7, x, y - r * 0.3], fill=(220, 210, 160, 200))
    im = im.resize((128, 128), Image.LANCZOS)
    a = np.array(im).astype(float)
    y, x = np.mgrid[0:128, 0:128]
    e = np.minimum(np.minimum(x, 127 - x), np.minimum(y, 127 - y))
    a[..., 3] *= np.clip(e / 6.0, 0, 1)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


make('SulphurPoolA', [(64, 64, 38, 30)], 71)
make('SulphurPoolB', [(52, 58, 26, 22), (82, 74, 22, 18)], 72)
make('SulphurPoolC', [(64, 64, 44, 18)], 73)
print('ok')
