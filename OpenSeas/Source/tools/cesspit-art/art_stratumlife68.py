# The stratum's new life, LXVIII (PitStratumLifeLXVIII.cs): four night creatures for natural places that had only
# four by night. The ember lanternshark of the twilight (a small dusky shark with big green eyes, its belly lit
# ember-orange with rows of light dots), the man-of-war fish of the bloom (a small silver fish blotched deep blue, a
# blue stinging thread of its host trailing under it), the amber sealing worm of the amber (a fat golden see-through
# bristleworm, its bristles beaded with resin) and the aurora sea angel of the aurora (a glass-clear sea angel with
# two little wings, green and violet glowing inside it).
#   python art_stratumlife68.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts_cols, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in pts_cols: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


# ---------------- the ember lanternshark
SK, SKD, SKL = (92, 74, 66, 255), (50, 40, 38, 255), (140, 118, 104, 255)
EMB, EMBL = (240, 120, 40, 255), (255, 210, 120, 255)


def shark_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 6.4, 112 + math.sin(t / 25 * 2.4) * 3) for t in range(26)]
    top, bot, body = body_of(spine, [26, 34, 34, 30, 22, 14, 9], 0.32)
    tx, ty = spine[-1]
    # the shark's tail, its upper lobe long
    d.polygon(sc([(tx + 6, ty - 4), (tx - 34, ty - 30), (tx - 24, ty - 2), (tx - 16, ty + 14), (tx + 6, ty + 4)]), fill=SKD, outline=OL)
    for x0, h in ((136, 30), (78, 22)):   # two dorsals, a spine before each
        y0 = at(top, x0)[1]
        d.polygon(sc([(x0 + 4, y0 + 2), (x0 - 6, y0 - h), (x0 - h * 0.9, y0 + 2)]), fill=SKD, outline=OL)
        d.line(sc([(x0 + 4, y0 + 1), (x0 + 1, y0 - h * 0.8)]), fill=(230, 220, 200, 255), width=lw(1.0))
    pec = [(156, at(bot, 156)[1] - 2), (122, at(bot, 150)[1] + 28), (136, at(bot, 140)[1] - 2)]
    d.polygon(sc(pec), fill=SKD, outline=OL)
    out = outlined(layer_poly(body, SK), 1.0)
    mottle(out, body, rnd, 26, [SKD[:3] + (110,), SKL[:3] + (80,)], 2, 4)
    # the ember belly: a glow under it, then rows of light dots
    soft(out, body, [([(60, 116), (200, 150)], EMB[:3] + (200,))], 5)
    dots = new(); dd = ImageDraw.Draw(dots)
    for row, off in ((0, 4), (1, 9), (2, 14)):
        for x in range(54 + row * 4, 186, 7):
            y = at(bot, x)[1] - off
            dd.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=EMBL)
    out.alpha_composite(clip_to(dots, body))
    im.alpha_composite(out)
    glow(im, [([(60, at(bot, 120)[1] - 4), (196, at(bot, 120)[1] + 16)], EMB[:3] + (90,))], 6)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    for k in range(5): d.line(sc([(hx - 40 - k * 4, hy - 6), (hx - 42 - k * 4, hy + 8)]), fill=SKD, width=lw(0.8))   # gill slits
    d.line(sc([(hx - 4, hy + 6), (hx - 20, hy + 8)]), fill=OL, width=lw(1.2))
    glow(im, [([(hx - 26, hy - 14), (hx - 10, hy + 2)], (120, 255, 150, 120))], 3)
    eye(ImageDraw.Draw(im), hx - 18, hy - 6, 6, iris=(60, 200, 110, 255))
    return im


def shark_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 10, 72), (cx + s * 48, 110), (cx + s * 12, 100)]), fill=SKD, outline=OL)
        d.polygon(sc([(cx + s * 6, 150), (cx + s * 18, 162), (cx + s * 6, 160)]), fill=SKD, outline=OL)
    d.polygon(sc([(cx - 4, 178), (cx + 6, 214), (cx + 2, 180)]), fill=SKD, outline=OL)
    spine = [(cx, 24 + t * 6.2) for t in range(26)]
    tp, bt = nosed(spine, [18, 26, 26, 22, 16, 10, 7], 0.32)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SK), 1.0)
    mottle(out, body, rnd, 22, [SKD[:3] + (110,), SKL[:3] + (80,)], 2, 4)
    out.alpha_composite(clip_to(new(), body))
    im.alpha_composite(out)
    glow(im, [([(cx - 16, 70), (cx + 16, 160)], EMB[:3] + (60,))], 5)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 70), (cx, 170)]), fill=SKD, width=lw(1.6))
    for y in (96, 132): d.line(sc([(cx, y), (cx, y + 10)]), fill=(230, 220, 200, 255), width=lw(1.4))
    for s in (-1, 1): eye(d, cx + s * 9, 40, 4.2, iris=(60, 200, 110, 255))
    return im


# ---------------- the man-of-war fish
MW, MWD, MWL = (196, 204, 214, 255), (120, 130, 146, 255), (240, 244, 250, 255)
BLU, BLUD = (40, 70, 170, 255), (20, 36, 110, 255)
FL = (150, 120, 220, 200)


def mow_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a stinging thread of its host, drifting under it
    pts = [(30, 170), (70, 156), (110, 172), (150, 158), (200, 168)]
    sp = spline(pts, 8)
    d.line(sc(sp), fill=FL, width=lw(2.4))
    for k in range(0, len(sp), 3):
        x, y = sp[k]; d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(90, 70, 200, 230))
    spine = [(178 - t * 4.6, 106) for t in range(26)]
    top, bot, body = body_of(spine, [34, 46, 46, 40, 30, 18, 10], 0.22)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 22, 30, BLUD, BLU, 9)
    dor = [(140, at(top, 140)[1] + 2)] + [(136 - k * 6, at(top, 136 - k * 6)[1] - 14 + k * 0.6) for k in range(10)] + [(76, at(top, 76)[1] + 2)]
    d.polygon(sc(dor), fill=BLUD, outline=OL)
    an = [(118, at(bot, 118)[1] - 2), (110, at(bot, 110)[1] + 12), (82, at(bot, 82)[1] + 10), (78, at(bot, 78)[1] - 2)]
    d.polygon(sc(an), fill=BLUD, outline=OL)
    pel = [(150, at(bot, 150)[1] - 2), (136, at(bot, 150)[1] + 18), (144, at(bot, 144)[1] - 2)]
    d.polygon(sc(pel), fill=BLUD, outline=OL)
    out = outlined(layer_poly(body, MW), 1.0)
    soft(out, body, [([(70, 80), (190, 100)], MWD[:3] + (140,)), ([(70, 108), (190, 134)], MWL[:3] + (160,))], 5)
    bl = new(); bd = ImageDraw.Draw(bl)
    for _ in range(9):   # the deep blue blotches
        x, y = rnd.uniform(78, 168), rnd.uniform(84, 128); r = rnd.uniform(5, 10)
        bd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BLU)
    out.alpha_composite(clip_to(bl.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    eye(d, hx - 14, hy - 5, 4.6, iris=(20, 30, 60, 255))
    d.arc(sc([(hx - 36, hy - 18), (hx - 18, hy + 18)]), 270, 90, fill=MWD, width=lw(1.2))
    fan(d, hx - 30, hy + 4, 110, 190, 18, MWL[:3] + (220,), MWD, 8)
    d.line(sc([(hx, hy + 2), (hx - 6, hy + 3)]), fill=OL, width=lw(1.0))
    return im


def mow_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    sp = spline([(cx + 40, 30), (cx + 50, 90), (cx + 34, 150), (cx + 52, 210)], 8)
    d.line(sc(sp), fill=FL, width=lw(2.4))
    for k in range(0, len(sp), 3):
        x, y = sp[k]; d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(90, 70, 200, 230))
    for s in (-1, 1): fan(d, cx + s * 12, 76, 180 if s < 0 else -30, 210 if s < 0 else 0, 22, MWL[:3] + (220,), MWD, 8)
    d.polygon(sc([(cx, 160), (cx - 20, 196), (cx, 186), (cx + 20, 196)]), fill=BLUD, outline=OL)
    spine = [(cx, 40 + t * 4.8) for t in range(26)]
    tp, bt = nosed(spine, [20, 28, 26, 20, 14, 8, 6], 0.22)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, MW), 1.0)
    bl = new(); bd = ImageDraw.Draw(bl)
    for _ in range(7):
        x, y = rnd.uniform(cx - 12, cx + 12), rnd.uniform(66, 150); r = rnd.uniform(4, 7)
        bd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BLU)
    out.alpha_composite(clip_to(bl.filter(ImageFilter.GaussianBlur(1 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 70), (cx, 156)]), fill=BLUD, width=lw(2.0))
    for s in (-1, 1): eye(d, cx + s * 9, 54, 3.6, iris=(20, 30, 60, 255))
    return im


# ---------------- the amber sealing worm
AM, AMD, AML = (226, 160, 50, 210), (170, 100, 30, 240), (255, 220, 130, 230)
RES = (255, 190, 70, 255)


def worm(d, im, spine, ws, rnd, top_view=False):
    top, bot = [], []
    n = len(spine)
    for i in range(n):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); w = ws[i]
        top.append((spine[i][0] + math.sin(a) * w, spine[i][1] - math.cos(a) * w))
        bot.append((spine[i][0] - math.sin(a) * w, spine[i][1] + math.cos(a) * w))
    # parapodia with their bristles, beaded with resin, on both sides
    for i in range(1, n - 1):
        for side, pts in ((-1, top), (1, bot)):
            x, y = pts[i]; cx, cy = spine[i]
            ux, uy = x - cx, y - cy; L = math.hypot(ux, uy) or 1; ux, uy = ux / L, uy / L
            px, py = x + ux * 5, y + uy * 5
            d.polygon(sc([(x - uy * 2.4, y + ux * 2.4), (px, py), (x + uy * 2.4, y - ux * 2.4)]), fill=AMD, outline=OL)
            for k in (-1, 0, 1):
                bx = px + (ux * 9 + uy * k * 4); by = py + (uy * 9 - ux * k * 4)
                d.line(sc([(px, py), (bx, by)]), fill=(250, 236, 200, 255), width=lw(0.6))
                if rnd.random() < 0.6:
                    d.ellipse(sc([(bx - 1.8, by - 1.8), (bx + 1.8, by + 1.8)]), fill=RES, outline=AMD)
    body = top + bot[::-1]
    out = layer_poly(body, AM)
    # the gut seen through it, and the plates
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spine[2:-2]), fill=(150, 70, 30, 170), width=lw(5))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    soft(out, body, [([(p[0] - 4, p[1] - 4), (p[0] + 4, p[1] + 2)], AML[:3] + (150,)) for p in top[::2]], 2)
    out = outlined(out, 1.0)
    pd = ImageDraw.Draw(out)
    for i in range(1, n - 1): pd.line(sc([top[i], bot[i]]), fill=AMD[:3] + (150,), width=lw(0.6))
    im.alpha_composite(out)
    return top, bot


def worm_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(30 + t * 7.2, 118 + math.sin(t / 22 * math.pi * 1.6) * 16) for t in range(23)]
    ws = [6 + 8 * math.sin(min(1, t / 22 * 1.15) * math.pi) ** 0.6 for t in range(23)]
    worm(d, im, spine, ws, rnd)
    d = ImageDraw.Draw(im)
    hx, hy = spine[-1]
    for a in (-0.6, -0.2, 0.3):   # the head's feelers
        d.line(sc([(hx, hy), (hx + math.cos(a) * 14, hy + math.sin(a) * 14)]), fill=AMD, width=lw(1.0))
    for k in (-1, 1): d.ellipse(sc([(hx - 4 - 1.4, hy + k * 3 - 1.4), (hx - 4 + 1.4, hy + k * 3 + 1.4)]), fill=OL)
    return im


def worm_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112 + math.sin(t / 22 * math.pi * 1.8) * 22, 206 - t * 8.2) for t in range(23)]
    ws = [6 + 9 * math.sin(min(1, t / 22 * 1.15) * math.pi) ** 0.6 for t in range(23)]
    worm(d, im, spine, ws, rnd)
    d = ImageDraw.Draw(im)
    hx, hy = spine[-1]
    for a in (-2.2, -1.57, -0.9):
        d.line(sc([(hx, hy), (hx + math.cos(a) * 14, hy + math.sin(a) * 14)]), fill=AMD, width=lw(1.0))
    for k in (-1, 1): d.ellipse(sc([(hx + k * 4 - 1.4, hy + 3 - 1.4), (hx + k * 4 + 1.4, hy + 3 + 1.4)]), fill=OL)
    return im


# ---------------- the aurora sea angel
GL, GLD = (220, 236, 246, 110), (150, 180, 210, 200)
AUG, AUV = (90, 255, 160, 255), (190, 110, 255, 255)


def angel(im, cx, cy, L, ang, rnd):
    # drawn upright (head up) round (cx,cy), then turned by ang degrees
    lay = new(); d = ImageDraw.Draw(lay)
    body = spline([(cx, cy - L * 0.5), (cx + L * 0.16, cy - L * 0.36), (cx + L * 0.1, cy - L * 0.22), (cx + L * 0.2, cy + L * 0.05),
                   (cx + L * 0.1, cy + L * 0.42), (cx, cy + L * 0.56), (cx - L * 0.1, cy + L * 0.42), (cx - L * 0.2, cy + L * 0.05),
                   (cx - L * 0.1, cy - L * 0.22), (cx - L * 0.16, cy - L * 0.36), (cx, cy - L * 0.5)], 8)
    for s in (-1, 1):   # the two wings
        w = spline([(cx + s * L * 0.12, cy - L * 0.2), (cx + s * L * 0.5, cy - L * 0.36), (cx + s * L * 0.62, cy - L * 0.18),
                    (cx + s * L * 0.38, cy - L * 0.06), (cx + s * L * 0.14, cy - L * 0.08)], 8)
        d.polygon(sc(w), fill=GL, outline=GLD)
        d.line(sc([(cx + s * L * 0.16, cy - L * 0.14), (cx + s * L * 0.5, cy - L * 0.24)]), fill=GLD, width=lw(0.6))
    d.polygon(sc(body), fill=GL, outline=GLD)
    d.line(sc(body), fill=GLD, width=lw(1.2))
    # the glow inside: a green heart and violet gut, with sparks
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - L * 0.1, cy - L * 0.12), (cx + L * 0.1, cy + L * 0.3)]), fill=AUV[:3] + (220,))
    gd.ellipse(sc([(cx - L * 0.08, cy - L * 0.3), (cx + L * 0.08, cy - L * 0.12)]), fill=AUG[:3] + (230,))
    lay.alpha_composite(g.filter(ImageFilter.GaussianBlur(L * 0.05 * S)))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(L * 0.015 * S)), body))
    for _ in range(14):
        x, y = cx + rnd.uniform(-L * 0.12, L * 0.12), cy + rnd.uniform(-L * 0.4, L * 0.45)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=rnd.choice([AUG, AUV, (255, 255, 255, 255)]))
    for k in (-1, 1):   # the little head horns, and the eyespots
        d.line(sc([(cx + k * L * 0.05, cy - L * 0.46), (cx + k * L * 0.1, cy - L * 0.56)]), fill=GLD, width=lw(0.9))
        d.ellipse(sc([(cx + k * L * 0.07 - 1, cy - L * 0.4 - 1), (cx + k * L * 0.07 + 1, cy - L * 0.4 + 1)]), fill=OL)
    halo = glow_of(lay, AUG[:3] + (255,), 8, 0.5) if 'glow_of' in globals() else None
    if halo is not None: im.alpha_composite(halo)
    im.alpha_composite(lay.rotate(-ang, resample=Image.BICUBIC, center=(cx * S, cy * S)))


def angel_side(rnd):
    im = new()
    angel(im, 112, 112, 150, 90, rnd)   # head to the right
    return im


def angel_top(rnd):
    im = new()
    angel(im, 112, 112, 150, 0, rnd)
    return im


save_all('Fish_Pit_EmberLanternshark', shark_side(random.Random(6801)), shark_top(random.Random(6801)))
save_all('Fish_Pit_ManOfWarFish', mow_side(random.Random(6802)), mow_top(random.Random(6802)))
save_all('Fish_Pit_AmberSealWorm', worm_side(random.Random(6803)), worm_top(random.Random(6803)))
save_all('Fish_Pit_AuroraSeaAngel', angel_side(random.Random(6804)), angel_top(random.Random(6804)))
