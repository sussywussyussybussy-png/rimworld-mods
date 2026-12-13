# Leviathan bushi (PitLeviathanDishes.Shave). 128x128, in the cooking art's manner: thick dark outlines, flat colour
# with a highlight.
#   Cooking/LeviathanBushi.png   two blocks of leviathan smoked and dried hard as wood, boat-shaped, near black, dusted
#                                with the grey-blue bloom that cures them; one cut open to a dark-red face where it has
#                                been shaved, and a heap of curled shavings beside, thin as paper, pink-brown and lit
#   python art_bushi.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
rnd = random.Random(4190)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def block(im, cx, cy, L, W, ang, cut=False):
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (cx + ca * u - sa * v, cy + sa * u + ca * v)
    pts = []
    for k in range(25):
        t = k / 24.0
        u = -L / 2 + L * t
        pts.append(P(u, -W / 2 * math.sin(math.pi * (0.08 + 0.84 * t)) ** 0.6))
    for k in range(25):
        t = 1 - k / 24.0
        u = -L / 2 + L * t
        pts.append(P(u, W / 2 * math.sin(math.pi * (0.08 + 0.84 * t)) ** 0.6))
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=(52, 34, 28, 255), outline=OL)
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    # the bloom: grey-blue dust in patches
    lay = new(); ld = ImageDraw.Draw(lay)
    for _ in range(26):
        u, v = rnd.uniform(-L / 2, L / 2), rnd.uniform(-W / 2, W / 2)
        x, y = P(u, v); r = rnd.uniform(1.0, 2.6)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(140, 150, 160, rnd.randint(40, 90)))
    lay = lay.filter(ImageFilter.GaussianBlur(0.8 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the grain: long lines along it, hard as wood
    for k in (-0.25, 0.0, 0.22):
        d.line(sc([P(-L * 0.4, W * k), P(0, W * k * 1.1), P(L * 0.4, W * k)]), fill=(30, 20, 18, 200), width=int(0.6 * S))
    d.line(sc([P(-L * 0.38, -W * 0.36), P(0, -W * 0.44), P(L * 0.38, -W * 0.36)]), fill=(120, 96, 84, 220), width=int(1.0 * S))
    if cut:
        # shaved flat along the top: a long dark-red face, the plane's strokes across it
        face = [P(-L * 0.05, -W * 0.18), P(L * 0.36, -W * 0.3), P(L * 0.4, -W * 0.05), P(L * 0.36, W * 0.12), P(-L * 0.05, W * 0.05)]
        d.polygon(sc(face), fill=(140, 52, 46, 255), outline=OL)
        for k in range(5):
            t = (k + 0.5) / 5.0
            u = -L * 0.05 + L * 0.41 * t
            d.line(sc([P(u, -W * 0.2), P(u + 1.5, W * 0.06)]), fill=(186, 90, 78, 220), width=int(0.6 * S))
        d.line(sc([P(-L * 0.03, -W * 0.15), P(L * 0.34, -W * 0.26)]), fill=(214, 130, 116, 255), width=int(0.8 * S))


def curl(d, x, y, r, a):
    # a shaving: a broad flake thin as paper, wavy at the edge, pale pink-brown, half curled over on itself
    col = rnd.choice([(236, 184, 160, 255), (226, 166, 140, 255), (244, 202, 178, 255)])
    th0 = math.radians(a)
    pts = []
    for k in range(24):
        t = 2 * math.pi * k / 24
        rr = r * (1 + 0.18 * math.sin(t * 5 + a)) * (0.55 if math.cos(t) < 0 else 1.0)
        pts.append((x + math.cos(t + th0) * rr, y + math.sin(t + th0) * rr * 0.62))
    d.polygon(sc(pts), fill=col, outline=OL)
    fx, fy = x - math.cos(th0) * r * 0.2, y - math.sin(th0) * r * 0.12
    d.chord(sc([(fx - r * 0.5, fy - r * 0.3), (fx + r * 0.5, fy + r * 0.3)]), a + 20, a + 200, fill=(196, 128, 108, 255), outline=OL)
    d.line(sc([(x + math.cos(th0 + 0.4) * r * 0.2, y + math.sin(th0 + 0.4) * r * 0.1), (x + math.cos(th0) * r * 0.8, y + math.sin(th0) * r * 0.45)]), fill=(255, 230, 214, 255), width=int(0.7 * S))


im = new()
shadow(im, [(16, 70), (112, 108)])
block(im, 50, 66, 70, 22, -0.35)
block(im, 66, 86, 66, 20, 0.12, cut=True)
d = ImageDraw.Draw(im)
for _ in range(8):
    curl(d, rnd.uniform(86, 112), rnd.uniform(92, 112), rnd.uniform(5.5, 8), rnd.uniform(0, 360))
out = im.resize((128, 128), Image.LANCZOS)
out.save(os.path.join(T, 'Cooking', 'LeviathanBushi.png'))
print('ok')
