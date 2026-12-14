# The stratum's new life, LXXIII (PitStratumLifeLXXIII.cs): four night creatures for the eighth layer's natural places.
# The tonguefish of the unbottom (a pale little tongue-shaped sole, both eyes crowded on one side, its fins running all
# the way round into a pointed tail; a flatfish, so its east is the view from above and its north that turned), the
# halosaur of the leviathan's road (a long pale eel-like fish, a pointed snout overhanging a small mouth, a row of tiny
# lights, a tail tapering to a thread), the flapjack of the hollow moon (a soft orange pancake of an octopus, its arms
# webbed to the tips into a round skirt, two little ear fins on top and dark eyes between) and the lancetfish of the
# black maw (long, thin and silver, a tall sail of a dorsal along most of its back, a long jaw of fangs, two like daggers).
#   python art_stratumlife73.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


# ---------------- the tonguefish (seen from above, head to the right)
TG, TGD, TGL = (226, 206, 186, 255), (160, 132, 110, 255), (246, 236, 222, 255)


def tongue_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a tongue: broad round head at the right, tapering evenly to a point at the left
    cx, cy = 112, 112
    upper, lower = [], []
    for k in range(41):
        t = k / 40.0
        x = 186 - t * 150
        w = 32 * math.sqrt(max(0.0, 1 - ((0.16 - t) / 0.16) ** 2)) if t < 0.16 else 32 * (1 - (t - 0.16) / 0.84) ** 1.15 + 1.0
        upper.append((x, cy - w)); lower.append((x, cy + w))
    body = upper + lower[::-1]
    # the fringe of fin all the way round, joined into the point
    fu = [(x, y - 7 * min(1.0, (x - 30) / 30.0)) for x, y in upper]
    fl = [(x, y + 7 * min(1.0, (x - 30) / 30.0)) for x, y in lower]
    fr = fu + [(22, cy)] + fl[::-1]
    d.polygon(sc(fr), fill=(210, 184, 160, 210), outline=OL)
    for x, y in body[::2]:
        d.line(sc([(x, y), (x, y - 7 if y < cy else y + 7)]), fill=TGD, width=lw(0.7))
    out = outlined(layer_poly(body, TG), 1.0)
    soft(out, body, [([(60, cy - 20), (190, cy + 20)], TGL[:3] + (120,)), ([(40, cy + 6), (150, cy + 30)], TGD[:3] + (110,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(40):   # freckles and the faint scale rows
        x, y = rnd.uniform(40, 180), rnd.uniform(cy - 26, cy + 26)
        r = rnd.uniform(1.0, 2.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=TGD[:3] + (110,))
    for x in range(50, 180, 7): sd.arc(sc([(x - 4, cy - 30), (x + 4, cy + 30)]), 300, 60, fill=TGD[:3] + (60,), width=lw(0.6))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the lateral lines, and both eyes crowded together on the head, the small bent mouth
    d.line(sc(spline([(170, cy), (120, cy - 1), (60, cy)], 6)), fill=TGD, width=lw(0.9))
    for ex, ey in ((172, cy - 8), (176, cy - 2)):
        d.ellipse(sc([(ex - 3, ey - 2.6), (ex + 3, ey + 2.6)]), fill=(40, 30, 30, 255), outline=OL)
        d.ellipse(sc([(ex - 1.6, ey - 1.6), (ex - 0.2, ey - 0.2)]), fill=(255, 255, 255, 230))
    d.arc(sc([(178, cy + 2), (190, cy + 12)]), 200, 330, fill=OL, width=lw(1.4))
    return im


# ---------------- the halosaur
HS, HSD, HSL = (214, 214, 206, 255), (140, 140, 134, 255), (240, 240, 234, 255)


def halosaur_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 8.4, 110 + 4 * math.sin(t / 3.4)) for t in range(23)]
    top, bot, body = body_of(spine, [22, 26, 22, 16, 11, 6, 2.6], 0.3)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the little dorsal halfway, and the long low anal fin running back along the tail to the thread
    fan(d, 160, at(top, 160)[1] + 2, 220, 260, 12, (190, 190, 186, 220), HSD, 6)
    an = [(x, at(bot, x)[1] - 1) for x in range(140, int(tx), -6)]
    d.polygon(sc(an + [(x, y + 6 - 4 * (140 - x) / (140 - tx)) for x, y in an[::-1]]), fill=(200, 200, 196, 210), outline=OL)
    out = outlined(layer_poly(body, HS), 1.0)
    soft(out, body, [(box_of(top, 3), HSD[:3] + (130,)), ([(120, 110), (200, 130)], HSL[:3] + (130,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the thread of a tail running on past the body
    d.line(sc(spline([(tx + 2, ty), (tx - 10, ty + 4), (tx - 24, ty - 2), (tx - 36, ty + 3)], 6)), fill=OL, width=lw(2.0))
    d.line(sc(spline([(tx + 2, ty), (tx - 10, ty + 4), (tx - 24, ty - 2), (tx - 36, ty + 3)], 6)), fill=HS, width=lw(0.9))
    # the row of tiny lights along the lateral line
    for x in range(int(hx - 26), int(tx + 20), -8):
        y = (at(top, x)[1] + at(bot, x)[1]) / 2 + 1
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(140, 200, 255, 255))
    # the pectoral high on the side, the pointed snout overhanging the small mouth, the eye
    fan(d, hx - 26, hy + 2, 150, 200, 12, (200, 200, 196, 210), HSD, 6)
    d.polygon(sc([(hx - 4, hy - 3), (hx + 10, hy - 1), (hx - 4, hy + 2)]), fill=HS, outline=OL)
    d.line(sc([(hx - 10, hy + 5), (hx - 2, hy + 4)]), fill=OL, width=lw(1.2))
    eye(d, hx - 12, hy - 3, 3.2, iris=(30, 34, 44, 255))
    return im


def halosaur_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 4 * math.sin(t / 3.4), 22 + t * 7.6) for t in range(23)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 6, 50), (cx + s * 18, 62), (cx + s * 7, 60)]), fill=(200, 200, 196, 210), outline=OL)
    tp, bt = nosed(spine, [10, 12, 11, 8, 6, 4, 2], 0.3)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, HS), 1.0)
    soft(out, body, [([(cx - 3, 20), (cx + 3, 190)], HSD[:3] + (130,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    ex, ey = spine[-1]
    d.line(sc(spline([(ex, ey), (ex + 4, ey + 12), (ex - 3, ey + 24)], 6)), fill=OL, width=lw(2.0))
    d.line(sc(spline([(ex, ey), (ex + 4, ey + 12), (ex - 3, ey + 24)], 6)), fill=HS, width=lw(0.9))
    d.polygon(sc([(cx - 3, 26), (cx, 12), (cx + 3, 26)]), fill=HS, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 5, 32, 2.0, iris=(30, 34, 44, 255))
    return im


# ---------------- the flapjack
FJ, FJD, FJL = (238, 128, 70, 255), (170, 70, 36, 255), (255, 186, 130, 255)


def ears(d, x, y, s, side_view=False):
    for k in ((-1, 1) if not side_view else (1,)):
        ex = x + k * 14 * s
        d.polygon(sc([(ex - 5 * s, y + 2 * s), (ex - 2 * s + k * 6 * s, y - 12 * s), (ex + 6 * s + k * 2 * s, y - 8 * s), (ex + 5 * s, y + 3 * s)]), fill=FJL, outline=OL)
        d.line(sc([(ex, y), (ex + k * 4 * s, y - 9 * s)]), fill=FJD, width=lw(0.8))


def flapjack_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # seen from the side: a low soft dome, the skirt flaring out at the bottom in scallops, the ears up on top
    cx, cy = 112, 128
    skirt = []
    for k in range(41):
        t = k / 40.0
        x = cx - 64 + t * 128
        skirt.append((x, cy + 12 + 4 * math.sin(t * math.pi * 8)))
    dome = [(cx - 64, cy + 12), (cx - 50, cy - 6), (cx - 26, cy - 26), (cx + 4, cy - 32), (cx + 30, cy - 24), (cx + 54, cy - 4), (cx + 64, cy + 12)]
    body = spline(dome, 6) + skirt[::-1]
    out = outlined(layer_poly(body, FJ), 1.0)
    soft(out, body, [([(cx - 40, cy - 34), (cx + 20, cy - 6)], FJL[:3] + (150,)), ([(cx - 70, cy), (cx + 70, cy + 20)], FJD[:3] + (130,))], 6)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(30):
        x, y = rnd.uniform(cx - 60, cx + 60), rnd.uniform(cy - 30, cy + 14)
        r = rnd.uniform(1.0, 2.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 90, 50, 130))
    # the arms' lines showing through the web, and the web's edge
    for k in range(6):
        x = cx - 50 + k * 20
        sd.line(sc([(cx + (x - cx) * 0.2, cy - 20), (x, cy + 12)]), fill=FJD[:3] + (120,), width=lw(1.2))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    ears(d, cx + 16, cy - 28, 1.2, True)
    ears(d, cx - 16, cy - 30, 1.2, True)
    eye(d, cx + 30, cy - 16, 3.6, iris=(30, 20, 20, 255))
    # the little tips of the arms curling out from under the skirt
    for k in range(5):
        x = cx - 52 + k * 26
        d.arc(sc([(x - 4, cy + 12), (x + 4, cy + 20)]), 0, 180, fill=FJD, width=lw(1.4))
    return im


def flapjack_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # a round pancake, its rim scalloped at the eight arm tips
    rim = []
    for k in range(96):
        u = 2 * math.pi * k / 96
        r = 64 + 4 * math.cos(u * 8)
        rim.append((cx + math.cos(u) * r, cy + math.sin(u) * r * 0.96))
    out = outlined(layer_poly(rim, FJ), 1.0)
    soft(out, rim, [([(cx - 40, cy - 40), (cx + 30, cy + 20)], FJL[:3] + (140,)), ([(cx - 70, cy + 30), (cx + 70, cy + 70)], FJD[:3] + (110,))], 7)
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(8):   # the arms showing through the web, radiating
        u = 2 * math.pi * (k + 0.0) / 8
        sd.line(sc([(cx + math.cos(u) * 18, cy + math.sin(u) * 18), (cx + math.cos(u) * 62, cy + math.sin(u) * 60)]), fill=FJD[:3] + (120,), width=lw(1.6))
    for _ in range(50):
        x, y = rnd.uniform(cx - 60, cx + 60), rnd.uniform(cy - 60, cy + 60)
        r = rnd.uniform(1.0, 2.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 90, 50, 120))
    out.alpha_composite(clip_to(sp, rim))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the mantle hump in the middle, the ears on top of it, the eyes between, looking forward (up)
    d.ellipse(sc([(cx - 22, cy - 26), (cx + 22, cy + 16)]), fill=FJL, outline=FJD)
    ears(d, cx, cy - 16, 1.2)
    for s in (-1, 1): eye(d, cx + s * 9, cy - 8, 3.4, iris=(30, 20, 20, 255))
    return im


# ---------------- the lancetfish
LF, LFD, LFL = (200, 206, 214, 255), (90, 100, 118, 255), (244, 246, 250, 255)
SAIL, SAILD = (60, 70, 96, 230), (30, 34, 50, 255)


def lancet_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(200 - t * 8.0, 124 + 2 * math.sin(t / 4.0)) for t in range(23)]
    top, bot, body = body_of(spine, [20, 24, 22, 19, 15, 10, 6], 0.34)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the tall sail of a dorsal from behind the head most of the way back, its rays sticking out at the top
    xs = list(range(176, 70, -4))
    sail = [(176, at(top, 176)[1] + 2)]
    for i, x in enumerate(xs):
        h = 44 * math.sin(math.pi * min(1.0, (176 - x) / 70.0 + 0.15)) ** 0.6 * (1 - (176 - x) / 140.0) + 6
        sail.append((x - 4, at(top, x)[1] - h - (2 if i % 2 else 0)))
    sail.append((70, at(top, 70)[1] + 2))
    d.polygon(sc(sail), fill=SAIL, outline=OL)
    for x, y in sail[1:-1:2]:
        d.line(sc([(x + 4, at(top, x + 4)[1]), (x, y)]), fill=SAILD, width=lw(0.9))
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=LFD)
    # the small adipose fin and the anal fin, the forked tail
    d.polygon(sc([(52, at(top, 52)[1] + 1), (46, at(top, 46)[1] - 7), (40, at(top, 40)[1] + 1)]), fill=SAIL, outline=OL)
    d.polygon(sc([(64, at(bot, 64)[1] - 1), (56, at(bot, 56)[1] + 10), (46, at(bot, 46)[1] - 1)]), fill=(170, 176, 190, 230), outline=OL)
    d.polygon(sc([(tx + 6, ty - 3), (tx - 18, ty - 22), (tx - 10, ty), (tx - 18, ty + 22), (tx + 6, ty + 3)]), fill=(150, 156, 172, 240), outline=OL)
    out = outlined(layer_poly(body, LF), 1.0)
    soft(out, body, [(box_of(top, 3), LFD[:3] + (170,)), ([(100, 118), (200, 140)], LFL[:3] + (160,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the long jaw, open, with its fangs: a row of small ones and two long daggers
    jaw_top = [(hx - 30, hy - 3), (hx + 6, hy - 2)]
    d.polygon(sc([(hx - 30, hy - 1), (hx + 8, hy + 1), (hx + 4, hy + 10), (hx - 28, hy + 6)]), fill=(70, 30, 40, 255), outline=OL)
    for k in range(9):
        x = hx - 26 + k * 3.6
        L = 3 if k not in (2, 6) else 8
        d.polygon(sc([(x - 0.9, hy), (x, hy + L), (x + 0.9, hy)]), fill=LFL, outline=OL)
        d.polygon(sc([(x + 1, hy + 7), (x + 1.8, hy + 7 - 2.4), (x + 2.6, hy + 7)]), fill=LFL)
    d.line(sc(jaw_top), fill=OL, width=lw(1.2))
    d.arc(sc([(hx - 44, hy - 14), (hx - 22, hy + 14)]), 300, 60, fill=LFD, width=lw(1.4))
    eye(d, hx - 20, hy - 7, 4.2, iris=(30, 30, 40, 255))
    return im


def lancet_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 20 + t * 8.0) for t in range(23)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 6, 58), (cx + s * 20, 72), (cx + s * 7, 70)]), fill=(170, 176, 190, 230), outline=OL)
    d.polygon(sc([(cx - 3, 194), (cx - 18, 216), (cx, 206), (cx + 18, 216), (cx + 3, 194)]), fill=(150, 156, 172, 240), outline=OL)
    tp, bt = nosed(spine, [9, 11, 10, 9, 7, 5, 3], 0.34)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, LF), 1.0)
    soft(out, body, [([(cx - 4, 20), (cx + 4, 200)], LFD[:3] + (160,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 2, 48), (cx + 2, 48), (cx + 2.4, 150), (cx - 2.4, 150)]), fill=SAIL, outline=OL)   # the sail, folded, seen edge-on
    for s in (-1, 1):
        for k in range(3): d.line(sc([(cx + s * 3, 22 + k * 4), (cx + s * 4, 24 + k * 4)]), fill=LFL, width=lw(0.9))
        eye(d, cx + s * 6, 40, 2.6, iris=(30, 30, 40, 255))
    return im


t = tongue_top(random.Random(7301))
save_all('Fish_Pit_Tonguefish', outlined(t, 0.6), outlined(t.rotate(90), 0.6))
save_all('Fish_Pit_Halosaur', halosaur_side(random.Random(7302)), halosaur_top(random.Random(7302)))
save_all('Fish_Pit_Flapjack', flapjack_side(random.Random(7303)), flapjack_top(random.Random(7303)))
save_all('Fish_Pit_Lancetfish', lancet_side(random.Random(7304)), lancet_top(random.Random(7304)))
