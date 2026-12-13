# Round 366 of the perfect cesspit, the whale fall: bacterial mats. 128x128.
#   BacterialMat/BacterialMat{A,B,C}.png   round the bones, where the rot has turned the silt black and sour, the mats that
#   live on what comes up through it: a smear of black sulphide silt, and on it a fuzz of white filaments, yellow-white in
#   the thick of it and orange at the rim, in a ragged patch; a few tufts loose beyond it.
#   python art_bacterialmat.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
OUT = os.path.join(D, 'BacterialMat')
os.makedirs(OUT, exist_ok=True)
N = 512


def noise(seed, n):
    rs = np.random.RandomState(seed)
    return np.array(Image.fromarray((rs.rand(n, n) * 255).astype('uint8')).resize((N, N), Image.BICUBIC)).astype(float) / 255


def make(name, blobs, seed):
    rnd = random.Random(seed)
    yy, xx = np.mgrid[0:N, 0:N].astype(float)
    f = np.zeros((N, N))
    for (bx, by, br) in blobs:
        f = np.maximum(f, 1 - np.hypot(xx - bx * 4, yy - by * 4) / (br * 4))
    env = np.clip(f + 0.35, 0, 1)
    f = f + ((noise(seed, 12) - 0.5) * 0.75 + (noise(seed + 1, 32) - 0.5) * 0.35) * env - (1 - env) * 0.5
    halo = np.clip((f + 0.14) * 3.5, 0, 1)            # the black silt, wider than the mat
    mat = np.clip((f - 0.08) * 5, 0, 1)             # the mat itself
    core = np.clip((f - 0.36) * 3, 0, 1) * 0.8
    out = np.zeros((N, N, 4))
    black = np.array([30, 28, 30]); orange = np.array([226, 128, 48]); white = np.array([240, 234, 206]); yel = np.array([238, 222, 140])
    col = black[None, None] * np.ones((N, N, 1))
    rim = mat * (1 - core)
    col = col * (1 - mat[..., None]) + (orange * (rim[..., None]) + white * (core[..., None]) + yel * ((mat - rim - core).clip(0, 1)[..., None])) * 1.0
    col = np.where(mat[..., None] > 0, col * 0 + orange * rim[..., None] + white * core[..., None] + yel * (1 - rim - core).clip(0, 1)[..., None], col)
    col = col * (1 - mat[..., None]) + col * mat[..., None]
    col = black * (1 - mat[..., None]) + col * mat[..., None]
    alpha = np.maximum(halo * 0.55, mat)
    out[..., :3] = col
    out[..., 3] = alpha * 255
    im = Image.fromarray(out.clip(0, 255).astype('uint8'), 'RGBA')
    # filaments: short pale strokes over the mat, and loose tufts beyond
    fil = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(fil)
    for i in range(1400):
        x, y = rnd.uniform(0, N), rnd.uniform(0, N)
        m = mat[int(y), int(x)]
        if m < 0.4 and not (halo[int(y), int(x)] > 0.6 and rnd.random() < 0.04): continue
        a = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(4, 11)
        c = (255, 252, 238, 200) if rnd.random() < 0.7 else (250, 190, 110, 200)
        d.line([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)], fill=c, width=2)
    im.alpha_composite(fil.filter(ImageFilter.GaussianBlur(0.6)))
    im = im.resize((128, 128), Image.LANCZOS)
    a = np.array(im).astype(float)
    y, x = np.mgrid[0:128, 0:128]
    e = np.minimum(np.minimum(x, 127 - x), np.minimum(y, 127 - y))
    a[..., 3] *= np.clip(e / 6.0, 0, 1)
    Image.fromarray(a.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


make('BacterialMatA', [(64, 64, 44)], 61)
make('BacterialMatB', [(44, 56, 32), (86, 72, 30)], 62)
make('BacterialMatC', [(58, 50, 30), (76, 84, 26), (36, 84, 18)], 63)
print('ok')
