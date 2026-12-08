# STACK PICTURES. Sake, soy sauce and fish stock show more than one bottle or pot when the stack is large, by the
# game's stack-count graphics (Graphic_StackCount: a folder of pictures, the first for a single one, the last for a
# full stack, the ones between for the rest). From the lit single picture of each (Textures/OpenSeas/Cooking/X.png,
# kept as it is), this writes X/X_a.png (one), X/X_b.png (two) and X/X_c.png (three) beside it: the copies behind
# are smaller and a shade darker. Run from the mod's root after the single picture changes:
#     python3 Source/AudioGen/cloud/StackPictures.py
import os
from PIL import Image, ImageEnhance

OUT = 'Textures/OpenSeas/Cooking/'
NAMES = ['Sake', 'SoySauce', 'FishStock']


def place(canvas, img, scale, cx, cy, dark):
    W, H = canvas.size
    w, h = int(img.width * scale), int(img.height * scale)
    one = img.resize((w, h), Image.LANCZOS)
    if dark < 1.0:
        a = one.split()[3]
        one = ImageEnhance.Brightness(one.convert('RGB')).enhance(dark).convert('RGBA')
        one.putalpha(a)
    canvas.alpha_composite(one, (int(cx * W - w / 2), int(cy * H - h / 2)))


def stacks(name):
    src = Image.open(OUT + name + '.png').convert('RGBA')
    W, H = src.size
    os.makedirs(OUT + name, exist_ok=True)
    src.save(OUT + name + '/' + name + '_a.png')
    two = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    place(two, src, 0.78, 0.36, 0.42, 0.85)
    place(two, src, 0.78, 0.62, 0.58, 1.0)
    two.save(OUT + name + '/' + name + '_b.png')
    three = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    place(three, src, 0.66, 0.30, 0.36, 0.8)
    place(three, src, 0.66, 0.70, 0.38, 0.8)
    place(three, src, 0.70, 0.50, 0.62, 1.0)
    three.save(OUT + name + '/' + name + '_c.png')
    print('stacked ' + name)


if __name__ == '__main__':
    for n in NAMES:
        stacks(n)
