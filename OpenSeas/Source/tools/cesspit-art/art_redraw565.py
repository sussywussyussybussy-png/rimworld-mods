# Redraw 565: three drowned-layer creatures still drawn as land animals on a fish's tail. The cloud ankylosaurus of
# the drowned sky (now a low, broad armoured fish: a boxfish's plated body heaped with puffy cloud-white knobs, a
# small beaked head with gill slits, broad paddle fins where its legs were, and its bony club grown into the middle of
# a fanned tail fin), the storm raptor of the drowned sky (now a lean storm-black eel-raptor barred with yellow
# lightning: a long toothed snout, a crest of raptor feathers grown into a ragged dorsal fin, no legs, and the sickle
# claw become a hooked spine on each pelvic fin; a long tail running out into a fin fringe) and the mosaic quail of the
# drowned hall (now a round, puffer-plump quail-fish tiled all over with little square scales in rust, cream, slate
# and ochre, the quail's topknot a curled dorsal plume, a short stout beak-mouth and a fanned tail).
#   python art_redraw565.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def lw(w): return max(1, int(w * S))


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def body_of(spine, ws, nose=0.12):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot, poly(top, bot)


def shaded(body, top, bot, col, dark, light, blur=5):
    out = outlined(layer_poly(body, col), 1.0)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=dark, width=int(11 * S)); sd.line(sc(bot), fill=light, width=int(11 * S))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return out


def flecks(out, body, rnd, n, cols, box, rmin=0.8, rmax=2.0):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y, r = rnd.uniform(x0, x1), rnd.uniform(y0, y1), rnd.uniform(rmin, rmax)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(l, body))




def fan(d, x, y, a0, a1, r, col, ray, step=8):
    """A soft rounded fin from (x,y), spread from angle a0 to a1 (degrees), rayed."""
    pts = [(x, y)] + [(x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 4)]
    d.polygon(sc(pts), fill=col, outline=OL)
    a = a0 + 3
    while a < a1:
        d.line(sc([(x, y), (x + r * 0.94 * math.cos(math.radians(a)), y + r * 0.94 * math.sin(math.radians(a)))]), fill=ray, width=lw(0.6))
        a += step

# ---------------- the cloud ankylosaurus
CW, CWD, CWL = (226, 230, 238, 255), (150, 158, 176, 255), (250, 252, 255, 255)
KNOB, KNOBD = (248, 250, 255, 255), (186, 194, 210, 255)


def cloudknob(d, x, y, r):
    for (dx, dy, k) in ((-r * 0.5, 0.2 * r, 0.7), (r * 0.5, 0.2 * r, 0.7), (0, -0.2 * r, 0.85)):
        rr = r * k
        d.ellipse(sc([(x + dx - rr, y + dy - rr), (x + dx + rr, y + dy + rr)]), fill=KNOB, outline=KNOBD)


def cloud_side(rnd):
    spine = [(196 - t * 6.2, 118) for t in range(26)]
    ws = [26, 40, 46, 46, 40, 26, 14, 10]
    top, bot, body = body_of(spine, ws, 0.1)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    tx, ty = spine[-1]
    bd.polygon(sc([(tx + 8, ty - 3), (tx - 18, ty - 26), (tx - 26, ty - 22), (tx - 14, ty), (tx - 26, ty + 22), (tx - 18, ty + 26), (tx + 8, ty + 3)]), fill=CWD)  # the tail fan
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(6):
        d.line(sc([(tx + 4, ty), (tx - 24, ty - 22 + k * 9)]), fill=(120, 128, 146, 255), width=lw(0.7))
    out = shaded(body, top, bot, CW, CWD, CWL)
    pl = new(); pd = ImageDraw.Draw(pl)                                                              # the boxfish plates
    for x in range(40, 190, 12):
        for y in range(98, 142, 10):
            pd.polygon(sc([(x + (y // 10 % 2) * 6, y), (x + 6 + (y // 10 % 2) * 6, y - 4), (x + 12 + (y // 10 % 2) * 6, y), (x + 6 + (y // 10 % 2) * 6, y + 4)]), outline=(176, 184, 202, 255))
    out.alpha_composite(clip_to(pl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i, x in enumerate(range(52, 176, 13)):                                                      # the cloud knobs along the back, big and puffy
        y = at(top, x)[1]
        cloudknob(d, x, y + 2, 6.5 + 2.5 * math.sin(i * 1.3) ** 2)
    for x in range(60, 170, 18):
        cloudknob(d, x + 6, at(top, x + 6)[1] + 14, 3.2)
    # the club, set in the middle of the tail fan
    d.ellipse(sc([(tx - 14, ty - 9), (tx + 4, ty + 9)]), fill=CW, outline=OL)
    cloudknob(d, tx - 5, ty - 1, 5)
    # the near paddles
    for x0 in (150, 84):
        fan(d, x0 + 6, 134, 112, 160, 20, CWD, (120, 128, 146, 255))
    for x0 in (160, 94):
        fan(d, x0, 136, 100, 150, 22, CW, CWD)
    nx, ny = spine[0]
    d.polygon(sc([(nx + 2, ny - 2), (nx + 12, ny + 2), (nx + 2, ny + 8)]), fill=(150, 150, 160, 255), outline=OL)   # the beak
    eye(d, nx - 10, ny - 6, 2.8, iris=(40, 40, 60, 255))
    for k in range(3):
        d.line(sc(spline([(nx - 20 - k * 4, ny - 6), (nx - 22 - k * 4, ny + 2), (nx - 20 - k * 4, ny + 10)], 6)), fill=CWD, width=lw(1.0))
    return im


def cloud_top(rnd):
    cx = 112
    spine = [(cx, 40 + t * 5.4) for t in range(26)]
    ws = [30, 56, 66, 64, 54, 32, 14, 10]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    tl = spine[-1]
    bd.polygon(sc([(cx - 4, tl[1] - 4), (cx - 26, tl[1] + 22), (cx - 18, tl[1] + 26), (cx, tl[1] + 10), (cx + 18, tl[1] + 26), (cx + 26, tl[1] + 22), (cx + 4, tl[1] - 4)]), fill=CWD)
    im.alpha_composite(outlined(back, 0.9))
    dd = ImageDraw.Draw(im)
    for y in (76, 134):
        fan(dd, cx + 26, y, -20, 50, 28, CW, CWD)
        fan(dd, cx - 26, y, 130, 200, 28, CW, CWD)
    out = outlined(layer_poly(body, CW), 1.0)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 50), (cx, 170)]), fill=CWD, width=int(10 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for y in range(64, 170, 12):
        w = max(3, at([(q[1], abs(q[0] - cx)) for q in top], y)[1] - 8)
        for x in (cx - w * 0.55, cx, cx + w * 0.55):
            cloudknob(d, x, y, 4.5 if x == cx else 3.6)
    d.ellipse(sc([(cx - 9, tl[1] - 4), (cx + 9, tl[1] + 12)]), fill=CW, outline=OL)
    cloudknob(d, cx, tl[1] + 4, 5)
    d.polygon(sc([(cx - 5, 44), (cx, 36), (cx + 5, 44)]), fill=(150, 150, 160, 255), outline=OL)
    for s in (-1, 1): eye(d, cx + s * 11, 52, 2.4, iris=(40, 40, 60, 255))
    return im


# ---------------- the storm raptor
ST, STD, STL = (40, 42, 52, 255), (18, 18, 24, 255), (84, 88, 104, 255)
BOLT = (250, 214, 60, 255)


def bolt(d, x, y, h, w=1.2):
    d.line(sc([(x, y), (x + 3, y + h * 0.4), (x - 1, y + h * 0.5), (x + 2, y + h)]), fill=BOLT, width=lw(w))


def storm_side(rnd):
    spine = [(200 - t * 7.2, 110 + 6 * math.sin(t / 25.0 * math.pi * 1.2)) for t in range(26)]
    ws = [16, 26, 30, 28, 22, 14, 7, 3]
    top, bot, body = body_of(spine, ws, 0.18)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    # the fin fringe all down the tail
    n2 = len(top) - len(top) // 2
    ft = [(x - 2, y - 2 - 7 * math.sin(math.pi * (i + 1) / (n2 + 1)) ** 0.5) for i, (x, y) in enumerate(top[len(top) // 2:])]
    fb = [(x - 2, y + 2 + 7 * math.sin(math.pi * (i + 1) / (n2 + 1)) ** 0.5) for i, (x, y) in enumerate(bot[len(bot) // 2:])]
    bd.polygon(sc(top[len(top) // 2:] + ft[::-1]), fill=STL)
    bd.polygon(sc(bot[len(bot) // 2:] + fb[::-1]), fill=STL)
    tx, ty = spine[-1]
    bd.polygon(sc([(tx + 8, ty - 7), (tx - 20, ty + 1), (tx + 8, ty + 9)]), fill=STL)
    bd.polygon(sc([(130, 122), (116, 148), (124, 150), (140, 126)]), fill=STD)                         # the far pelvic fin
    im.alpha_composite(outlined(back, 0.8))
    d = ImageDraw.Draw(im)
    for (a, b) in list(zip(top[len(top) // 2:], ft))[::2] + list(zip(bot[len(bot) // 2:], fb))[::2]:
        d.line(sc([a, b]), fill=STD, width=lw(0.6))
    out = shaded(body, top, bot, ST, STD, STL)
    lb = new(); ld = ImageDraw.Draw(lb)
    for x in range(40, 186, 14):                                                                     # lightning bars
        y = at(top, x)[1]
        bolt(ld, x, y + 2, at(bot, x)[1] - y - 4, 1.4)
    out.alpha_composite(clip_to(lb, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the feather crest grown into a ragged dorsal fin
    for i, x in enumerate(range(118, 188, 6)):
        y = at(top, x)[1]
        h = 12 + 6 * math.sin(i / 11 * math.pi)
        d.polygon(sc([(x - 3, y + 1), (x - 7, y - h), (x + 1, y - h * 0.8), (x + 3, y + 1)]), fill=ST if i % 2 else STD, outline=OL)
        d.line(sc([(x - 2, y), (x - 5, y - h + 2)]), fill=BOLT if i % 3 == 0 else STL, width=lw(0.6))
    # the near pelvic fin with its sickle claw
    pf = [(150, 122), (132, 150), (142, 152), (160, 126)]
    d.polygon(sc(pf), fill=ST, outline=OL)
    for k in range(3): d.line(sc([(152, 124), (134 + k * 4, 150)]), fill=STL, width=lw(0.6))
    d.arc(sc([(126, 140), (142, 160)]), 120, 260, fill=(230, 226, 214, 255), width=lw(2.2))           # the sickle
    d.polygon(sc([(127, 150), (131, 160), (134, 152)]), fill=(230, 226, 214, 255), outline=OL)
    # the long toothed snout
    nx, ny = spine[0]
    d.line(sc([(nx - 22, ny + 3), (nx + 6, ny + 2)]), fill=OL, width=lw(1.2))
    for k in range(7):
        x = nx - 20 + k * 3.8
        d.polygon(sc([(x, ny + 2), (x + 1.2, ny + 5), (x + 2.4, ny + 2)]), fill=(240, 236, 224, 255))
    eye(d, nx - 24, ny - 5, 2.8, iris=BOLT)
    for k in range(3):
        d.line(sc(spline([(nx - 34 - k * 4, ny - 6), (nx - 36 - k * 4, ny + 1), (nx - 34 - k * 4, ny + 8)], 6)), fill=STL, width=lw(1.0))
    return im


def storm_top(rnd):
    cx = 112
    spine = [(cx + 4 * math.sin(t / 25 * math.pi * 2), 18 + t * 7.4) for t in range(26)]
    ws = [12, 22, 26, 24, 18, 12, 6, 3]
    top, bot = nosed(spine, ws, 0.18)
    body = poly(top, bot)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 10, 66), (cx + s * 40, 80), (cx + s * 40, 88), (cx + s * 10, 80)]), fill=STD)   # pectorals
        bd.polygon(sc([(cx + s * 9, 104), (cx + s * 30, 120), (cx + s * 26, 126), (cx + s * 8, 114)]), fill=STD) # pelvics
    tl = spine[-1]
    bd.polygon(sc([(cx - 3, tl[1] - 40), (cx - 8, tl[1] - 10), (cx, tl[1] + 10), (cx + 8, tl[1] - 10), (cx + 3, tl[1] - 40)]), fill=STL)
    im.alpha_composite(outlined(back, 0.8))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.arc(sc([(cx + s * 27 - 5, 118), (cx + s * 27 + 5, 130)]), 90 - s * 90 - 60, 90 - s * 90 + 60, fill=(230, 226, 214, 255), width=lw(1.8))
    out = outlined(layer_poly(body, ST), 1.0)
    lb = new(); ld = ImageDraw.Draw(lb)
    for y in range(40, 190, 12):
        ld.line(sc([(cx - 12, y), (cx - 3, y + 3), (cx + 2, y - 1), (cx + 12, y + 3)]), fill=BOLT, width=lw(1.2))
    out.alpha_composite(clip_to(lb, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for y in range(52, 120, 6):
        d.line(sc([(cx, y), (cx + (3 if y % 12 else -3), y + 6)]), fill=STD, width=lw(1.6))
    for s in (-1, 1): eye(d, cx + s * 6, 28, 2.0, iris=BOLT)
    return im


# ---------------- the mosaic quail
MQ = [(176, 84, 52, 255), (236, 222, 190, 255), (96, 106, 120, 255), (204, 150, 60, 255)]
MQD, MQL = (90, 60, 44, 255), (236, 222, 190, 255)


def tiles(out, body, rnd, box, size=4.2):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    y = y0
    while y < y1:
        x = x0
        while x < x1:
            d.rectangle(sc([(x + 0.3, y + 0.3), (x + size - 0.3, y + size - 0.3)]), fill=rnd.choice(MQ), outline=(60, 44, 36, 255))
            x += size
        y += size
    out.alpha_composite(clip_to(l, body))


def quail_side(rnd):
    cx, cy = 116, 118
    body = blob(cx, cy, 40, 30, 60)
    top = [p for p in body if p[1] < cy]; bot = [p for p in body if p[1] >= cy]
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(cx - 36, cy - 4), (cx - 62, cy - 24), (cx - 66, cy - 6), (cx - 66, cy + 8), (cx - 62, cy + 24), (cx - 36, cy + 6)]), fill=MQD)   # the fanned tail
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(7):
        d.line(sc([(cx - 38, cy), (cx - 64, cy - 22 + k * 7.3)]), fill=(140, 100, 70, 255), width=lw(0.8))
    out = outlined(layer_poly(body, MQ[1]), 1.0)
    tiles(out, body, rnd, (cx - 42, cy - 32, cx + 42, cy + 32))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 30, cy + 10), (cx + 34, cy + 40)]), fill=(250, 240, 220, 150))
    sd.ellipse(sc([(cx - 34, cy - 40), (cx + 30, cy - 14)]), fill=(40, 30, 24, 90))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the topknot become a curled dorsal plume
    d.line(sc(spline([(cx + 18, cy - 28), (cx + 20, cy - 44), (cx + 28, cy - 50), (cx + 32, cy - 44)], 10)), fill=OL, width=lw(2.2))
    d.polygon(sc(spline([(cx + 30, cy - 46), (cx + 38, cy - 48), (cx + 40, cy - 40), (cx + 33, cy - 38)], 6)), fill=MQ[0], outline=OL)
    # the face: a stout short beak-mouth, the quail's eye stripe, gill slits
    d.polygon(sc([(cx + 38, cy - 6), (cx + 50, cy - 2), (cx + 38, cy + 4)]), fill=(70, 60, 54, 255), outline=OL)
    d.line(sc([(cx + 20, cy - 14), (cx + 40, cy - 10)]), fill=MQL, width=lw(2))
    eye(d, cx + 30, cy - 10, 3.2, iris=(30, 20, 14, 255))
    for k in range(3):
        d.line(sc(spline([(cx + 16 - k * 4, cy - 8), (cx + 14 - k * 4, cy + 2), (cx + 16 - k * 4, cy + 12)], 6)), fill=MQD, width=lw(1.0))
    fan(d, cx + 8, cy + 4, 140, 200, 24, MQ[3], MQD)
    fan(d, cx + 8, cy + 24, 95, 140, 18, MQ[0], MQD)
    return im


def quail_top(rnd):
    cx, cy = 112, 118
    body = blob(cx, cy, 30, 40, 60)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(cx - 4, cy + 34), (cx - 26, cy + 64), (cx, cy + 58), (cx + 26, cy + 64), (cx + 4, cy + 34)]), fill=MQD)
    im.alpha_composite(outlined(back, 0.9))
    dd = ImageDraw.Draw(im)
    fan(dd, cx + 24, cy - 4, -30, 40, 22, MQ[3], MQD)
    fan(dd, cx - 24, cy - 4, 140, 210, 22, MQ[3], MQD)
    out = outlined(layer_poly(body, MQ[1]), 1.0)
    tiles(out, body, rnd, (cx - 32, cy - 42, cx + 32, cy + 42))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 5, cy - 38), (cx, cy - 48), (cx + 5, cy - 38)]), fill=(70, 60, 54, 255), outline=OL)
    for s in (-1, 1): eye(d, cx + s * 14, cy - 26, 2.6, iris=(30, 20, 14, 255))
    d.ellipse(sc([(cx - 3.5, cy - 22), (cx + 3.5, cy - 15)]), fill=MQ[0], outline=OL)                 # the plume's knob, from above
    return im


save_all('Fish_Pit_CloudWhale', cloud_side(random.Random(5651)), cloud_top(random.Random(5651)))
save_all('Fish_Pit_StormEel', storm_side(random.Random(5652)), storm_top(random.Random(5652)))
save_all('Fish_Pit_MosaicFish', quail_side(random.Random(5653)), quail_top(random.Random(5653)))
print('ok')
