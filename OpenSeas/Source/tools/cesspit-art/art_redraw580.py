# Redraw 580: three more drowned-place creatures that were small plain land animals with a token fin stuck on.
#  - The sluice dipper of the drowned canal lock: was a dumpy brown bird. Now a dipper blenny, a fish that perches and
#    bobs on the stones under the sluice the way the dipper does: a dumpy chocolate-brown combtooth blenny, blunt-headed
#    and thick-lipped, the dipper's bright white bib on its throat and chest, a white eye-ring for the dipper's white
#    blink, branched cirri over the eyes, one long dorsal fin the length of its back, a big round pectoral it props
#    itself on, a short rounded tail, and spray coming off it.
#  - The hemp prairie dog of the drowned ropewalk: was a straw prairie dog sitting up. Now a prairie-dog jawfish, the
#    fish that lives in a burrow and sits up out of it to look round and chatter: a big-headed, big-mouthed straw-gold
#    jawfish, its long body banded in twisted strands like a laid rope, plump cheeks, big eyes set high, its pelvic fins
#    held up under its chin like a prairie dog's paws, a long low dorsal, a loose end of hemp yarn in its mouth, and
#    bubbles of chatter.
#  - The tar bee of the drowned boatyard: was a little black bee. Now a pitch-bee goby: a glossy black goby banded
#    amber like a bee, two smoky clear pectorals raised like wings, two long thin nasal tentacles curling up like a bee's
#    antennae, the goby's two dorsal fins, and its pelvic fins carrying round globs of warm amber pitch, the way a bee
#    carries pollen in the baskets on its legs.
#   python art_redraw580.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def drop(d, x, y, r, col=(200, 230, 250, 220)):
    d.polygon(sc([(x, y - r * 1.8), (x + r, y), (x - r, y)]), fill=col)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(255, 255, 255, 240))


# ---------------- the sluice dipper blenny
DB, DBD, DBL = (92, 62, 44, 255), (52, 34, 26, 255), (132, 96, 70, 255)
BIB = (244, 242, 236, 255)


def cirrus(d, x, y, h):
    d.line(sc([(x, y), (x + 1, y - h)]), fill=DBD, width=lw(1.4))
    for k in range(3):
        yy = y - h * (0.4 + k * 0.25)
        d.line(sc([(x + 1, yy), (x + 4 - k, yy - 3)]), fill=DBD, width=lw(0.9))
        d.line(sc([(x + 1, yy), (x - 2 + k * 0.5, yy - 3)]), fill=DBD, width=lw(0.9))


def dipper_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 5.2, 116 + math.sin(t / 25 * math.pi) * 2) for t in range(26)]
    top, bot, body = body_of(spine, [40, 44, 40, 34, 26, 18, 12], 0.32)
    tx, ty = spine[-1]
    fan(d, tx + 6, ty, 140, 220, 30, DB, DBD, 7)                                       # the short round tail
    # one long dorsal fin, the length of its back, notched once
    dor = [(at(top, 152)[0], at(top, 152)[1] + 2)]
    for k in range(24):
        x = 150 - k * 4.2; base = at(top, x)[1]
        dor.append((x, base - 10 - (2 if k % 3 == 0 else 0) - (4 if k > 6 else 0)))
    dor.append((at(top, 50)[0], at(top, 50)[1] + 2))
    d.polygon(sc(dor), fill=DB, outline=OL)
    for k in range(1, 24, 2): d.line(sc([(dor[k][0], at(top, dor[k][0])[1]), dor[k]]), fill=DBD, width=lw(0.7))
    an = [(124, at(bot, 124)[1] - 2)] + [(122 - k * 4, at(bot, 122 - k * 4)[1] + 9) for k in range(16)] + [(56, at(bot, 56)[1] - 2)]
    d.polygon(sc(an), fill=DBD, outline=OL)
    out = outlined(layer_poly(body, DB), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    soft(out, body, [([(70, 92), (180, 108)], DBL[:3] + (160,)), ([(60, 124), (170, 142)], DBD[:3] + (180,))], 5)
    bib = new(); ImageDraw.Draw(bib).polygon(sc(spline([(hx - 4, hy + 4), (hx - 10, hy + 22), (hx - 30, hy + 30), (hx - 52, hy + 24), (hx - 40, hy + 10), (hx - 20, hy + 2)], 10)), fill=BIB)
    out.alpha_composite(clip_to(bib, body))
    sp = new(); sd = ImageDraw.Draw(sp)                                                  # freckles on the flank
    for _ in range(40):
        x, y = rnd.uniform(60, 150), rnd.uniform(98, 124)
        sd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=DBD)
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(hx - 1, hy + 4), (hx - 6, hy + 8), (hx - 14, hy + 8)], 6)), fill=OL, width=lw(1.4))   # the thick lips
    d.ellipse(sc([(hx - 22, hy - 16), (hx - 8, hy - 2)]), fill=BIB, outline=OL)        # the white blink
    eye(d, hx - 15, hy - 9, 4.4, iris=(18, 12, 10, 255))
    cirrus(d, hx - 15, hy - 18, 10)
    fan(d, 136, 124, 60, 150, 24, DBL, DBD, 8)                                          # the big round pectoral it props on
    fan(d, 150, 136, 70, 120, 12, DB, DBD, 9)
    for k in range(3): d.line(sc([(hx - 30 - k * 3, hy - 6), (hx - 32 - k * 3, hy + 10)]), fill=DBD, width=lw(1.0))
    for _ in range(6): drop(d, rnd.uniform(70, 170), rnd.uniform(56, 82), rnd.uniform(2, 3.2))
    return im


def dipper_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 14, 84, 180 if s < 0 else -40, 220 if s < 0 else 0, 30, DBL, DBD, 8)
    fan(d, cx, 166, 60, 120, 26, DB, DBD, 8)
    spine = [(cx, 46 + t * 4.8) for t in range(26)]
    top, bot = nosed(spine, [36, 40, 34, 26, 18, 12, 8], 0.3)
    body = poly(top, bot)
    out = outlined(layer_poly(body, DB), 1.0)
    soft(out, body, [([(cx - 10, 50), (cx + 10, 160)], DBL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 76), (cx, 168)]), fill=DBD, width=lw(2.4))                           # the long dorsal seen from above
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 12 - 6, 52), (cx + s * 12 + 6, 64)]), fill=BIB, outline=OL)
        eye(d, cx + s * 12, 58, 3.6, iris=(18, 12, 10, 255))
        cirrus(d, cx + s * 12, 52, 8)
    for _ in range(5): drop(d, rnd.uniform(60, 164), rnd.uniform(110, 190), rnd.uniform(2, 3))
    return im


# ---------------- the hemp prairie-dog jawfish
HP, HPD, HPL = (216, 178, 104, 255), (150, 112, 56, 255), (242, 218, 160, 255)
HPB = (246, 234, 206, 255)


def bubble(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 230), width=lw(0.9))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(255, 255, 255, 230))


def jaw_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 5.4, 118 - math.sin(t / 25 * math.pi * 0.6) * 4 + t * 0.2) for t in range(26)]
    top, bot, body = body_of(spine, [46, 50, 40, 30, 22, 16, 10], 0.3)
    tx, ty = spine[-1]
    fan(d, tx + 6, ty, 145, 215, 32, HP, HPD, 7)                                       # a long rounded tail
    dor = [(at(top, 130)[0], at(top, 130)[1] + 2)] + [(128 - k * 4, at(top, 128 - k * 4)[1] - 8) for k in range(18)] + [(at(top, 56)[0], at(top, 56)[1] + 2)]
    d.polygon(sc(dor), fill=HPL, outline=OL)
    for k in range(1, 19, 2): d.line(sc([(dor[k][0], at(top, dor[k][0])[1]), dor[k]]), fill=HPD, width=lw(0.6))
    an = [(110, at(bot, 110)[1] - 2)] + [(108 - k * 4, at(bot, 108 - k * 4)[1] + 7) for k in range(13)] + [(58, at(bot, 58)[1] - 2)]
    d.polygon(sc(an), fill=HPL, outline=OL)
    out = outlined(layer_poly(body, HP), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    soft(out, body, [([(110, 112), (180, 150)], HPB[:3] + (230,)), ([(50, 94), (170, 108)], HPD[:3] + (120,))], 5)
    st = new(); sd = ImageDraw.Draw(st)                                                  # banded like a laid rope
    for k in range(14):
        x = 44 + k * 7.6
        sd.line(sc([(x + 8, 92), (x - 6, 140)]), fill=HPD, width=lw(1.8))
        sd.line(sc([(x + 11, 92), (x - 3, 140)]), fill=HPL, width=lw(0.9))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the great mouth, open a little, the yarn's loose end in it
    d.polygon(sc([(hx + 1, hy + 2), (hx - 26, hy + 8), (hx - 2, hy + 12)]), fill=(120, 50, 40, 255), outline=OL)
    yarn = spline([(hx - 10, hy + 8), (hx + 6, hy + 14), (hx + 14, hy + 26), (hx + 8, hy + 38), (hx + 16, hy + 48)], 8)
    d.line(sc(yarn), fill=OL, width=lw(3.4)); d.line(sc(yarn), fill=(226, 200, 140, 255), width=lw(2))
    for i in range(0, len(yarn) - 1, 3): d.line(sc([yarn[i], (yarn[i][0] + 2, yarn[i][1] + 1)]), fill=HPD, width=lw(0.8))
    d.ellipse(sc([(hx - 30, hy - 4), (hx - 8, hy + 12)]), outline=HPD, width=lw(0.8))   # the plump cheek
    eye(d, hx - 14, hy - 12, 5.6, iris=(20, 14, 10, 255))
    for k in range(3): d.line(sc([(hx - 36 - k * 3, hy - 8), (hx - 38 - k * 3, hy + 12)]), fill=HPD, width=lw(1.0))
    # its pelvic fins held up under the chin like a prairie dog's paws
    for k, dx in enumerate((0, 8)):
        px, py = hx - 30 + dx, hy + 20
        d.line(sc([(px, py), (px + 6, py + 10)]), fill=OL, width=lw(4.4)); d.line(sc([(px, py), (px + 6, py + 10)]), fill=HPL, width=lw(2.8))
        fan(d, px + 6, py + 10, -20, 70, 8, HPL, HPD, 10)
    fan(d, 130, 118, 70, 160, 20, HPL, HPD, 8)                                           # pectoral
    for (x, y, r) in [(hx + 10, hy - 14, 3), (hx + 18, hy - 24, 4.2), (hx + 12, hy - 36, 2.6), (hx + 22, hy - 44, 3.4)]:
        bubble(d, x, y, r)
    return im


def jaw_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 18, 88, 180 if s < 0 else -50, 230 if s < 0 else 0, 26, HPL, HPD, 8)
    fan(d, cx, 170, 60, 120, 28, HP, HPD, 8)
    spine = [(cx, 40 + t * 5.2) for t in range(26)]
    top, bot = nosed(spine, [44, 46, 34, 26, 18, 12, 8], 0.24)
    body = poly(top, bot)
    out = outlined(layer_poly(body, HP), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(16): sd.line(sc([(cx - 24, 70 + k * 7), (cx + 24, 80 + k * 7)]), fill=HPD, width=lw(1.6))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 82), (cx, 172)]), fill=HPL, width=lw(2.4))
    for s in (-1, 1): eye(d, cx + s * 13, 52, 4.6, iris=(20, 14, 10, 255))
    yarn = spline([(cx, 40), (cx + 6, 26), (cx - 4, 14), (cx + 4, 4)], 8)
    d.line(sc(yarn), fill=OL, width=lw(3.4)); d.line(sc(yarn), fill=(226, 200, 140, 255), width=lw(2))
    for (x, y, r) in [(cx + 26, 30, 3), (cx + 34, 18, 4)]: bubble(d, x, y, r)
    return im


# ---------------- the tar bee goby
TK, TKL = (26, 24, 28, 255), (84, 84, 96, 255)
AMB, AMBD, AMBL = (232, 156, 30, 255), (170, 96, 18, 255), (255, 214, 120, 255)
SMOKE, SMOKED = (170, 180, 196, 150), (90, 96, 110, 220)


def glob(d, x, y, r):
    d.ellipse(sc([(x - r, y - r * 0.9), (x + r, y + r * 0.9)]), fill=AMB, outline=OL)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=AMBL)
    d.arc(sc([(x - r * 0.8, y - r * 0.7), (x + r * 0.8, y + r * 0.7)]), 20, 120, fill=AMBD, width=lw(0.8))


def bee_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 5.2, 118 + math.sin(t / 25 * math.pi) * 2) for t in range(26)]
    top, bot, body = body_of(spine, [38, 40, 36, 30, 22, 15, 10], 0.3)
    tx, ty = spine[-1]
    fan(d, tx + 4, ty, 145, 215, 22, TKL, TK, 7)
    # the goby's two dorsals: a spiny first and a long soft second
    d.polygon(sc([(140, at(top, 140)[1] + 2), (134, at(top, 134)[1] - 18), (122, at(top, 122)[1] - 20), (112, at(top, 112)[1] + 2)]), fill=TKL, outline=OL)
    for x in (136, 128, 120): d.line(sc([(x, at(top, x)[1]), (x - 2, at(top, x)[1] - 17)]), fill=TK, width=lw(0.8))
    d.polygon(sc([(104, at(top, 104)[1] + 2), (100, at(top, 100)[1] - 12), (62, at(top, 62)[1] - 10), (56, at(top, 56)[1] + 2)]), fill=TKL, outline=OL)
    for k in range(8): x = 98 - k * 5; d.line(sc([(x, at(top, x)[1]), (x - 1, at(top, x)[1] - 10)]), fill=TK, width=lw(0.6))
    d.polygon(sc([(104, at(bot, 104)[1] - 2), (100, at(bot, 100)[1] + 10), (62, at(bot, 62)[1] + 8), (58, at(bot, 58)[1] - 2)]), fill=TKL, outline=OL)
    # the far wing, raised
    wing(d, (146, 108), (134, 112), (118, 50), SMOKE, SMOKED)
    out = outlined(layer_poly(body, TK), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    bands = new(); bd = ImageDraw.Draw(bands)                                            # bee bands of amber
    for x in (128, 106, 84, 64):
        bd.polygon(sc([(x, 80), (x + 10, 80), (x + 6, 160), (x - 4, 160)]), fill=AMB)
    out.alpha_composite(clip_to(bands, body))
    soft(out, body, [([(70, 96), (176, 108)], (255, 255, 255, 90))], 3)                # the gloss
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    eye(d, hx - 14, hy - 10, 5.0, iris=(10, 10, 12, 255))
    d.line(sc(spline([(hx - 1, hy + 4), (hx - 8, hy + 8), (hx - 14, hy + 7)], 6)), fill=TKL, width=lw(1.2))
    for k in range(2):                                                                   # nasal tentacles, curled like antennae
        pts = spline([(hx - 6 - k * 4, hy - 14), (hx - 2 - k * 6, hy - 30), (hx + 10 - k * 8, hy - 42), (hx + 16 - k * 10, hy - 38)], 8)
        d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=TKL, width=lw(1))
    # the near wing, raised and smoky
    wing(d, (152, 112), (138, 118), (104, 40), SMOKE, SMOKED)
    # pelvic fins under the belly with their globs of pitch
    for k, x in enumerate((140, 128)):
        y = at(bot, x)[1]
        d.line(sc([(x, y - 2), (x - 6, y + 12)]), fill=OL, width=lw(3.6)); d.line(sc([(x, y - 2), (x - 6, y + 12)]), fill=TKL, width=lw(2))
        glob(d, x - 7, y + 16, 6.4 - k)
    for _ in range(3): glob(d, rnd.uniform(50, 110), rnd.uniform(160, 186), rnd.uniform(1.6, 2.6))
    return im


def bee_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): wing(d, (cx + s * 10, 76), (cx + s * 12, 96), (cx + s * 86, 110), SMOKE, SMOKED)
    fan(d, cx, 164, 60, 120, 26, TKL, TK, 8)
    for s in (-1, 1): glob(d, cx + s * 22, 106, 6.4)
    spine = [(cx, 44 + t * 4.8) for t in range(26)]
    top, bot = nosed(spine, [34, 38, 32, 26, 18, 12, 8], 0.3)
    body = poly(top, bot)
    out = outlined(layer_poly(body, TK), 1.0)
    b = new(); bd = ImageDraw.Draw(b)
    for y in (78, 102, 126, 148): bd.rectangle(sc([(cx - 30, y), (cx + 30, y + 10)]), fill=AMB)
    out.alpha_composite(clip_to(b, body))
    soft(out, body, [([(cx - 6, 50), (cx + 4, 150)], (255, 255, 255, 80))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        eye(d, cx + s * 11, 54, 4.2, iris=(10, 10, 12, 255))
        pts = spline([(cx + s * 5, 46), (cx + s * 10, 30), (cx + s * 20, 20), (cx + s * 26, 24)], 8)
        d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=TKL, width=lw(1))
    return im


save_all('Fish_Pit_SluiceJelly', dipper_side(random.Random(5801)), dipper_top(random.Random(5801)))
save_all('Fish_Pit_HempCrab', jaw_side(random.Random(5802)), jaw_top(random.Random(5802)))
save_all('Fish_Pit_TarSnail', bee_side(random.Random(5803)), bee_top(random.Random(5803)))
print('ok')
