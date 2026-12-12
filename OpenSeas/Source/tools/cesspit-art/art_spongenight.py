# Round 90 of the perfect cesspit: the sponge cathedral at night. A glass sponge's spicules carry light the way glass
# fibre does, and at night, when the things of the deep light up, the lattice of every sponge is lit along its threads,
# the body between gone dark; and in some of them you can see the pair of shrimp that live inside, that got in when
# they were small and grew too big ever to get out.
#   python art_spongenight.py "<Textures>/OpenSeas/Cesspit/Features/GlassSponge" "<staged Textures>/.../GlassSpongeLit"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

SRC, DST = sys.argv[1], sys.argv[2]
for v in 'ABC':
    base = Image.open(os.path.join(SRC, 'GlassSponge' + v + '.png')).convert('RGBA')
    px = base.load()
    w, h = base.size
    lit = Image.new('RGBA', base.size, (0, 0, 0, 0))
    lp = lit.load()
    xs = []
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a < 120: continue
            if r > 205 and g > 215:                                   # the pale body between the threads: dark now
                px[x, y] = (54, 74, 104, 190); xs.append((x, y))
            elif 150 < r < 205 and g > 175:                           # the lattice: lit along its threads
                px[x, y] = (176, 244, 255, 255); lp[x, y] = (150, 230, 255, 255)
    halo = lit.filter(ImageFilter.GaussianBlur(4))
    hp = halo.load()
    for y in range(h):
        for x in range(w):
            r, g, b, a = hp[x, y]
            hp[x, y] = (r, g, b, min(255, a * 2))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(halo)
    out.alpha_composite(base)
    # the two shrimp inside, against the light, in the middle of the vase
    if xs:
        cx = sum(x for x, y in xs) // len(xs); cy = sum(y for x, y in xs) // len(xs)
        d = ImageDraw.Draw(out)
        for dx, dy, flip in ((-4, -6, 1), (3, 5, -1)):
            x, y = cx + dx, cy + dy
            d.arc((x - 4, y - 3, x + 4, y + 5), 200 if flip > 0 else -20, 360 if flip > 0 else 160, fill=(255, 150, 120, 255), width=2)
            d.point((x + 3 * flip, y), fill=(20, 20, 20, 255))
    out.save(os.path.join(DST, 'GlassSpongeLit' + v + '.png'))
print('ok')
