// SULKING (round 1218). A creature of the cesspit that only ever comes out at night (in some place's
// night life and no place's day life), kept by the colony (its faction is the player's: lassoed, tamed), sulks by day
// where it is (between 6 and 20 by that map's clock): hediff OS_PitSulking, slower (move speed x0.7) and, as a
// curiosity few have seen awake by daylight, worth more (market value x1.3). At night it is itself again (the hediff
// goes). A message the first time each one sulks, this session. A GameComponent, every 2500 ticks over every map,
// ErrorOnce 81224446. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class PitSulk : GameComponent
    {
        public const string Def = "OS_PitSulking";
        static HashSet<string> nightOnly;
        static readonly HashSet<int> told = new HashSet<int>();

        public PitSulk(Game g) { }

        public static bool NightOnly(string defName)
        {
            if (nightOnly == null)
            {
                var night = new HashSet<string>();
                var day = new HashSet<string>();
                for (int i = 0; i < PitBiomes.All.Count; i++)
                {
                    PitBiome b = PitBiomes.All[i];
                    for (int j = 0; j < b.night.Length; j++) night.Add(b.night[j]);
                    for (int j = 0; j < b.day.Length; j++) day.Add(b.day[j]);
                }
                night.ExceptWith(day);
                nightOnly = night;
            }
            return nightOnly.Contains(defName);
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 1217) return;
            try { Look(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sulking night creatures: " + e, 81224446); }
        }

        static void Look()
        {
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                int h = GenLocalDate.HourOfDay(map);
                bool day = h >= 6 && h < 20;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead || f.Fish == null || f.Faction != Faction.OfPlayer || f.health == null || !NightOnly(f.Fish.defName)) continue;
                    Hediff s = f.health.hediffSet.GetFirstHediffOfDef(def);
                    if (day && s == null)
                    {
                        f.health.AddHediff(HediffMaker.MakeHediff(def, f));
                        if (!told.Contains(f.thingIDNumber))
                        {
                            told.Add(f.thingIDNumber);
                            Messages.Message("The " + f.Fish.label + " is a creature of the night down in the cesspit. By daylight it sulks: slow, and very much a curiosity.", f, MessageTypeDefOf.NeutralEvent, false);
                        }
                    }
                    else if (!day && s != null) f.health.RemoveHediff(s);
                }
            }
        }
    }
}
