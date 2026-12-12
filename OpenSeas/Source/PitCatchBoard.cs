// TODAY'S CATCH (round 1282). A chalk board for the pit sushi bar (OS_PitCatchBoard, built on the cesspit's beach)
// names any of Bank's dishes made of a rare visitor (PitBiomes.Rares) lying in stock on its map: "Today's catch: ...".
// While it names one, word goes further: pit pilgrims (PitPilgrims) come within a day instead of in five to eight,
// one more of them comes, and the message says what they came for. ErrorOnce 81224499. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitCatchBoard
    {
        public const string Def = "OS_PitCatchBoard";
        static HashSet<string> rares;

        static bool Rare(ThingDef dish)
        {
            if (rares == null) rares = new HashSet<string>(PitBiomes.Rares.Values);
            ThingDef fish = PitDishes.FishOfDish(dish);
            return fish != null && rares.Contains(fish.defName);
        }

        public static bool Board(Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            return def != null && map != null && map.listerThings.ThingsOfDef(def).Count > 0;
        }

        // the rare visitors' dishes in stock on this map, by label (none: empty)
        public static List<string> Today(Map map)
        {
            var names = new List<string>();
            if (map == null) return names;
            List<Thing> food = map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
            for (int i = 0; i < food.Count; i++)
            {
                Thing t = food[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !Rare(t.def)) continue;
                string l = t.def.label;
                if (!names.Contains(l)) names.Add(l);
            }
            return names;
        }

        // what the board says, or null if there is no board here or nothing rare in stock
        public static string Line(Map map)
        {
            if (!Board(map)) return null;
            List<string> t = Today(map);
            return t.Count == 0 ? null : string.Join(", ", t.ToArray());
        }
    }

    public class Building_PitCatchBoard : Building
    {
        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            List<string> t = PitCatchBoard.Today(Map);
            string add = t.Count == 0 ? "Today's catch: nothing rare. The chalk is waiting." : "Today's catch: " + string.Join(", ", t.ToArray()) + ".";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }
}
