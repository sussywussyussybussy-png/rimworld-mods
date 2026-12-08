# ART POLISH, THE FURNITURE. The lighting pass of DishPolishRest.py (its shade() is used as it is), without the
# soft shadow, for the bar's small furniture: the menu stand, the herb shelf, the patron's seat, the painted
# screen, the cat bowl, the framed coin, the lucky cat and the lantern (and the framed firsts and the strongbox,
# which came later). As in DishPolishSmall.py, the pictures as they were are kept in unlit/ beside this file: the
# first run copies each one there, and every run lights from that copy, so running it twice lights nothing twice.
# Run from the mod's root:  python3 Source/AudioGen/cloud/DishPolishFurniture.py
import os
import shutil
import sys
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from DishPolishRest import shade, HERE, OUT

FURNITURE = ['MenuStand', 'HerbShelf', 'PatronSeat', 'PaintedScreen', 'CatBowl', 'LuckCoin', 'LuckyCat', 'BarLantern',
             'FramedFirst', 'Strongbox']

if __name__ == '__main__':
    for name in FURNITURE:
        src = HERE + name + '.png'
        if not os.path.exists(src):
            if not os.path.exists(OUT + name + '.png'):
                print('no picture of ' + name + ', skipped')
                continue
            shutil.copyfile(OUT + name + '.png', src)
        shade(Image.open(src), shadow=False, strength=0.85).save(OUT + name + '.png')
        print('lit ' + name)
