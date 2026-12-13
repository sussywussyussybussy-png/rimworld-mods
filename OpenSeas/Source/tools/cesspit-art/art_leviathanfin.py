# Toasted leviathan fin (PitLeviathanDishes.Hirezake). 128x128, in the cooking art's manner: thick dark outlines, flat
# colour with a highlight.
#   Cooking/LeviathanFin.png   three dried, toasted leviathan fins, fan-shaped and curled at the edge, translucent amber
#                              with their rays showing dark through them, charred black at the tips where the coals
#                              caught them, a little salt crusted on, and a small cup of sake beside with one fin in it
#   python art_leviathanfin.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
rnd = random.Random(4207)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def fin(im, ox, oy, L, ang):
    # a swept fin: the base along the bottom, a curved leading edge up to the tip, the trailing edge scalloped between
    # the rays back down to the base; amber, the rays dark, the tips charred where the coals caught them
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (ox + u * ca - v * sa, oy + u * sa + v * ca)
    base0, base1 = (0, 0), (L * 0.55, 0)
    lead = [(L * 0.05 * t + (L * 0.75) * t ** 1.6, -L * 0.95 * t) for t in [k / 8 for k in range(9)]]
    tip = lead[-1]
    n = 6
    rays_end = []
    for k in range(n + 1):
        t = k / n
        rays_end.append((tip[0] + (base1[0] + L * 0.15 - tip[0]) * t, tip[1] + (base1[1] - tip[1]) * t))
    trail = []
    for k in range(n):
        p, q = rays_end[k], rays_end[k + 1]
        mx, my = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2
        trail += [p, (mx - 2.6, my - 1.0)]
    trail.append(base1)
    poly = [P(*base0)] + [P(*q) for q in lead] + [P(*q) for q in trail]
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), fill=(206, 140, 58, 255))
    lay = new(); ld = ImageDraw.Draw(lay)
    for q in rays_end[:-1]:
        x, y = P(*q); ld.ellipse(sc([(x - 4.5, y - 4.5), (x + 4.5, y + 4.5)]), fill=(40, 22, 14, 230))
    x, y = P(*tip); ld.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(30, 16, 10, 240))
    m = Image.new('L', lay.size, 0); ImageDraw.Draw(m).polygon(sc(poly), fill=255)
    lay = lay.filter(ImageFilter.GaussianBlur(2 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for k, q in enumerate(rays_end[:-1]):                              # the rays, from along the base out to the edge
        b = (L * 0.08 + L * 0.42 * k / n, 0)
        d.line(sc([P(*b), P(b[0] + (q[0] - b[0]) * 0.94, b[1] + (q[1] - b[1]) * 0.94)]), fill=(110, 56, 22, 255), width=max(1, int(0.9 * S)))
    d.polygon(sc(poly), outline=OL, width=int(1.1 * S))
    hx, hy = P(L * 0.25, -L * 0.3)
    d.line(sc([(hx - 3 * ca, hy - 3 * sa), P(L * 0.35, -L * 0.6)]), fill=(255, 220, 160, 170), width=int(1.4 * S))
    for _ in range(12):
        t = rnd.uniform(0.1, 0.8); u = rnd.uniform(0.15, 0.7)
        x, y = P(L * (0.1 + 0.5 * u + 0.3 * t), -L * 0.7 * t)
        d.rectangle(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(250, 246, 236, 255))
    d.line(sc([P(*base0), P(*base1)]), fill=(232, 200, 150, 255), width=int(1.6 * S))     # the cut base, pale


def cup(im, cx, cy, r):
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), fill=(236, 232, 220, 255), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(cx - r * 0.78, cy - r * 0.62), (cx + r * 0.78, cy + r * 0.62)]), fill=(214, 166, 84, 255), outline=(150, 140, 120, 255))      # the sake gone amber
    # a little blue flame flickering off the top
    fl = new(); fd = ImageDraw.Draw(fl)
    for k, (dx, h) in enumerate([(-5, 12), (0, 17), (5, 11)]):
        fd.polygon(sc([(cx + dx - 3, cy + 2), (cx + dx, cy - h), (cx + dx + 3, cy + 2)]), fill=(90, 150, 255, 235))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(1.0 * S)))
    fl2 = new(); f2 = ImageDraw.Draw(fl2)
    for dx, h in [(-5, 6), (0, 9), (5, 5)]:
        f2.polygon(sc([(cx + dx - 1.2, cy + 1), (cx + dx, cy - h), (cx + dx + 1.2, cy + 1)]), fill=(220, 240, 255, 220))
    im.alpha_composite(fl2.filter(ImageFilter.GaussianBlur(0.6 * S)))


im = new()
shadow(im, [(14, 48), (116, 102)])
fin(im, 18, 84, 44, -0.15)
fin(im, 46, 96, 38, 0.2)
cup(im, 96, 72, 16)
out = im.resize((128, 128), Image.LANCZOS)
out.save(os.path.join(T, 'Cooking', 'LeviathanFin.png'))
print('ok')
