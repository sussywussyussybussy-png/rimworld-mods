# Batch D defs: the watermill, the pottery, the ropewalk, the apiary and the canal lock (their own defs file).
#   python defs_batchD.py "<...>/Source/staged/files/Defs/CesspitPlacesD.xml"
# Layers whose <features> should become 0 (done at merge, in Cesspit.xml): OS_CesspitLayer9_Mill, _Pottery, _Ropewalk,
# _Apiary, _Canal -- their layouts place the millstones, kilns, rope pegs, skeps and lock gates themselves.
import runpy, os
P = "PassThroughOnly"
ITEMS = [
    # the watermill
    ("MillWheel", "dry waterwheel", "The mill's great wheel of oak buckets, standing in its stone pit with not a drop under it. It turns all the same, very slowly, one bucket at a time, and each bucket comes up dripping with nothing.", 0.9, None, None, "(6,6)", "(3,5)"),
    ("SpurWheel", "great spur wheel", "The great spur wheel at the foot of the upright shaft, a wheel of oak with a hundred apple-wood cogs round its rim, driving the stones. Every cog was cut by hand and every one is worn the same. It is moving. You have to watch a cog for a long time to be sure.", 0.8, None, None, "(3.8,3.8)", "(3,3)"),
    ("SackHoist", "sack hoist", "A chain that comes down out of the dark through a pair of trap doors, a sack still hanging on its hook. Whoever was at the top let go of the rope and the sack stopped where it was, a foot off the floor, and has waited there since.", 0.4, P, None),
    ("GrainSacks", "sacks of grain", "Sacks of grain stacked against the mill wall, brought in by carts from the farms round about to be ground and never collected, each tied at the neck with a paper tag and a name on it in the miller's hand.", 0.6, None, None),
    ("MealArk", "meal ark", "A long wooden bin with its lid propped open, full to the brim with meal gone white and soft as snow, a tin scoop lying in it. A handprint in the meal, small, as if a child had reached in for a taste.", 0.6, None, None),
    # the pottery
    ("KickWheel", "kick wheel", "A potter's kick wheel and its seat, the heavy stone flywheel underneath worn smooth by a boot. On the wheel head stands a jug, thrown and left, the marks of the fingers still spiralling up it, never taken off to dry.", 0.5, None, None),
    ("GreenwareRack", "drying rack", "A rack of ware boards with the greenware set out on them to stiffen: jugs, bowls, chamber pots, a teapot without its spout. Grey and unfired, they should have melted back into mud long ago. They have not.", 0.6, None, None),
    ("UnfiredPots", "shelf of unfired pots", "A shelf of pots made to order and set upside down to wait for the kiln, each with a name scratched into its foot with a nail: a crock for one house, a bread pot for another, a little mug for somebody's christening.", 0.6, None, None),
    ("SlipTank", "slip tank", "A brick tank sunk in the floor, full of clay slip as thick and pale as cream. A paddle stands in it where somebody stopped stirring. The slip is still smooth on top, as if it had only just settled.", 0.4, None, None, "(2.4,2.4)", "(2,2)"),
    ("ClayHeap", "clay heap", "The clay store: a heap of wet clay under old sacking to keep it from drying, a spade left standing in it. It has not dried. Under the sacking it is still cold and wet and fresh, as if dug this morning.", 0.6, None, None),
    ("SaggarStack", "saggars", "Stacks of saggars, the fireclay boxes the ware goes into the kiln in, stacked up in bungs ready to be filled and carried in. Every one is empty. On the top of one somebody has written a date in chalk.", 0.7, None, None),
    ("WedgingBench", "wedging bench", "A heavy bench where the clay was wedged, slapped and cut and slapped again to get the air out of it. The cutting wire hangs over a lump cut clean in half. The two halves have not moved apart.", 0.5, None, None),
    # the ropewalk
    ("RopeWheel", "ropemaker's wheel", "The great wheel at the top of the walk, a boy's work to turn, driving a row of whirling hooks by a band. The yarns are still on the hooks, running away from them down the walk into the dark, and they are taut.", 0.8, None, None, "(3.6,3.6)", "(3,3)"),
    ("RopeJack", "jack", "The jack: an oak frame with three iron hooks on cranks, where the strands are hooked on to be twisted. One strand is on, and the other two hang loose beside it, as if the man were just reaching for them.", 0.6, None, None),
    ("RopeStake", "stake head", "A stake standing in the middle of the walk with a crossbar of pegs along its head, to hold the yarns off the floor. The yarns lie over it, running both ways out of sight, for a rope a quarter of a mile long that was never laid.", 0.4, None, None),
    ("HempHanks", "hemp hanks", "Hanks of combed hemp hung over a rail beside a hackle board bristling with iron teeth. The hemp is pale and dry and smells of summer fields, and of nothing at all from the sea.", 0.5, None, None),
    ("TarCopper", "tar copper", "A great copper set in brick over a dead fire, where the yarns were drawn through hot tar on their way to the walk. The tar has gone cold and hard as a floor. The winch over it still has the end of a yarn wound on.", 0.8, None, None, "(1.8,1.8)"),
    ("LayingSledge", "top and sledge", "The top, a grooved wooden cone that lays three strands into one, riding on its sledge weighted down with iron. It stopped halfway down the walk. Behind it is rope; in front of it, only strands.", 0.5, None, None, "(1.6,1.6)"),
    ("HawserCoil", "coil of hawser", "A coil of new hawser as big round as a cart wheel, flaked down on the floor and tied, a brown paper tag on it with the name of a ship that went down before it could be fetched.", 0.4, P, None, "(1.6,1.6)"),
    # the apiary
    ("LimeTree", "lime tree", "A lime tree in the drowned walled garden, its grey trunk smooth, its leaves heart-shaped and green in the dark. It is in flower. There is no scent down here, but the bees come all the same.", 0.4, None, None, "(3,3)"),
    ("BeeHive", "white hive", "A white wooden hive on its stand, its boxes stacked up under a little gabled roof, the landing board worn grey by feet. Put an ear to it and it is humming, low and steady, the sound of a summer afternoon.", 0.6, None, None),
    ("VeilAndSmoker", "veil and smoker", "The beekeeper's hat and veil hung on a nail by the door, and the smoker beside it with its little leather bellows. The smoker is warm. A thread of smoke comes from its spout and goes straight up through the water.", 0.2, P, None),
    ("HoneyExtractor", "honey extractor", "A tin drum on three legs with a crank on the lid, for spinning the honey out of the combs. A jar stands under its tap, half full. Turn the crank and somewhere a jar fills a little more.", 0.6, None, None),
    ("HoneyFrames", "rack of honey frames", "A rack of wooden frames of comb waiting to go into the extractor, some sealed with white wax, some empty and dark. The honey in them is still runny and still gold.", 0.5, None, None),
    # the canal lock
    ("Narrowboat", "narrowboat", "A narrowboat moored in the pound above the top gate, painted in roses and castles, her name in gold on the cabin side and her load under a sheet lashed down. She was entered in the ledger and never let through. The stove in her cabin is lit.", 0.9, None, None, "(2.2,10.1)", "(2,9)"),
    ("PaddleGear", "paddle gear", "The paddle gear on the lockside: an iron post with its rack and pinion and a ratchet catch, worn bright where a windlass went on a hundred thousand times. The catch is down. Somebody is holding the water back.", 0.4, None, None),
    ("LockSill", "lock-keeper's sill", "The lock-keeper's window sill, the ledger open on it at the last day with a column of boats' names, and beside the frame the windlass on its hook. Every boat in the column is ticked through but the last few.", 0.5, None, None),
]
LAYERS_TO_ZERO = []      # never here: this edits Cesspit.xml (see the list at the top)
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
