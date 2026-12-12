# The drowned school's student souls (PitSchoolSouls.cs): a pale child in a school cap, satchel strap across, socks
# down, fading out below the knees. Graphic_Multi: _south, _east, _north (west is the east flipped). 128x128.
from PIL import Image, ImageDraw, ImageFilter
import os
OUT = 'D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source/staged/files/Textures/OpenSeas/Cesspit/Souls/'
S = 128
PALE = (214, 230, 240); SHADE = (150, 175, 196); DARK = (40, 52, 70); STRAP = (120, 140, 160)

def fade(im):
    # the legs fade out to nothing; the whole figure is half there
    px = im.load()
    for y in range(S):
        f = 1.0 if y < 84 else max(0.0, 1.0 - (y - 84) / 30.0)
        for x in range(S):
            r, g, b, a = px[x, y]
            px[x, y] = (r, g, b, int(a * f * 0.78))
    return im

def glow(im):
    halo = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    a = im.split()[3].filter(ImageFilter.GaussianBlur(5))
    halo.putalpha(a.point(lambda v: int(v * 0.45)))
    hc = Image.new('RGBA', (S, S), (180, 215, 255, 255)); hc.putalpha(halo.split()[3])
    return Image.alpha_composite(hc, im)

def south():
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle((44, 52, 84, 92), 10, fill=PALE + (255,), outline=SHADE + (255,), width=2)      # jumper
    d.polygon([(58, 52), (70, 52), (64, 62)], fill=(255, 255, 255, 255))                             # collar
    d.line([(64, 58), (64, 76)], fill=SHADE + (255,), width=3)                                        # tie
    d.line([(46, 54), (80, 88)], fill=STRAP + (255,), width=4)                                        # satchel strap
    d.rounded_rectangle((36, 56, 46, 86), 5, fill=PALE + (255,), outline=SHADE + (255,), width=2)     # arms
    d.rounded_rectangle((82, 56, 92, 86), 5, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rectangle((48, 90, 80, 100), fill=SHADE + (255,))                                               # shorts
    d.rectangle((51, 100, 60, 118), fill=PALE + (255,)); d.rectangle((68, 100, 77, 118), fill=PALE + (255,))   # legs, socks down
    d.ellipse((46, 18, 82, 54), fill=PALE + (255,), outline=SHADE + (255,), width=2)                  # head
    d.chord((44, 12, 84, 40), 180, 360, fill=SHADE + (255,)); d.rectangle((44, 26, 88, 30), fill=SHADE + (255,))   # cap and peak
    d.ellipse((54, 33, 61, 41), fill=DARK + (255,)); d.ellipse((67, 33, 74, 41), fill=DARK + (255,))  # eyes, dark and round
    d.arc((59, 43, 69, 49), 200, 340, fill=DARK + (200,), width=2)                                     # a small sad mouth
    return glow(fade(im))

def east():
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle((26, 58, 44, 84), 4, fill=STRAP + (255,))                                      # satchel behind
    d.rounded_rectangle((48, 52, 80, 92), 10, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rounded_rectangle((60, 56, 72, 86), 5, fill=PALE + (255,), outline=SHADE + (255,), width=2)     # arm, reaching a little
    d.rounded_rectangle((68, 70, 90, 78), 4, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rectangle((50, 90, 78, 100), fill=SHADE + (255,))
    d.rectangle((56, 100, 66, 118), fill=PALE + (255,))
    d.ellipse((46, 18, 82, 54), fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.chord((44, 12, 82, 40), 180, 360, fill=SHADE + (255,)); d.rectangle((60, 26, 92, 30), fill=SHADE + (255,))
    d.ellipse((70, 33, 77, 41), fill=DARK + (255,))
    return glow(fade(im))

def north():
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle((44, 52, 84, 92), 10, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rounded_rectangle((50, 58, 78, 84), 5, fill=STRAP + (255,), outline=DARK + (120,), width=2)      # the satchel on its back
    d.line([(52, 62), (76, 62)], fill=DARK + (120,), width=2)
    d.rounded_rectangle((36, 56, 46, 86), 5, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rounded_rectangle((82, 56, 92, 86), 5, fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.rectangle((48, 90, 80, 100), fill=SHADE + (255,))
    d.rectangle((51, 100, 60, 118), fill=PALE + (255,)); d.rectangle((68, 100, 77, 118), fill=PALE + (255,))
    d.ellipse((46, 18, 82, 54), fill=PALE + (255,), outline=SHADE + (255,), width=2)
    d.chord((44, 12, 84, 44), 180, 360, fill=SHADE + (255,))
    return glow(fade(im))

os.makedirs(OUT, exist_ok=True)
south().save(OUT + 'StudentSoul_south.png'); east().save(OUT + 'StudentSoul_east.png'); north().save(OUT + 'StudentSoul_north.png')
sheet = Image.new('RGBA', (S * 3, S), (20, 28, 40, 255))
for i, n in enumerate(['south', 'east', 'north']):
    im = Image.open(OUT + 'StudentSoul_%s.png' % n); sheet.alpha_composite(im, (i * S, 0))
sheet.resize((S * 6, S * 2), Image.NEAREST).save('C:/Users/ripan/AppData/Local/Temp/claude/s/215579121864/scratchpad/souls.png')
print('ok')
