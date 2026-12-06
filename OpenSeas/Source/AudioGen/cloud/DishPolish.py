# ART POLISH for the dishes. The five plain dishes and the seven leviathan dishes are painted again by the functions
# in CookingArt.py, and before each is shrunk it is given light: a lamp from the upper left, a darker rim where a
# shape meets the air, a little relief where one colour lies on another, and a soft shadow under the plate.
# Run from the mod's root after CookingArt.py:  python3 Source/AudioGen/cloud/DishPolish.py
import numpy as np
from PIL import Image, ImageFilter

src = open('Source/AudioGen/cloud/CookingArt.py').read()
src = src[:src.index('\nnigiri(); platter()')]          # the painters, without the calls at the foot
ns = {}
exec(src, ns)
OUT = ns['OUT']

def shade(img):
    S = img.size[0]
    a = np.asarray(img.split()[3], dtype=np.float32) / 255.0
    rgb = np.asarray(img.convert('RGB'), dtype=np.float32)
    # the lamp: brighter to the upper left, dimmer to the lower right
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32) / S
    lamp = 1.12 - 0.26 * (xx * 0.6 + yy * 0.8) / 1.4
    # the rim: where the blurred outline falls away, the shape is turning from the eye
    soft = np.asarray(img.split()[3].filter(ImageFilter.GaussianBlur(S // 40)), dtype=np.float32) / 255.0
    rim = 1.0 - 0.35 * np.clip(a - soft, 0, 1) * 2.0
    # relief: light on the edges that face the lamp, shade on those that face away
    lum = Image.fromarray(rgb.mean(axis=2).astype(np.uint8)).filter(ImageFilter.GaussianBlur(S // 170))
    l = np.asarray(lum, dtype=np.float32)
    k = S // 128
    bump = np.roll(np.roll(l, k, 0), k, 1) - np.roll(np.roll(l, -k, 0), -k, 1)
    bump = np.clip(bump, -60, 60) * 0.35
    out = rgb * (lamp * rim)[..., None] - bump[..., None]
    # a glaze: one soft bright patch toward the lamp
    gx, gy = 0.36, 0.38
    glaze = np.exp(-(((xx - gx) / 0.22) ** 2 + ((yy - gy) / 0.16) ** 2)) * 22.0
    out = np.clip(out + glaze[..., None], 0, 255)
    lit = Image.fromarray(np.dstack([out, a * 255.0]).astype(np.uint8), 'RGBA')
    # the shadow under it all
    sh = Image.new('L', (S, S), 0)
    sh.paste(img.split()[3], (S // 60, S // 40))
    sh = sh.filter(ImageFilter.GaussianBlur(S // 50))
    under = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    under.putalpha(sh.point(lambda v: int(v * 0.38)))
    under.alpha_composite(lit)
    return under

def save(img, name, size=256):
    shade(img).resize((size, size), Image.LANCZOS).save(OUT + name + '.png')

ns['save'] = save
for f in ['nigiri', 'platter', 'grilled', 'stew', 'tempura']: ns[f]()
sig = ns['signature']
sig('Whale',   (176, 34, 44),   (238, 196, 190), (120, 20, 30),  (255, 90, 90), 21)
sig('Feeder',  (122, 44, 86),   (226, 200, 214), (240, 120, 40), (255, 170, 60), 22)
sig('Driller', (196, 176, 132), (236, 226, 196), (92, 150, 120), (255, 190, 70), 23)
sig('Envoy',   (232, 238, 246), (255, 255, 255), (214, 40, 48),  (230, 240, 255), 24)
sig('Crab',    (246, 240, 232), (236, 120, 70),  (236, 150, 60), (255, 120, 50), 25)
sig('God',     (238, 206, 122), (255, 244, 204), (250, 230, 150), (255, 250, 210), 26)
sig('Gull',    (206, 150, 140), (240, 220, 210), (90, 110, 150), (240, 240, 250), 27)
