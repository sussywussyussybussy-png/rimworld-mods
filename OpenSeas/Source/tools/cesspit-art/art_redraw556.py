# Redraw 556: four of the plainest creatures left, drawn again from their descriptions. The snow crab of the ice grotto
# (was an orange bun on stubs: now a small round pale-orange carapace, pebbled and white below, on five pairs of long
# spindly jointed legs, little claws folded in front, eyes on short stalks), the grave hag of the whale fall (was a pink
# tube trailing dotted lines: now a thick pink hagfish, a fringe of barbels round its round mouth, eyespots sunk under
# the skin, a row of slime pores down its side breathing clouds of white slime, and a low fin fold round its paddle
# tail), the giant sea spider of the brinicle field (was a stick with pegs: now a table-wide pycnogonid, a body hardly
# thicker than its legs, a long proboscis, eight long jointed legs arched high, its rust-red gut showing down each of
# them) and the frost ray of the brinicle field (was a line seen edge-on: now its pale blue disc seen from a little
# above, as a diver sees it lying on the salt, dotted white, with its long thorny tail and the two little fins on it).
#   python art_redraw556.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def sidebody(spine, ws, nose):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def leg(d, pts, col, dark, w):
    """A jointed leg through pts: a dark line under a coloured one, a knob at each joint."""
    d.line(sc(pts), fill=OL, width=int((w + 1.4) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    for p in pts[1:-1]:
        d.ellipse(sc([(p[0] - w * 0.75, p[1] - w * 0.75), (p[0] + w * 0.75, p[1] + w * 0.75)]), fill=dark, outline=OL)


# ---------------- the snow crab
SC, SCD, SCL = (236, 150, 96, 255), (190, 104, 64, 255), (250, 226, 200, 255)


def snowcrab_side():
    rnd = random.Random(5561)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 104
    # the far legs first, darker, then the near ones: long, spindly, each a high knee and a long shin down to a point
    for far in (1, 0):
        lay = new(); ld = ImageDraw.Draw(lay)
        for k in range(4):
            bx = cx - 18 + k * 12 + (4 if far else 0)
            span = (-1 if k < 2 else 1) * (40 + abs(k - 1.5) * 18)
            knee = (bx + span * 0.5, cy - 30 - (6 if far else 0) - rnd.uniform(0, 6))
            foot = (bx + span, cy + 70 - (8 if far else 0))
            leg(ld, [(bx, cy + 6), knee, ((knee[0] + foot[0]) / 2 + span * 0.08, (knee[1] + foot[1]) / 2), foot], SCD if far else SC, (150, 80, 50, 255), 3.2)
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the claws, small, folded in front
    leg(d, [(cx + 22, cy + 8), (cx + 36, cy + 20), (cx + 46, cy + 12)], SC, SCD, 4)
    d.polygon(sc([(cx + 44, cy + 6), (cx + 58, cy + 8), (cx + 54, cy + 14), (cx + 58, cy + 18), (cx + 44, cy + 18)]), fill=SC, outline=OL)
    # the carapace: round, low, pebbled on top and white beneath
    car = blob(cx, cy, 34, 22, 80)
    c = new(); ImageDraw.Draw(c).polygon(sc(car), fill=SC)
    im.alpha_composite(outlined(c, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 40, cy + 6), (cx + 40, cy + 40)]), fill=SCL)
    sd.ellipse(sc([(cx - 26, cy - 22), (cx + 10, cy - 6)]), fill=(252, 196, 150, 255))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), car))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(0.3, 0.9)
        x, y = cx + math.cos(a) * 32 * r, cy + math.sin(a) * 20 * r
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(214, 124, 78, 255))
    # the eyes, on short stalks, and the little antennae
    for ex in (cx + 22, cx + 28):
        d.line(sc([(ex - 2, cy - 14), (ex, cy - 24)]), fill=OL, width=int(2.4 * S))
        d.ellipse(sc([(ex - 3, cy - 29), (ex + 3, cy - 23)]), fill=(30, 24, 20, 255), outline=OL)
    d.line(sc([(cx + 30, cy - 12), (cx + 42, cy - 26)]), fill=SCD, width=max(1, int(1 * S)))
    return im


def snowcrab_top():
    rnd = random.Random(5562)
    im = new()
    cx, cy = 112, 112
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):
        for k in range(4):
            by = cy - 12 + k * 10
            a = math.radians(-40 + k * 26)
            knee = (cx + s * (30 + math.cos(a) * 30), by + math.sin(a) * 30)
            foot = (cx + s * (30 + math.cos(a) * 82), by + math.sin(a) * 82)
            leg(ld, [(cx + s * 24, by), knee, foot], SC, SCD, 3.4)
        leg(ld, [(cx + s * 14, cy - 22), (cx + s * 22, cy - 40), (cx + s * 12, cy - 50)], SC, SCD, 4.4)       # the claws
        ld.polygon(sc([(cx + s * 8, cy - 48), (cx + s * 16, cy - 60), (cx + s * 20, cy - 52), (cx + s * 14, cy - 46)]), fill=SC, outline=OL)
    im.alpha_composite(lay)
    car = blob(cx, cy, 30, 28, 80)
    c = new(); ImageDraw.Draw(c).polygon(sc(car), fill=SC)
    im.alpha_composite(outlined(c, 1.0))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 22, cy - 26), (cx + 6, cy - 4)]), fill=(252, 196, 150, 255))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), car))
    d = ImageDraw.Draw(im)
    for _ in range(40):
        a = rnd.uniform(0, math.pi * 2); r = math.sqrt(rnd.uniform(0.05, 0.85))
        x, y = cx + math.cos(a) * 28 * r, cy + math.sin(a) * 26 * r
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(214, 124, 78, 255))
    d.line(sc(spline([(cx - 14, cy - 6), (cx, cy + 4), (cx + 14, cy - 6)], 6)), fill=SCD, width=max(1, int(1 * S)))
    for ex in (cx - 6, cx + 6):
        d.ellipse(sc([(ex - 3, cy - 33), (ex + 3, cy - 27)]), fill=(30, 24, 20, 255), outline=OL)
    return im


# ---------------- the grave hag
GH, GHD, GHL = (236, 150, 160, 255), (190, 100, 118, 255), (250, 206, 210, 255)


def slime(im, x, y, rnd, n=7):
    s = new(); sd = ImageDraw.Draw(s)
    for _ in range(n):
        dx, dy = rnd.uniform(-4, 14), rnd.uniform(4, 22)
        r = rnd.uniform(4, 8)
        sd.ellipse(sc([(x + dx - r, y + dy - r), (x + dx + r, y + dy + r)]), fill=(250, 250, 244, 120))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(2.2 * S)))


def gravehag_side():
    rnd = random.Random(5563)
    spine = [(196 - t * 6.2, 110 + math.sin(t * 0.28) * 8) for t in range(30)]
    ws = [22, 24, 24, 23, 21, 18, 13, 5]
    top, bot = sidebody(spine, ws, 0.08)
    body = poly(top, bot)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    n = len(top)
    up = [(top[i][0], top[i][1] - 7 * min(1.0, (n - 1 - i) / 3.0 if i > n - 4 else 1.0) * min(1.0, (i - n * 0.62) / 4.0)) for i in range(int(n * 0.62), n)]
    dn = [(bot[i][0], bot[i][1] + 6 * min(1.0, (i - n * 0.72) / 4.0)) for i in range(int(n * 0.72), n)]
    end = spine[-1]
    fd.polygon(sc(up + [(end[0] - 9, end[1])] + dn[::-1]), fill=(226, 136, 150, 230))                               # the low fin fold round its paddle tail
    for (a, L) in ((-0.6, 12), (-0.25, 15), (0.1, 15), (0.45, 12), (0.8, 10)):                                      # the barbels round its mouth
        fd.line(sc(spline([(198, 110), (198 + math.cos(a) * L * 0.6, 110 + math.sin(a) * L * 0.6 - 2), (198 + math.cos(a) * L, 110 + math.sin(a) * L)], 6)), fill=GH, width=int(2.4 * S))
    im.alpha_composite(outlined(fl, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=GH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(top), fill=GHD, width=int(9 * S)); shd.line(sc(bot), fill=GHL, width=int(9 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    # the eyespots sunk under the skin, the round mouth, the gill pores, and the slime pores down its side
    glowdot(im, 184, 104, 4, (120, 60, 70, 140), 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(195, 108), (201, 114)]), fill=(120, 50, 60, 255), outline=OL)
    for k in range(4):
        x = 166 - k * 5
        p = at(bot, x)
        d.ellipse(sc([(x - 1.6, p[1] - 9), (x + 1.6, p[1] - 6)]), fill=GHD)
    for k in range(9):
        x = 150 - k * 13
        p = at(bot, x)
        d.ellipse(sc([(x - 1.4, p[1] - 5), (x + 1.4, p[1] - 2.2)]), fill=(250, 244, 240, 255), outline=GHD)
        if k % 3 == 1: slime(im, x, p[1] - 2, rnd)
        d = ImageDraw.Draw(im)
    for _ in range(26):                                                    # the mottle
        x = rnd.uniform(40, 190); p, q = at(top, x), at(bot, x)
        y = rnd.uniform(p[1] + 3, q[1] - 3)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=GHD)
    return im


def gravehag_top():
    rnd = random.Random(5564)
    cx = 112
    spine = [(cx + math.sin(t * 0.3) * 8, 16 + t * 6.4) for t in range(30)]
    top, bot = nosed(spine, [16, 18, 18, 17, 16, 14, 10, 4], 0.06)
    body = poly(top, bot)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(p[0] - 11, p[1]) for p in spine[-9:]] + [(spine[-1][0], spine[-1][1] + 8)] + [(p[0] + 11, p[1]) for p in spine[-9:]][::-1]), fill=(226, 136, 150, 230))
    for a in (-2.4, -2.0, -1.57, -1.14, -0.74):
        fd.line(sc(spline([(spine[0][0], 16), (spine[0][0] + math.cos(a) * 8, 16 + math.sin(a) * 8), (spine[0][0] + math.cos(a) * 14, 16 + math.sin(a) * 14)], 6)), fill=GH, width=int(2.2 * S))
    im.alpha_composite(outlined(fl, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=GH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); ImageDraw.Draw(sh).line(sc(spine), fill=GHD, width=int(5 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(8):
            p = spine[4 + k * 3]
            d.ellipse(sc([(p[0] + s * 6.5 - 1.3, p[1] - 1.3), (p[0] + s * 6.5 + 1.3, p[1] + 1.3)]), fill=(250, 244, 240, 255), outline=GHD)
            if k % 3 == 1: slime(im, p[0] + s * 10 - 5, p[1] - 10, rnd, 5); d = ImageDraw.Draw(im)
    return im


# ---------------- the giant sea spider
SP, SPD, GUTC = (238, 226, 210, 255), (200, 180, 160, 255), (190, 80, 60, 255)


def spider_leg(d, pts, w):
    d.line(sc(pts), fill=OL, width=int((w + 1.4) * S), joint='curve')
    d.line(sc(pts), fill=SP, width=int(w * S), joint='curve')
    d.line(sc(pts), fill=GUTC, width=max(1, int(w * 0.38 * S)), joint='curve')         # its gut, running down each leg
    for p in pts[1:-1]:
        d.ellipse(sc([(p[0] - w * 0.7, p[1] - w * 0.7), (p[0] + w * 0.7, p[1] + w * 0.7)]), fill=SPD, outline=OL)


def spider_side():
    im = new()
    cx, cy = 112, 92
    for far in (1, 0):
        lay = new(); ld = ImageDraw.Draw(lay)
        for k in range(4):
            bx = cx - 15 + k * 10
            s = -1 if k < 2 else 1
            reach = 46 + abs(k - 1.5) * 22 - (8 if far else 0)
            knee = (bx + s * reach * 0.35, cy - 40 - abs(k - 1.5) * 8)
            mid = (bx + s * reach * 0.75, cy - 20)
            foot = (bx + s * reach, cy + 66 - (10 if far else 0))
            spider_leg(ld, [(bx, cy), knee, mid, foot], 3.0 if far else 3.6)
        if far: lay = Image.blend(Image.new('RGBA', lay.size, (0, 0, 0, 0)), lay, 0.75)
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # the body: hardly thicker than a leg, segmented, the eye tubercle on top and the long proboscis in front
    d.line(sc([(cx - 24, cy), (cx + 24, cy)]), fill=OL, width=int(9 * S))
    d.line(sc([(cx - 24, cy), (cx + 24, cy)]), fill=SP, width=int(7 * S))
    for k in range(4): d.line(sc([(cx - 15 + k * 10, cy - 3), (cx - 15 + k * 10, cy + 3)]), fill=SPD, width=max(1, int(1 * S)))
    d.polygon(sc([(cx + 22, cy - 3), (cx + 46, cy - 1), (cx + 48, cy + 1), (cx + 22, cy + 3)]), fill=SP, outline=OL)
    d.polygon(sc([(cx + 10, cy - 3), (cx + 13, cy - 11), (cx + 16, cy - 3)]), fill=SP, outline=OL)
    d.ellipse(sc([(cx + 11.4, cy - 10), (cx + 14.6, cy - 7)]), fill=(30, 24, 20, 255))
    d.line(sc([(cx - 24, cy), (cx - 34, cy - 4)]), fill=OL, width=int(3 * S))        # the little abdomen stub
    return im


def spider_top():
    im = new()
    cx, cy = 112, 112
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):
        for k in range(4):
            by = cy - 18 + k * 12
            a = math.radians(-50 + k * 33)
            knee = (cx + s * (6 + math.cos(a) * 34), by + math.sin(a) * 34)
            mid = (cx + s * (6 + math.cos(a) * 64), by + math.sin(a) * 64 + 4)
            foot = (cx + s * (6 + math.cos(a) * 92), by + math.sin(a) * 92 + 12)
            spider_leg(ld, [(cx + s * 4, by), knee, mid, foot], 3.6)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, cy - 24), (cx, cy + 24)]), fill=OL, width=int(10 * S))
    d.line(sc([(cx, cy - 24), (cx, cy + 24)]), fill=SP, width=int(8 * S))
    d.polygon(sc([(cx - 3, cy - 22), (cx - 1, cy - 50), (cx + 1, cy - 50), (cx + 3, cy - 22)]), fill=SP, outline=OL)
    for ex in (cx - 2, cx + 2): d.ellipse(sc([(ex - 1.4, cy - 16), (ex + 1.4, cy - 13)]), fill=(30, 24, 20, 255))
    return im


# ---------------- the frost ray
FR, FRD, FRL = (166, 204, 230, 255), (120, 160, 196, 255), (214, 236, 248, 255)


def ray_disc(rnd, squash):
    """The skate from above, snout at the top; squash < 1 flattens it as if seen from a little above."""
    im = new()
    cx, cy = 112, 100
    disc = [(cx, cy - 66), (cx + 18, cy - 36), (cx + 72, cy + 6), (cx + 62, cy + 18), (cx + 22, cy + 40), (cx + 10, cy + 50),
            (cx - 10, cy + 50), (cx - 22, cy + 40), (cx - 62, cy + 18), (cx - 72, cy + 6), (cx - 18, cy - 36)]
    disc = spline(disc + [disc[0]], 8)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.line(sc([(cx, cy + 40), (cx, cy + 118)]), fill=FR, width=int(6 * S))                             # the long tail
    for y in (cy + 82, cy + 100):                                                                       # its two little fins
        fd.polygon(sc([(cx - 2, y), (cx, y - 10), (cx + 2, y)]), fill=FR)
    fd.polygon(sc([(cx - 14, cy + 46), (cx - 26, cy + 62), (cx - 8, cy + 56)]), fill=FRD)                 # the pelvic lobes
    fd.polygon(sc([(cx + 14, cy + 46), (cx + 26, cy + 62), (cx + 8, cy + 56)]), fill=FRD)
    im.alpha_composite(outlined(fl, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(disc), fill=FR)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 30, cy - 30), (cx + 30, cy + 30)]), fill=FRL)
    for s in (-1, 1): sd.line(sc([(cx + s * 20, cy - 10), (cx + s * 66, cy + 10)]), fill=FRD, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(9 * S)), disc))
    dl = new(); dd = ImageDraw.Draw(dl)
    for _ in range(70):                                                                                 # dotted white like the salt it lies on
        x, y = rnd.uniform(cx - 70, cx + 70), rnd.uniform(cy - 60, cy + 48)
        r = rnd.uniform(1, 2.6)
        dd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 252, 255, 255))
    im.alpha_composite(clip_to(dl, disc))
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                                  # the thorns down its back and tail
        y = cy - 6 + k * 13
        d.polygon(sc([(cx - 2, y + 2), (cx, y - 3), (cx + 2, y + 2)]), fill=(244, 248, 252, 255), outline=OL)
    for ex in (cx - 9, cx + 9):
        d.ellipse(sc([(ex - 4, cy - 28), (ex + 4, cy - 20)]), fill=(30, 40, 50, 255), outline=OL)
        d.ellipse(sc([(ex - 2.4, cy - 19), (ex + 2.4, cy - 15)]), fill=FRD, outline=OL)                  # the spiracles behind them
        d.ellipse(sc([(ex - 1.6, cy - 27), (ex, cy - 25.4)]), fill=(240, 250, 255, 255))
    if squash < 1:
        bb = im.getbbox()
        crop = im.crop(bb)
        crop = crop.resize((int(crop.width * squash), crop.height), Image.LANCZOS)
        out = new(); out.alpha_composite(crop, (112 * S - crop.width // 2, bb[1]))
        return out.rotate(-90, resample=Image.BICUBIC, expand=False)
    return im


save_all('Fish_Pit_SnowCrab', snowcrab_side(), snowcrab_top())
save_all('Fish_Pit_GraveHag', gravehag_side(), gravehag_top())
save_all('Fish_Pit_GiantSeaSpider', spider_side(), spider_top())
save_all('Fish_Pit_FrostRay', ray_disc(random.Random(5565), 0.5), ray_disc(random.Random(5565), 1.0))
print('ok')
