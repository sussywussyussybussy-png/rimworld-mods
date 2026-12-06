# ART POLISH, THE REST. The lighting pass of DishPolish.py, for the paintings it did not reach: the chirashi bowl,
# omakase, the three garnishes, the grilled frame, the sushi counter and the two bars. These are lit from their
# finished pictures and not painted again, so the pictures as they were before the pass are kept in unlit/ beside
# this file and the pass always starts from those: running it twice does not light anything twice. To change one of
# these paintings, paint it, copy the new picture into unlit/, and run this.
# The pass is the same: a lamp from the upper left, a darker rim where a shape meets the air, a little relief where
# one colour lies on another, a soft bright patch toward the lamp, and (for the dishes, not the furniture, which
# the game shadows itself) a soft shadow underneath. It works on pictures of any shape; sizes are taken from the
# shorter side.
# Run from the mod's root:  python3 Source/AudioGen/cloud/DishPolishRest.py
import os
import numpy as np
from PIL import Image, ImageFilter

HERE = 'Source/AudioGen/cloud/unlit/'
OUT = 'Textures/OpenSeas/Cooking/'

def shade(img, shadow=True, strength=1.0):
    img = img.convert('RGBA')
    W, H = img.size
    S = min(W, H)
    a = np.asarray(img.split()[3], dtype=np.float32) / 255.0
    rgb = np.asarray(img.convert('RGB'), dtype=np.float32)
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    xx /= W; yy /= H
    lamp = 1.0 + strength * (0.12 - 0.26 * (xx * 0.6 + yy * 0.8) / 1.4)
    soft = np.asarray(img.split()[3].filter(ImageFilter.GaussianBlur(max(1, S // 40))), dtype=np.float32) / 255.0
    rim = 1.0 - strength * 0.35 * np.clip(a - soft, 0, 1) * 2.0
    lum = Image.fromarray(rgb.mean(axis=2).astype(np.uint8)).filter(ImageFilter.GaussianBlur(max(0.6, S / 170.0)))
    l = np.asarray(lum, dtype=np.float32)
    k = max(1, S // 128)
    bump = np.roll(np.roll(l, k, 0), k, 1) - np.roll(np.roll(l, -k, 0), -k, 1)
    bump = np.clip(bump, -60, 60) * 0.35 * strength
    out = rgb * (lamp * rim)[..., None] - bump[..., None]
    glaze = np.exp(-(((xx - 0.36) / 0.22) ** 2 + ((yy - 0.38) / 0.16) ** 2)) * 22.0 * strength
    out = np.clip(out + glaze[..., None], 0, 255)
    lit = Image.fromarray(np.dstack([out, a * 255.0]).astype(np.uint8), 'RGBA')
    if not shadow: return lit
    sh = Image.new('L', (W, H), 0)
    sh.paste(img.split()[3], (max(1, S // 60), max(1, S // 40)))
    sh = sh.filter(ImageFilter.GaussianBlur(max(1, S // 50)))
    under = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    under.putalpha(sh.point(lambda v: int(v * 0.38)))
    under.alpha_composite(lit)
    return under

DISHES = ['Chirashi', 'Omakase', 'CitronGarnish', 'RadishGarnish', 'ScallionGarnish', 'GrilledFrame']
FURNITURE = ['SushiCounter', 'SushiBar', 'SushiBarLong']

if __name__ == '__main__':
    for name in DISHES + FURNITURE:
        src = HERE + name + '.png'
        if not os.path.exists(src):
            print('no unlit picture for ' + name + ', left as it is')
            continue
        dish = name in DISHES
        shade(Image.open(src), shadow=dish, strength=1.0 if dish else 0.8).save(OUT + name + '.png')
        print('lit ' + name)
