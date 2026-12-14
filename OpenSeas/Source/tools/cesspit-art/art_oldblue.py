# Old Blue (PitOldBlue.cs), the drowned kitchen's leviathan: a lobster as long as a cart, the one that got out of the
# pot, seen from above as a lobster is best known: blue-black and speckled the way a live one is, a smooth carapace with
# a spiked rostrum, eyes on stalks, two long red feelers sweeping out, a great knobbled crusher claw on one side and a
# slim toothed cutter claw on the other, four pairs of walking legs, a segmented tail ending in a fan; and scalded red
# down one side and along the cutter claw where the water was already on the boil. Its trophy, the crusher claw mounted
# on a copper pot lid (OS_PitOldBlueClaw); and its two dishes, old blue thermidor (rounds of tail in the half-shell under
# a browned mustard cream, on a copper platter) and old blue odori (raw tail slices fanned back in the blue shell on
# crushed ice, lemon, feelers laid over).
#   python art_oldblue.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

BL, BLD, BLL = (40, 56, 110, 255), (18, 24, 52, 255), (90, 120, 200, 255)
RED, REDD, REDL = (200, 64, 40, 255), (130, 32, 20, 255), (240, 120, 80, 255)
COP, COPD, COPL = (200, 116, 60, 255), (130, 66, 30, 255), (240, 170, 110, 255)
FEEL = (190, 70, 50, 255)


def lw(w): return max(1, int(w * S))


K, OFF = 1.0, 0.0      # lobster_top draws shrunk about the middle and shifted, so the long claws and tail both fit


def sc(pts): return [(((x - 112) * K + 112) * S, ((y - 112) * K + 112 + OFF) * S) for x, y in pts]


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def soft(out, body, ellipses, blur=5):
    sh = new(); sd = ImageDraw.Draw(sh)
    for box, col in ellipses: sd.ellipse(sc(box), fill=col)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))


def scald_mix(c, t):
    return tuple(int(c[k] + (RED[k] - c[k]) * t) for k in range(3)) + (255,)


def speckle(out, shape, rnd, n, box):
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(0.5, 1.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([BLD, BLL[:3] + (180,), (20, 20, 30, 200)]))
    out.alpha_composite(clip_to(sp, shape))


def scald_over(out, shape, x0, x1):
    """Red laid over the right side of a shape, fading in from x0 to x1."""
    g = new(); gd = ImageDraw.Draw(g)
    steps = 12
    for k in range(steps):
        t = (k + 1) / steps
        x = x0 + (x1 - x0) * k / steps
        gd.rectangle(sc([(x, 0), (W, W)]), fill=RED[:3] + (int(30 + 14 * k),))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), shape))


def leg(d, pts, w, col):
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve')
    d.line(sc(pts), fill=col, width=lw(w), joint='curve')
    for q in pts[1:-1]:
        d.ellipse(sc([(q[0] - w * 0.4, q[1] - w * 0.4), (q[0] + w * 0.4, q[1] + w * 0.4)]), fill=OL)


def crusher(d, base, rnd, scale=1.0, col=BL, dark=BLD, light=BLL):
    """The big knobbled claw: a fat palm and a short thick finger, molars along the inside. Opens upward."""
    bx, by = base
    s = scale
    palm = spline([(bx - 14 * s, by), (bx - 22 * s, by - 18 * s), (bx - 20 * s, by - 40 * s), (bx - 8 * s, by - 52 * s), (bx + 6 * s, by - 50 * s), (bx + 14 * s, by - 34 * s), (bx + 14 * s, by - 10 * s), (bx + 6 * s, by + 2 * s)], 10)
    d.polygon(sc(palm), fill=col, outline=OL)
    d.line(sc(spline([(bx - 16 * s, by - 10 * s), (bx - 16 * s, by - 34 * s), (bx - 6 * s, by - 46 * s)], 6)), fill=light, width=lw(2.0 * s))
    # the thumb-finger, short and thick, closing over the top
    fing = spline([(bx + 2 * s, by - 46 * s), (bx + 16 * s, by - 58 * s), (bx + 16 * s, by - 74 * s), (bx + 6 * s, by - 72 * s), (bx + 2 * s, by - 60 * s), (bx - 6 * s, by - 50 * s)], 8)
    d.polygon(sc(fing), fill=col, outline=OL)
    d.line(sc(spline([(bx + 4 * s, by - 52 * s), (bx + 12 * s, by - 62 * s), (bx + 12 * s, by - 70 * s)], 5)), fill=dark, width=lw(1.4 * s))
    for k in range(5):                                                        # knobbles
        x, y = bx - 14 * s + rnd.uniform(0, 22) * s, by - 8 * s - rnd.uniform(0, 36) * s
        d.ellipse(sc([(x - 1.6 * s, y - 1.6 * s), (x + 1.6 * s, y + 1.6 * s)]), fill=light)
    d.polygon(sc([(bx - 8 * s, by - 48 * s), (bx + 2 * s, by - 50 * s), (bx + 14 * s, by - 60 * s), (bx + 4 * s, by - 56 * s)]), fill=(20, 16, 24, 255), outline=OL)   # the gape
    for k in range(4):                                                        # the blunt molars
        x, y = bx - 4 * s + k * 4.4 * s, by - 50 * s - k * 2.4 * s
        d.ellipse(sc([(x - 1.6 * s, y - 1.6 * s), (x + 1.6 * s, y + 1.6 * s)]), fill=(230, 220, 200, 255), outline=OL)


def cutter(d, base, rnd, col, dark, light, scale=1.0):
    """The slim cutter claw: a long narrow palm and two long fingers with fine teeth. Opens upward."""
    bx, by = base
    s = scale
    palm = spline([(bx - 8 * s, by), (bx - 12 * s, by - 24 * s), (bx - 8 * s, by - 46 * s), (bx + 2 * s, by - 50 * s), (bx + 10 * s, by - 40 * s), (bx + 10 * s, by - 16 * s), (bx + 6 * s, by)], 10)
    d.polygon(sc(palm), fill=col, outline=OL)
    d.line(sc([(bx - 8 * s, by - 8 * s), (bx - 7 * s, by - 40 * s)]), fill=light, width=lw(1.6 * s))
    for f, sign in ((-1, 1), (1, -1)):
        fx = bx + f * 4 * s
        pts = spline([(fx, by - 46 * s), (fx + f * 5 * s, by - 64 * s), (fx + f * 2 * s, by - 82 * s)], 6)
        d.line(sc(pts), fill=OL, width=lw(7 * s))
        d.line(sc(pts), fill=dark if f < 0 else col, width=lw(5 * s))
        for q in pts[2:-1]:
            d.polygon(sc([(q[0] - f * 2 * s, q[1] - 1 * s), (q[0] - f * 4.4 * s, q[1]), (q[0] - f * 2 * s, q[1] + 1 * s)]), fill=(236, 226, 206, 255))


def lobster_top(rnd):
    """Head at the top."""
    global K, OFF
    K, OFF = 0.76, 16.0
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    # the long red feelers, sweeping out and back
    for s in (-1, 1):
        pts = spline([(cx + s * 6, 52), (cx + s * 20, 30), (cx + s * 50, 14), (cx + s * 88, 18), (cx + s * 108, 40)], 12)
        d.line(sc(pts), fill=OL, width=lw(3.0), joint='curve')
        d.line(sc(pts), fill=FEEL, width=lw(1.8), joint='curve')
        for q in pts[2::3]: d.ellipse(sc([(q[0] - 0.7, q[1] - 0.7), (q[0] + 0.7, q[1] + 0.7)]), fill=REDD)
        sm = spline([(cx + s * 5, 54), (cx + s * 12, 40), (cx + s * 16, 32)], 4)     # the short feelers
        d.line(sc(sm), fill=OL, width=lw(2.4)); d.line(sc(sm), fill=FEEL, width=lw(1.2))
    # the walking legs, four pairs
    for k in range(4):
        y = 86 + k * 9
        for s in (-1, 1):
            col = BL if s < 0 else scald_mix(BL, 0.8)
            leg(d, [(cx + s * 18, y), (cx + s * 34, y - 4 + k), (cx + s * 44, y + 6 + k * 2), (cx + s * 48, y + 16 + k * 2)], 2.4, col)
    # the arms out to the claws
    for s in (-1, 1):
        col = BL if s < 0 else scald_mix(BL, 0.85)
        leg(d, [(cx + s * 14, 76), (cx + s * 34, 72), (cx + s * 48, 60)], 6.0, col)
    crusher(d, (cx - 52, 66), rnd, 1.3)
    cutter(d, (cx + 50, 64), rnd, RED, REDD, REDL, 1.3)
    # the tail: six segments and the fan
    segs = []
    y = 122
    for k in range(6):
        w = 38 - k * 2.6
        segs.append((y, w))
        y += 11.5
    fan = new(); fd = ImageDraw.Draw(fan)
    ty = y
    for k, (dx, ln) in enumerate(((-26, 22), (-13, 26), (0, 28), (13, 26), (26, 22))):
        pts = [(cx + dx * 0.4 - 6, ty - 2), (cx + dx - 8, ty + ln), (cx + dx, ty + ln + 4), (cx + dx + 8, ty + ln), (cx + dx * 0.4 + 6, ty - 2)]
        fd.polygon(sc(pts), fill=scald_mix(BL, 0.35 if dx > 0 else 0.0))
        fd.line(sc([(cx + dx * 0.5, ty), (cx + dx, ty + ln)]), fill=BLD, width=lw(0.8))
    im.alpha_composite(outlined(fan, 1.0))
    tail = new(); td = ImageDraw.Draw(tail)
    for (sy, w) in segs[::-1]:
        td.rounded_rectangle(sc([(cx - w / 2, sy - 2), (cx + w / 2, sy + 12)]), radius=5 * S, fill=BL, outline=OL, width=lw(1.2))
        td.line(sc([(cx - w / 2 + 3, sy + 1), (cx + w / 2 - 3, sy + 1)]), fill=BLL, width=lw(1.0))
        for s in (-1, 1): td.polygon(sc([(cx + s * w / 2, sy + 2), (cx + s * (w / 2 + 4), sy + 8), (cx + s * w / 2, sy + 11)]), fill=BLD, outline=OL)
    tshape = [(cx - 20, 118), (cx + 20, 118), (cx + 16, ty + 2), (cx - 16, ty + 2)]
    speckle(tail, tshape, rnd, 60, (cx - 20, 118, cx + 20, ty))
    scald_over(tail, tshape, cx - 4, cx + 22)
    im.alpha_composite(tail)
    # the carapace: smooth, rounded, a groove across, the spiked rostrum
    cara = spline([(cx, 48), (cx + 16, 56), (cx + 22, 78), (cx + 22, 108), (cx + 16, 124), (cx, 128), (cx - 16, 124), (cx - 22, 108), (cx - 22, 78), (cx - 16, 56), (cx, 48)], 8)
    out = outlined(layer_poly(cara, BL), 1.2)
    soft(out, cara, [([(cx - 18, 56), (cx - 2, 118)], BLL[:3] + (150,)), ([(cx + 4, 60), (cx + 24, 124)], BLD[:3] + (120,))], 4)
    speckle(out, cara, rnd, 90, (cx - 22, 48, cx + 22, 128))
    scald_over(out, cara, cx - 2, cx + 24)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(cx - 20, 90), (cx, 96), (cx + 20, 90)], 6)), fill=BLD, width=lw(1.4))
    od.line(sc([(cx, 56), (cx, 92)]), fill=BLD, width=lw(1.0))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 52), (cx, 30), (cx + 4, 52)]), fill=BL, outline=OL)                         # the rostrum
    for k in range(3): d.line(sc([(cx - 2, 44 - k * 5), (cx - 5, 42 - k * 5)]), fill=OL, width=lw(0.8))
    for s in (-1, 1):                                                                                     # the stalked eyes
        d.line(sc([(cx + s * 6, 54), (cx + s * 12, 46)]), fill=OL, width=lw(3.4))
        d.line(sc([(cx + s * 6, 54), (cx + s * 12, 46)]), fill=BL, width=lw(2.0))
        d.ellipse(sc([(cx + s * 12 - 3, 43), (cx + s * 12 + 3, 49)]), fill=(14, 14, 18, 255), outline=OL)
        d.ellipse(sc([(cx + s * 12 - 1.4, 44), (cx + s * 12, 45.4)]), fill=(200, 210, 230, 255))
    K, OFF = 1.0, 0.0
    return im


def claw_trophy():
    rnd = random.Random(9373)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(14, 22), (116, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the copper pot lid, round, with a rolled rim and its handle on top
    d.ellipse(sc([(10, 16), (118, 122)]), fill=COP, outline=OL, width=lw(1.6))
    d.ellipse(sc([(16, 22), (112, 116)]), fill=COPL, outline=COPD, width=lw(1.2))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(22, 26), (70, 70)]), fill=(255, 230, 190, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))
    d = ImageDraw.Draw(im)
    for k in range(3): d.arc(sc([(20 + k * 10, 26 + k * 10), (108 - k * 10, 112 - k * 10)]), 200, 340, fill=COPD, width=lw(0.8))
    d.rounded_rectangle(sc([(52, 10), (76, 20)]), radius=3 * S, fill=(60, 50, 44, 255), outline=OL)       # the handle
    # the claw, mounted diagonally across it
    big = Image.new('RGBA', (224 * S, 224 * S), (0, 0, 0, 0))
    bd = ImageDraw.Draw(big)
    crusher(bd, (112, 196), rnd, 2.2)
    big = big.rotate(-25, resample=Image.BICUBIC)
    small = big.resize((108 * S, 108 * S), Image.LANCZOS)
    im.alpha_composite(small, (12 * S, 14 * S))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(46, 104), (82, 112)]), radius=1 * S, fill=(230, 196, 120, 255), outline=OL)      # the brass plate
    for k in range(5): d.line(sc([(50 + k * 6, 108), (54 + k * 6, 108)]), fill=(150, 116, 60, 255), width=lw(0.5))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def half_shell(d, box, col, dark):
    x0, y0, x1, y1 = box
    pts = spline([(x0, (y0 + y1) / 2), (x0 + 8, y0), ((x0 + x1) / 2, y0 - 3), (x1 - 8, y0), (x1, (y0 + y1) / 2), (x1 - 8, y1), ((x0 + x1) / 2, y1 + 3), (x0 + 8, y1), (x0, (y0 + y1) / 2)], 8)
    d.polygon(sc(pts), fill=col, outline=OL)
    for k in range(5):
        x = x0 + 12 + k * (x1 - x0 - 24) / 4
        d.line(sc([(x, y0 + 1), (x + 2, y1 - 1)]), fill=dark, width=lw(1.0))


def thermidor():
    rnd = random.Random(9374)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 30), (124, 120)]), fill=(20, 16, 14, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 24), (124, 114)]), fill=COP, outline=OL, width=lw(1.6))                           # the copper platter
    d.ellipse(sc([(12, 30), (116, 108)]), fill=COPL, outline=COPD, width=lw(1))
    half_shell(d, (16, 48, 112, 92), BLD, (60, 80, 140, 255))                                          # the half-shell, blue-black
    d.polygon(sc(spline([(22, 70), (30, 54), (64, 50), (98, 54), (106, 70), (98, 86), (64, 90), (30, 86), (22, 70)], 8)), fill=(238, 206, 120, 255))   # the mustard cream
    for _ in range(40):                                                                                 # browned crust
        x, y = rnd.uniform(28, 100), rnd.uniform(54, 86)
        r = rnd.uniform(1.2, 3.4)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([(196, 130, 50, 255), (160, 96, 36, 255), (226, 170, 80, 255)]))
    for x in (40, 58, 76, 92):                                                                          # the rounds of tail showing through
        d.arc(sc([(x - 7, 60), (x + 7, 74)]), 200, 340, fill=(250, 236, 220, 255), width=lw(1.4))
    for (x, y) in ((24, 96), (104, 96), (30, 40)):                                                       # parsley
        for k in range(4): d.ellipse(sc([(x - 3 + k * 2, y - 2), (x + k * 2, y + 1)]), fill=(70, 140, 60, 255), outline=OL)
    d.polygon(sc([(98, 30), (108, 40), (104, 46), (94, 36)]), fill=(240, 220, 90, 255), outline=OL)      # lemon
    dsave(im, 'SignatureOldBlue')


def odori():
    rnd = random.Random(9375)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 32), (124, 122)]), fill=(20, 20, 30, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 28), (122, 116)]), fill=(214, 230, 240, 255), outline=OL, width=lw(1.4))           # the crushed ice
    for _ in range(70):
        x, y = rnd.uniform(14, 114), rnd.uniform(34, 110)
        r = rnd.uniform(1.4, 3.4)
        d.polygon(sc([(x - r, y), (x, y - r), (x + r, y + r * 0.3), (x, y + r)]), fill=rnd.choice([(240, 248, 255, 255), (190, 212, 228, 255), (226, 238, 248, 255)]))
    half_shell(d, (20, 50, 108, 90), BL, BLL)                                                          # the shell, still blue
    for k in range(7):                                                                                  # the slices fanned in it
        x = 30 + k * 11
        d.polygon(sc([(x, 56), (x + 10, 55), (x + 12, 84), (x + 2, 86)]), fill=(246, 244, 240, 235), outline=(190, 186, 180, 255))
        d.line(sc([(x + 2, 60), (x + 4, 82)]), fill=(240, 180, 170, 200), width=lw(1))
    for s in (-1, 1):                                                                                   # the feelers laid over it
        pts = spline([(64, 50), (64 + s * 20, 38), (64 + s * 48, 34), (64 + s * 60, 42)], 8)
        d.line(sc(pts), fill=OL, width=lw(2.6)); d.line(sc(pts), fill=FEEL, width=lw(1.4))
    for (x, y) in ((22, 98), (104, 98)):                                                                # lemon
        d.polygon(sc([(x - 8, y), (x, y - 6), (x + 8, y), (x, y + 4)]), fill=(240, 220, 90, 255), outline=OL)
    d.ellipse(sc([(56, 94), (72, 106)]), fill=(70, 40, 24, 255), outline=OL)                            # soy
    dsave(im, 'SignatureOldBlueOdori')


n = lobster_top(random.Random(9370))
e = n.rotate(-90, resample=Image.BICUBIC)
save_all('Fish_Pit_OldBlue', e, n)
claw_trophy().save(os.path.join(T, 'Cesspit', 'PitOldBlueClaw.png'))
thermidor()
odori()
print('ok')
