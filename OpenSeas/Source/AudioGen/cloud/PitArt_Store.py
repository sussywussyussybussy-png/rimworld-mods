# Art for the drowned department store's later rounds (Source/PitStore.cs), in the style of CesspitArt.py. Run from the
# mod's root:  python3 Source/AudioGen/cloud/PitArt_Store.py loyaltycard
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def loyaltycard():
    # Store round 1: the store's loyalty card, cream, tipped a little, a deep red band with gold lozenges like the shop
    # carpet across the top, and ten little boxes in two rows, seven stamped with a red ring, three still empty
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    card = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(card)
    cream, red, gold = (240, 228, 196, 255), (150, 30, 40, 255), (226, 186, 78, 255)
    d.rounded_rectangle([14, 30, 114, 98], 7, fill=cream, outline=OUTLINE, width=4)                    # the card
    d.rectangle([17, 33, 111, 52], fill=red)                                                           # the red band
    for x in range(26, 108, 14):                                                                       # gold lozenges
        d.polygon([(x, 37), (x + 5, 42), (x, 47), (x - 5, 42)], fill=gold)
    d.line([(16, 53), (112, 53)], fill=OUTLINE, width=2)
    for row in range(2):                                                                               # ten boxes
        for col in range(5):
            x0, y0 = 24 + col * 17, 59 + row * 17
            d.rectangle([x0, y0, x0 + 12, y0 + 12], fill=(250, 244, 226, 255), outline=(120, 96, 80, 255), width=2)
            if row * 5 + col < 7:
                d.ellipse([x0 + 1, y0 + 1, x0 + 11, y0 + 11], outline=(176, 40, 50, 255), width=3)   # a stamp
    d.line([(19, 56), (19, 92)], fill=(255, 252, 240, 255), width=2)                                   # light, upper left
    card = card.rotate(10, resample=Image.BICUBIC, center=(64, 64))
    im.alpha_composite(card)
    im.save(OUT + 'PitLoyaltyCard.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
