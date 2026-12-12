# Round 92 of the perfect cesspit: the tar pits and the lava gardens at night.
#  - TarBonesWisp: over some of the pools of tar a will-o'-the-wisp, the cold blue flame of marsh gas that the old
#    stories said led travellers into the bog; it hangs over the bones of the ones it led.
#  - GlassShardBlaze: the black glass by night, the cracks in it blazing yellow-orange where by day they only glow.
#   python art_tarlavanight.py "<Textures>/OpenSeas/Cesspit/Features" "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

SRC, DST = sys.argv[1], sys.argv[2]
def boost(img, k, cap=255):
    p = img.load()
    for y in range(img.size[1]):
        for x in range(img.size[0]):
            r, g, b, a = p[x, y]
            p[x, y] = (r, g, b, min(cap, int(a * k)))
    return img
for i, v in enumerate('ABC'):
    random.seed(92 + i)
    # the wisp
    base = Image.open(os.path.join(SRC, 'TarBones', 'TarBones' + v + '.png')).convert('RGBA')
    fx, fy = 40 + 22 * i, 30 + 4 * i
    fl = Image.new('RGBA', base.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(fl)
    d.ellipse((fx - 9, fy - 2, fx + 9, fy + 16), fill=(120, 220, 255, 230))
    d.polygon([(fx - 8, fy + 5), (fx + 1, fy - 18), (fx + 8, fy + 5)], fill=(120, 220, 255, 230))
    d.ellipse((fx - 4, fy + 4, fx + 4, fy + 13), fill=(235, 255, 255, 255))
    halo = boost(fl.filter(ImageFilter.GaussianBlur(9)), 2.0, 200)
    refl = Image.new('RGBA', base.size, (0, 0, 0, 0))                  # its light on the tar below
    ImageDraw.Draw(refl).ellipse((fx - 14, 128 - 52, fx + 14, 128 - 40), fill=(120, 210, 255, 90))
    refl = refl.filter(ImageFilter.GaussianBlur(3))
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(halo); out.alpha_composite(base); out.alpha_composite(refl); out.alpha_composite(fl)
    out.save(os.path.join(DST, 'TarBonesWisp', 'TarBonesWisp' + v + '.png'))
    # the blaze
    base = Image.open(os.path.join(SRC, 'GlassShard', 'GlassShard' + v + '.png')).convert('RGBA')
    p = base.load()
    hot = Image.new('RGBA', base.size, (0, 0, 0, 0)); hp = hot.load()
    for y in range(base.size[1]):
        for x in range(base.size[0]):
            r, g, b, a = p[x, y]
            if a > 100 and r > 180 and g > 80 and b < 120:                   # the orange of the cracks and the seam
                p[x, y] = (255, min(255, g + 90), 80, a); hp[x, y] = (255, 170, 60, 255)
            elif a > 100 and b > 150 and r > 100:                             # the violet sheen: warmed
                p[x, y] = (230, 120, 120, a)
    # new cracks opening in the black glass, jagged, from the foot upward
    dark = [(x, y) for y in range(base.size[1]) for x in range(base.size[0]) if p[x, y][3] > 200 and max(p[x, y][:3]) < 70]
    dd = ImageDraw.Draw(base); hd = ImageDraw.Draw(hot)
    darkset = set(dark)
    for k in range(7):
        if not dark: break
        x, y = random.choice([c for c in dark if c[1] > 90] or dark)
        pts = [(x, y)]
        for s in range(6):
            nx, ny = x + random.randint(-3, 3), y - random.randint(3, 7)
            if (nx, ny) not in darkset: break
            pts.append((nx, ny)); x, y = nx, ny
        if len(pts) > 1:
            dd.line(pts, fill=(255, 190, 80, 255), width=1); hd.line(pts, fill=(255, 150, 50, 255), width=3)
    hd.ellipse((14, 112, 114, 126), fill=(255, 140, 40, 255))                 # the seam at the foot, molten
    halo = boost(hot.filter(ImageFilter.GaussianBlur(5)), 3.5, 235)
    out = Image.new('RGBA', base.size, (0, 0, 0, 0))
    out.alpha_composite(halo); out.alpha_composite(base)
    out.save(os.path.join(DST, 'GlassShardBlaze', 'GlassShardBlaze' + v + '.png'))
print('ok')
