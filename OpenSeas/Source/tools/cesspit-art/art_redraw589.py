# Redraw 589: the sponge cathedral's night stilt-stander was a second tripodfish (the hollow moon has had one since
# long before), so it is now a glass lizardfish (a long pale glassy lizardfish with tan saddles, a wide lizard's head
# full of needle teeth and a big gold eye, propped up on its pelvic fins on top of the sponges, perfectly still, that
# strikes faster than can be seen), and two of the plainest fish of all are redrawn: the sabretooth fish of the black
# maw (was a dark slab with a few white lines for teeth: now a stubby big-headed fish, dark bronze with silver
# patches, with two telescope eyes looking straight up out of the top of its head and two great curved sabre fangs in
# its lower jaw that reach right up past its snout) and the bowling puffer of the drowned bowling alley (was a ball
# with fins: now a puffer, glossy black marbled maroon like a bowling ball with three finger-holes, but with a pale
# speckled belly, short spines standing up all over it, a white buck-toothed beak, glassy rayed fins fluttering at
# its sides and a little dorsal and anal fin and a fan of a tail at the back).
#   python art_redraw589.py <OpenSeas Textures>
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


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


# ---------------- the glass lizardfish
LZ, LZD, LZL = (214, 218, 206, 255), (150, 150, 136, 255), (250, 250, 244, 255)
SAD, GOLD = (176, 130, 80, 200), (240, 190, 60, 255)
LF = (226, 228, 220, 210)


def lizard_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # propped up at the front on its pelvic fins, nose up a little, tail on the sponge
    spine = [(186 - t * 6.4, 98 + t * 1.1) for t in range(25)]
    top, bot, body = body_of(spine, [22, 26, 24, 21, 17, 12, 8], 0.14)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the pelvic fins it stands on, splayed down to the sponge
    for x0, dx in ((138, -6), (132, 6)):
        y0 = at(bot, x0)[1]
        fan(d, x0, y0 - 1, 70 + dx * 2, 130 + dx * 2, 22, LF, LZD, 8)
    # the dorsal fin mid-back, the little adipose fin, the anal fin and the forked tail
    fan(d, 112, at(top, 112)[1] + 2, 220, 290, 20, LF, LZD, 7)
    d.ellipse(sc([(58, at(top, 62)[1] - 5), (68, at(top, 62)[1] + 3)]), fill=LF, outline=OL)
    fan(d, 70, at(bot, 70)[1] - 2, 80, 130, 14, LF, LZD, 7)
    tailfan(d, tx + 4, ty, 18, 26, LF, LZD, 9)
    out = outlined(layer_poly(body, LZ), 1.0)
    soft(out, body, [(box_of(top, 3), LZL[:3] + (200,)), (box_of(bot, 2), LZD[:3] + (100,))], 4)
    sd_ = new(); sd = ImageDraw.Draw(sd_)
    for x in (150, 120, 92, 66, 44):   # the tan saddles across the back
        sd.ellipse(sc([(x - 8, at(top, x)[1] - 6), (x + 8, at(top, x)[1] + 14)]), fill=SAD)
    for _ in range(60):   # freckles
        x = rnd.uniform(30, 176); y = rnd.uniform(at(top, x)[1], at(bot, x)[1]); r = rnd.uniform(0.6, 1.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(120, 96, 60, 160))
    out.alpha_composite(clip_to(sd_.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the wide lizard's mouth, needle teeth along it
    mouth = [(hx - 2, hy + 3), (hx - 14, hy + 6), (hx - 28, hy + 6)]
    d.line(sc(mouth), fill=OL, width=lw(1.4))
    for k in range(9):
        x = hx - 4 - k * 2.8; y = hy + 4 + min(k, 4) * 0.5
        d.polygon(sc([(x - 0.9, y), (x + 0.9, y), (x, y + 3.2)]), fill=(255, 255, 250, 255), outline=OL)
    fan(d, hx - 34, hy + 8, 110, 165, 16, LF, LZD, 7)   # the pectoral fin
    d.arc(sc([(hx - 38, hy - 10), (hx - 22, hy + 12)]), 290, 70, fill=LZD, width=lw(1.2))
    eye(d, hx - 14, hy - 5, 5.4, iris=GOLD)
    d.ellipse(sc([(hx - 15.5, hy - 7.5), (hx - 12.5, hy - 2.5)]), fill=(20, 20, 24, 255))
    return im


def lizard_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 36 + t * 6.8) for t in range(25)]
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 9, 64), (cx + s * 28, 84), (cx + s * 12, 82)]), fill=LF, outline=OL)       # pectorals
        d.polygon(sc([(cx + s * 8, 88), (cx + s * 26, 104), (cx + s * 22, 110), (cx + s * 8, 98)]), fill=LF, outline=OL)   # the pelvic props
    d.polygon(sc([(cx, 192), (cx - 18, 218), (cx, 210), (cx + 18, 218)]), fill=LF, outline=OL)
    tp, bt = nosed(spine, [18, 22, 20, 17, 13, 9, 6], 0.12)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, LZ), 1.0)
    sd_ = new(); sd = ImageDraw.Draw(sd_)
    for y in (70, 100, 128, 156, 180):
        sd.ellipse(sc([(cx - 10, y - 6), (cx + 10, y + 6)]), fill=SAD)
    out.alpha_composite(clip_to(sd_.filter(ImageFilter.GaussianBlur(1.5 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 7, 48, 3.2, iris=GOLD)
    return im


# ---------------- the sabretooth fish
SF, SFD, SFL = (70, 54, 40, 255), (30, 22, 16, 255), (130, 110, 86, 255)
SIL = (200, 210, 220, 170)
FANG = (248, 244, 230, 255)


def sabre(d, base, tip, w):
    # a long curved fang from base to tip, bowed forward
    mid = ((base[0] + tip[0]) / 2 + 5, (base[1] + tip[1]) / 2)
    left = spline([(base[0] - w, base[1]), (mid[0] - w * 0.5, mid[1]), tip], 6)
    right = spline([tip, (mid[0] + w * 0.5, mid[1]), (base[0] + w, base[1])], 6)
    d.polygon(sc(left + right), fill=FANG, outline=OL)
    d.line(sc(spline([(base[0] - w * 0.3, base[1]), (mid[0] - w * 0.1, mid[1]), tip], 6)), fill=(210, 200, 180, 255), width=lw(0.6))


def sabretooth_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 6.0, 118 + t * 0.3) for t in range(22)]
    top, bot, body = body_of(spine, [52, 56, 46, 34, 24, 14, 9], 0.24)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    fan(d, 96, at(top, 96)[1] + 2, 220, 285, 20, SFL, SFD, 7)    # the dorsal fin
    d.ellipse(sc([(60, at(top, 62)[1] - 5), (70, at(top, 62)[1] + 3)]), fill=SFL, outline=OL)   # adipose
    fan(d, 84, at(bot, 84)[1] - 2, 80, 130, 16, SFL, SFD, 7)
    fan(d, 120, at(bot, 120)[1] - 2, 80, 120, 14, SFL, SFD, 7)
    tailfan(d, tx + 4, ty, 20, 28, SFL, SFD, 9)
    out = outlined(layer_poly(body, SF), 1.0)
    soft(out, body, [(box_of(top, 3), SFD[:3] + (180,)), (box_of(bot, 2), SFL[:3] + (110,))], 5)
    pat = new(); pd = ImageDraw.Draw(pat)
    for _ in range(9):   # the patches of silver, like rubbed-off gilt
        x = rnd.uniform(60, 160); y = rnd.uniform(at(top, x)[1] + 8, at(bot, x)[1] - 4); r = rnd.uniform(4, 9)
        pd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=SIL)
    out.alpha_composite(clip_to(pat.filter(ImageFilter.GaussianBlur(2 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the telescope eyes, two short tubes standing straight up out of the top of the head, lenses shining
    ex = hx - 26; ey = at(top, ex)[1] + 6
    d.polygon(sc([(ex - 9, ey), (ex - 8, ey - 11), (ex + 8, ey - 13), (ex + 9, ey)]), fill=SF, outline=OL)
    d.ellipse(sc([(ex - 9, ey - 18), (ex + 9, ey - 8)]), fill=(170, 220, 220, 255), outline=OL)
    d.ellipse(sc([(ex - 5, ey - 16), (ex + 4, ey - 11)]), fill=(30, 50, 60, 255))
    d.ellipse(sc([(ex - 4, ey - 16), (ex, ey - 14)]), fill=(255, 255, 255, 230))
    glow(im, [([(ex - 10, ey - 22), (ex + 10, ey - 6)], (180, 255, 240, 110))], 3)
    d = ImageDraw.Draw(im)
    # the jaw, hanging a little open, and the two sabres in the lower jaw curving right up past the snout
    d.polygon(sc([(hx, hy + 6), (hx - 30, hy + 12), (hx - 30, hy + 18), (hx - 2, hy + 16)]), fill=SFD, outline=OL)
    sabre(d, (hx - 4, hy + 14), (hx + 8, hy - 30), 3.4)
    sabre(d, (hx - 14, hy + 15), (hx - 6, hy - 18), 2.8)
    for k in range(4):   # small teeth between
        x = hx - 20 - k * 3
        d.polygon(sc([(x - 1, hy + 13), (x + 1, hy + 13), (x, hy + 9)]), fill=FANG, outline=OL)
    d.arc(sc([(hx - 46, hy - 12), (hx - 26, hy + 18)]), 290, 70, fill=SFD, width=lw(1.4))
    return im


def sabretooth_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 40 + t * 6.6) for t in range(22)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 22, 82), (cx + s * 40, 102), (cx + s * 22, 98)]), fill=SFL, outline=OL)
    d.polygon(sc([(cx, 176), (cx - 20, 206), (cx, 198), (cx + 20, 206)]), fill=SFL, outline=OL)
    tp, bt = nosed(spine, [44, 48, 40, 30, 20, 12, 8], 0.24)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SF), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 180)], SFD[:3] + (160,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # the telescope eyes from above: two shining lenses
        d.ellipse(sc([(cx + s * 10 - 6, 58), (cx + s * 10 + 6, 70)]), fill=(200, 230, 230, 255), outline=OL)
        d.ellipse(sc([(cx + s * 10 - 3, 60), (cx + s * 10 + 1, 64)]), fill=(255, 255, 255, 230))
        d.polygon(sc([(cx + s * 6 - 2, 40), (cx + s * 6 + 2, 40), (cx + s * 7, 28)]), fill=FANG, outline=OL)   # the sabre tips past the snout
    return im


# ---------------- the bowling puffer
BB, BBD, BBL = (40, 18, 26, 255), (16, 8, 12, 255), (120, 60, 80, 255)
MAR = (150, 30, 50, 170)
BELLY = (226, 220, 206, 255)
PF = (210, 200, 210, 170)


def puffer(rnd, top_view):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, r = 104, 112, 62
    body = blob(cx, cy, r, r)
    if not top_view:
        # the little dorsal and anal fins far back, and the fan of a tail
        d.polygon(sc([(cx - 44, cy - 40), (cx - 62, cy - 62), (cx - 50, cy - 34)]), fill=PF, outline=OL)
        d.polygon(sc([(cx - 44, cy + 40), (cx - 62, cy + 62), (cx - 50, cy + 34)]), fill=PF, outline=OL)
        fan(d, cx - 58, cy, 140, 220, 30, PF, BBL, 7)
    else:
        fan(d, cx, cy + 58, 60, 120, 30, PF, BBL, 7)
    # the spines, short and pale, standing up out of the skin all over
    spines = []
    for k in range(46):
        a = k * 2 * math.pi / 46 + rnd.uniform(-0.04, 0.04)
        spines.append(a)
        x0, y0 = cx + math.cos(a) * (r - 2), cy + math.sin(a) * (r - 2)
        x1, y1 = cx + math.cos(a + 0.05) * (r + 7), cy + math.sin(a + 0.05) * (r + 7)
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(2.4)); d.line(sc([(x0, y0), (x1, y1)]), fill=(200, 180, 180, 255), width=lw(1.1))
    out = outlined(layer_poly(body, BB), 1.2)
    mar = new(); md = ImageDraw.Draw(mar)
    for _ in range(7):   # the maroon marbling of a bowling ball
        pts = [(cx + rnd.uniform(-r, r), cy + rnd.uniform(-r, r)) for _ in range(4)]
        md.line(sc(spline(pts, 8)), fill=MAR, width=lw(rnd.uniform(3, 7)))
    out.alpha_composite(clip_to(mar.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    if not top_view:   # the pale speckled belly
        bl = new(); bd = ImageDraw.Draw(bl)
        bd.ellipse(sc([(cx - r * 0.8, cy + r * 0.25), (cx + r * 0.9, cy + r * 1.3)]), fill=BELLY)
        bl = bl.filter(ImageFilter.GaussianBlur(5 * S))
        bd = ImageDraw.Draw(bl)
        for _ in range(30):
            x = cx + rnd.uniform(-r * 0.6, r * 0.7); y = cy + rnd.uniform(r * 0.45, r * 0.95); q = rnd.uniform(0.8, 1.8)
            bd.ellipse(sc([(x - q, y - q), (x + q, y + q)]), fill=(80, 60, 60, 200))
        out.alpha_composite(clip_to(bl, body))
    soft(out, body, [([(cx - r * 0.6, cy - r * 0.85), (cx + r * 0.1, cy - r * 0.45)], (255, 255, 255, 140))], 4)   # the gloss
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the three finger-holes
    holes = [(cx - 8, cy - 26), (cx + 12, cy - 30), (cx + 2, cy - 8)] if not top_view else [(cx - 12, cy), (cx + 12, cy), (cx, cy + 20)]
    for x, y in holes:
        d.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(6, 4, 6, 255), outline=(90, 60, 70, 255), width=lw(1.0))
    if top_view:
        for s in (-1, 1):
            fan(d, cx + s * (r - 6), cy - 6, (-50 if s > 0 else 140), (40 if s > 0 else 230), 30, PF, BBL, 7)
            eye(d, cx + s * 22, cy - r + 16, 6.0, iris=(200, 150, 40, 255))
        d.polygon(sc([(cx - 8, cy - r - 2), (cx + 8, cy - r - 2), (cx + 6, cy - r - 10), (cx - 6, cy - r - 10)]), fill=(250, 248, 236, 255), outline=OL)
        return im
    # the glassy rayed pectoral fin, fluttering, the eye, and the white buck-toothed beak
    fan(d, cx + 26, cy + 10, 120, 210, 30, PF, BBL, 6)
    eye(d, cx + 36, cy - 22, 8.0, iris=(200, 150, 40, 255))
    bx, by = cx + r - 2, cy + 6
    d.ellipse(sc([(bx - 12, by - 13), (bx + 8, by + 13)]), fill=BBL, outline=OL)      # the lips
    d.chord(sc([(bx - 4, by - 10), (bx + 14, by + 2)]), 270, 90, fill=(250, 248, 236, 255), outline=OL)   # upper beak plate, buck-toothed
    d.chord(sc([(bx - 4, by + 1), (bx + 11, by + 11)]), 270, 90, fill=(240, 236, 220, 255), outline=OL)   # lower
    d.line(sc([(bx + 5, by - 9), (bx + 5, by + 1)]), fill=OL, width=lw(0.8))
    d.line(sc([(bx + 3.5, by + 2), (bx + 3.5, by + 10)]), fill=OL, width=lw(0.8))
    return im


save_all('Fish_Pit_Lizardfish', lizard_side(random.Random(5891)), lizard_top(random.Random(5891)))
save_all('Fish_Pit_SabretoothFish', sabretooth_side(random.Random(5892)), sabretooth_top(random.Random(5892)))
save_all('Fish_Pit_BowlingPuffer', puffer(random.Random(5893), False), puffer(random.Random(5893), True))
