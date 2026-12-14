# The Skyhorn (PitSkyhorn.cs), the aurora shelf's leviathan: a narwhal as long as a ship, slate grey mottled white like
# old ice, a rounded melon of a head, small flippers, broad flukes, and out of its upper lip a spiral tusk three men
# long glowing the aurora's green, the light running up it in bands; its tusk upright in an iron shoe as a trophy
# (OS_PitSkyhornTusk), and its two dishes, seared skyhorn (thin slices of dark loin, seared brown at the edges and red in
# the middle, fanned on slate with grated radish and a pool of citrus soy) and skyhorn muktuk (cubes of mottled grey
# skin over pink-white fat, set out on ice).
#   python art_skyhorn.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SL, SLD, SLL = (124, 134, 148, 255), (70, 78, 92, 255), (206, 214, 222, 255)
SPOT = (226, 232, 238, 255)
IV, IVD = (238, 230, 206, 255), (176, 164, 132, 255)
AUR, AURG = (120, 255, 170, 255), (110, 255, 160, 150)


def tusk(im, x0, y0, x1, y1, w0, rnd, glow=True):
    """A spiral tusk from (x0,y0) to the tip (x1,y1): an ivory cone with its twist drawn in, glowing green in bands."""
    L = math.hypot(x1 - x0, y1 - y0)
    ux, uy = (x1 - x0) / L, (y1 - y0) / L
    nx, ny = -uy, ux
    if glow:
        g = new(); gd = ImageDraw.Draw(g)
        gd.line(sc([(x0, y0), (x1, y1)]), fill=AURG, width=int(w0 * 2.6 * S))
        im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    cone = [(x0 + nx * w0 / 2, y0 + ny * w0 / 2), (x1, y1), (x0 - nx * w0 / 2, y0 - ny * w0 / 2)]
    c = new(); ImageDraw.Draw(c).polygon(sc(cone), fill=IV)
    im.alpha_composite(outlined(c, 0.8))
    d = ImageDraw.Draw(im)
    n = int(L / 4.2)
    for k in range(n):                                                    # the twist: slanting grooves along it
        t = (k + 0.5) / n
        w = w0 * (1 - t) / 2
        cx, cy = x0 + ux * L * t, y0 + uy * L * t
        a = (cx + nx * w - ux * 2.2, cy + ny * w - uy * 2.2)
        b = (cx - nx * w + ux * 2.2, cy - ny * w + uy * 2.2)
        col = AUR if glow and k % 3 == rnd.randint(0, 2) else IVD
        d.line(sc([a, b]), fill=col, width=max(1, int((1.1 if col == AUR else 0.8) * S)))
    if glow:
        for k in range(5):                                                # the light running up it
            t = 0.12 + k * 0.18
            glowdot(im, x0 + ux * L * t, y0 + uy * L * t, w0 * (1 - t) * 0.8 + 1.2, (150, 255, 190, 120), 2)


def skyhorn_side(rnd):
    # head to the right: spine from the tail stock (left) to the melon (right)
    spine = [(16 + t * 4.4, 120 - math.sin(t / 29 * math.pi) * 4) for t in range(30)]
    ws = [10, 24, 40, 50, 54, 52, 46]
    top, bot = tubei(spine, ws)
    # the melon: round off the head end
    hx, hy = spine[-1]
    head = blob(hx - 4, hy, 14, 23, 40)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(22, 116), (6, 100), (0, 104), (10, 120), (0, 136), (6, 140), (22, 124)]), fill=SLD)      # the flukes
    fd.polygon(sc([(116, 134), (126, 136), (116, 154), (106, 152)]), fill=SLD)                                   # the far flipper
    im = new()
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); bd = ImageDraw.Draw(b); bd.polygon(sc(body), fill=SL); bd.polygon(sc(head), fill=SL)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=SLD, width=int(12 * S)); sd.line(sc(bot), fill=SLL, width=int(14 * S))
    shape = body + []
    m = Image.new('L', im.size, 0); md = ImageDraw.Draw(m); md.polygon(sc(body), fill=255); md.polygon(sc(head), fill=255)
    sh = sh.filter(ImageFilter.GaussianBlur(5 * S)); sh.putalpha(ImageChops.multiply(sh.split()[3], m)); im.alpha_composite(sh)
    # mottled white like old ice, thicker towards the belly and the head
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(110):
        x = rnd.uniform(22, 160); y = rnd.uniform(98, 144)
        r = rnd.uniform(1.0, 2.8)
        spd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=SPOT if rnd.random() < 0.82 else (60, 66, 80, 170))
    sp.putalpha(ImageChops.multiply(sp.split()[3], m)); im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(44, 99), (80, 97), (118, 99)], 6)), fill=SLD, width=int(1.4 * S))                    # the dorsal ridge
    for k in range(7):
        x = 54 + k * 8
        d.polygon(sc([(x - 2, 97.5), (x, 94.5), (x + 2, 97.5)]), fill=SLD)
    flip = [(122, 134), (134, 136), (126, 158), (114, 154)]
    d.polygon(sc(flip), fill=SL, outline=OL)                                                                    # the near flipper
    d.line(sc([(148, 132), (160, 130), (164, 126)]), fill=OL, width=int(1.2 * S))                              # the small mouth
    d.ellipse(sc([(144, 117), (149, 122)]), fill=(20, 20, 26, 255), outline=OL)                                 # the eye
    d.ellipse(sc([(145, 118), (146.6, 119.6)]), fill=(230, 240, 250, 255))
    tusk(im, 160, 114, 222, 102, 6.4, rnd)
    for _ in range(12):                                                    # the light it swims in, falling off it
        x, y = rnd.uniform(10, 200), rnd.uniform(70, 160)
        glowdot(im, x, y, 1.2, (150, 255, 190, 140), 0.8)
    return im


def skyhorn_top(rnd):
    L = 150
    fins = [[(112, 182), (78, 200), (82, 206), (112, 194), (142, 206), (146, 200)],                       # the flukes
            [(96, 80), (72, 96), (76, 102), (98, 90)], [(128, 80), (152, 96), (148, 102), (126, 90)]]     # the flippers
    body = top_fish(L, [22, 40, 46, 44, 34, 18, 8], SL, SLD, fins, rnd)
    im = new(); im.alpha_composite(body, (0, 26 * S))
    m = im.split()[3]
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(80):
        x = rnd.uniform(86, 138); y = rnd.uniform(60, 206)
        r = rnd.uniform(1.0, 2.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPOT if rnd.random() < 0.82 else (60, 66, 80, 170))
    sp.putalpha(ImageChops.multiply(sp.split()[3], m.point(lambda v: 255 if v > 200 else 0)))
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 13 - 2, 70), (112 + s * 13 + 2, 74)]), fill=(20, 20, 26, 255), outline=OL)
    d.line(sc([(112, 90), (112, 160)]), fill=SLD, width=int(1.2 * S))                                         # the ridge
    tusk(im, 111, 56, 104, 2, 6.0, rnd)
    return im


def tusk_trophy():
    rnd = random.Random(9311)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(34, 108), (94, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(44, 118), (84, 118), (78, 106), (50, 106)]), fill=(70, 72, 78, 255), outline=OL)           # the iron shoe
    d.rectangle(sc([(52, 96), (76, 107)]), fill=(90, 92, 98, 255), outline=OL)
    for x in (56, 64, 72): d.ellipse(sc([(x - 1.4, 100), (x + 1.4, 103)]), fill=(150, 150, 156, 255))
    # the tusk, upright and leaning a little, drawn on the trophy's own small canvas
    tusk(im, 64, 98, 70, 4, 11, rnd)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def tataki():
    rnd = random.Random(9312)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 40), (122, 116)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(10, 44), (116, 36), (120, 106), (14, 114)]), fill=(58, 62, 70, 255), outline=OL)           # the slate
    for _ in range(30):
        x, y = rnd.uniform(16, 112), rnd.uniform(44, 106)
        d.line(sc([(x, y), (x + rnd.uniform(3, 8), y + rnd.uniform(-1, 1))]), fill=(72, 78, 86, 255), width=max(1, int(0.7 * S)))
    for k in range(7):                                                    # the slices, fanned: seared brown rims, deep red middles
        cx, cy = 30 + k * 9, 76 - k * 1.2
        a = -0.5 + k * 0.08
        pts = blob(cx, cy, 8, 17, 30)
        pts = [(cx + (x - cx) * math.cos(a) - (y - cy) * math.sin(a), cy + (x - cx) * math.sin(a) + (y - cy) * math.cos(a)) for (x, y) in pts]
        d.polygon(sc(pts), fill=(96, 56, 34, 255), outline=OL)
        inner = [(cx + (x - cx) * 0.72, cy + (y - cy) * 0.82) for (x, y) in pts]
        d.polygon(sc(inner), fill=(150, 30, 44, 255))
        inner2 = [(cx + (x - cx) * 0.45, cy + (y - cy) * 0.6) for (x, y) in pts]
        d.polygon(sc(inner2), fill=(176, 44, 60, 255))
    d.ellipse(sc([(90, 50), (110, 66)]), fill=(244, 244, 236, 255), outline=OL)                              # the grated radish
    for _ in range(14):
        x, y = rnd.uniform(93, 107), rnd.uniform(52, 64)
        d.line(sc([(x, y), (x + 2, y + 1)]), fill=(220, 220, 210, 255), width=max(1, int(0.7 * S)))
    d.ellipse(sc([(90, 80), (112, 98)]), fill=(80, 40, 20, 255), outline=OL)                                 # the citrus soy
    d.ellipse(sc([(94, 83), (100, 87)]), fill=(150, 90, 50, 255))
    d.ellipse(sc([(103, 88), (107, 92)]), fill=(250, 210, 80, 255))
    dsave(im, 'SignatureSkyhorn')


def muktuk():
    rnd = random.Random(9313)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 44), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 40), (120, 116)]), fill=(226, 240, 248, 255), outline=(150, 180, 196, 255))            # the ice
    for _ in range(50):
        x, y = rnd.uniform(18, 110), rnd.uniform(50, 106)
        d.line(sc([(x, y), (x + 2, y - 1)]), fill=(255, 255, 255, 255), width=max(1, int(0.8 * S)))
    cubes = [(32, 62), (56, 58), (80, 60), (100, 68), (40, 84), (64, 82), (88, 88)]
    for (x, y) in sorted(cubes, key=lambda q: q[1]):                   # cubes: grey mottled skin on top, pink-white fat below
        s = 10
        d.polygon(sc([(x - s, y), (x, y - s * 0.5), (x + s, y), (x, y + s * 0.5)]), fill=SL, outline=OL)     # the skin face
        for _ in range(4):
            px, py = x + rnd.uniform(-4, 4), y + rnd.uniform(-1.6, 1.6)
            d.ellipse(sc([(px - 0.9, py - 0.6), (px + 0.9, py + 0.6)]), fill=SPOT)
        d.polygon(sc([(x - s, y), (x, y + s * 0.5), (x, y + s * 1.5), (x - s, y + s)]), fill=(246, 222, 214, 255), outline=OL)
        d.polygon(sc([(x, y + s * 0.5), (x + s, y), (x + s, y + s), (x, y + s * 1.5)]), fill=(226, 194, 186, 255), outline=OL)
        d.line(sc([(x - s, y + 1.4), (x, y + s * 0.5 + 1.4), (x + s, y + 1.4)]), fill=(40, 44, 54, 255), width=max(1, int(1.2 * S)))
    dsave(im, 'SignatureSkyhornMuktuk')


save_all('Fish_Pit_Skyhorn', skyhorn_side(random.Random(9310)), skyhorn_top(random.Random(9310)))
tusk_trophy().save(os.path.join(T, 'Cesspit', 'PitSkyhornTusk.png'))
tataki()
muktuk()
print('ok')
