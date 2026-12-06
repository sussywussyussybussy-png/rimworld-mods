// What comes of knowing the Beachcomber (Defs\CrabLoot.xml).
//
// In peace:
//   - what he digs up and tosses aside, what he pays with when he trades, the favour he leaves after a rave: all
//     from one table of beach finds (MakeFind), worth about what he took or a little more;
//   - his cast shell, when he molts: a building lying on the beach, taken apart for chitin - and everything that was
//     stuck to it falls off around it (DropShell);
//   - a pearl, when he has grown fond of you.
// By force:
//   - beaten out of his shell (the first fight): the shell and his hoard as above, his castanets, loose chitin;
//   - killed: his cutting claw (the Beachcomber's pincer, a melee weapon with three commands of its own - clamp and
//     hurl, cavitation snap, scissor sweep - in CrabPincer.cs), his statolith (the stone of balance from
//     behind his eyes: implant it and you are never knocked off your feet), a pearl, meat, chitin.
// The castanets are worn at the belt. Clicked, they call him ashore to dance - or, if he is dead or still sulking,
// only his crablings.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class CrabLoot
    {
        // what the tide and the sand hold: def, weight
        static readonly string[] findDefs = { "Silver", "Steel", "WoodLog", "Gold", "ComponentIndustrial", "Jade", "Chemfuel", "MedicineHerbal", "Plasteel", "Uranium", "Beer", "Cloth", "Pemmican", "OS_CrabChitin", "Neutroamine", "Chocolate" };
        static readonly float[] findWeights = { 5f, 4f, 3f, 1.3f, 1.2f, 1f, 1f, 1f, 0.5f, 0.4f, 1f, 1.5f, 1f, 1.5f, 0.5f, 0.7f };

        // Something off the beach worth about `value` silver (never much more).
        public static Thing MakeFind(float value)
        {
            value = Mathf.Max(8f, value);
            for (int tries = 0; tries < 12; tries++)
            {
                float total = 0f;
                for (int i = 0; i < findWeights.Length; i++) total += findWeights[i];
                float r = Rand.Value * total;
                int pick = 0;
                for (int i = 0; i < findWeights.Length; i++) { r -= findWeights[i]; if (r <= 0f) { pick = i; break; } }
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(findDefs[pick]);
                if (d == null) continue;
                float unit = Mathf.Max(0.05f, d.BaseMarketValue);
                if (unit > value * 1.6f) continue;
                int n = Mathf.Clamp(Mathf.RoundToInt(value / unit), 1, Mathf.Max(1, d.stackLimit));
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                t.stackCount = n;
                return t;
            }
            ThingDef silver = ThingDefOf.Silver;
            Thing s = ThingMaker.MakeThing(silver);
            s.stackCount = Mathf.Clamp(Mathf.RoundToInt(value), 1, silver.stackLimit);
            return s;
        }

        static Thing Drop(Map map, IntVec3 at, string defName, int count)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (d == null) return null;
            Thing last = null;
            while (count > 0)
            {
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                t.stackCount = Mathf.Min(count, Mathf.Max(1, d.stackLimit));
                count -= t.stackCount;
                Thing placed;
                if (Carcass.Place(t, at, map, out placed)) last = placed ?? t;
            }
            return last;
        }

        // His shell, left where he stood, and everything that was stuck to it scattered round it.
        public static Thing DropShell(Map map, IntVec3 at, float facing, CrabWorld w, bool leaveShell = true)
        {
            Thing shell = null;
            ThingDef md = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CrabMolt");
            if (leaveShell && md != null && at.InBounds(map))
            {
                try { shell = GenSpawn.Spawn(ThingMaker.MakeThing(md), at, map, Rot4.FromAngleFlat(facing), WipeMode.Vanish); }
                catch (Exception e) { Log.Warning("[Open Seas] the cast shell could not be put down: " + e.Message); shell = null; }
            }
            if (w != null)
            {
                int k = 0;
                while (w.hoard.Count > 0)
                {
                    Thing t = w.Unstick(w.hoard.Count - 1);
                    if (t == null || t.Destroyed) continue;
                    float a = (k++ * 67f) * Mathf.Deg2Rad;
                    IntVec3 c = at + new IntVec3(Mathf.RoundToInt(Mathf.Sin(a) * 4f), 0, Mathf.RoundToInt(Mathf.Cos(a) * 3f));
                    if (!c.InBounds(map) || !Bands.InSea(map, c)) c = at;
                    Thing placed;
                    GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near, out placed);
                }
            }
            return shell;
        }

        // Beaten out of his shell for the first time.
        public static void GiveFirst(Map map, IntVec3 at, CrabWorld w)
        {
            Drop(map, at, "OS_CrabChitin", 35);
            if (w != null && w.lootFirst) return;
            if (w != null) w.lootFirst = true;
            Drop(map, at, "OS_CrabCastanets", 1);
        }

        // Dead. Returns the thing to point the letter at.
        public static Thing GiveFinal(Map map, IntVec3 at, float facing, CrabWorld w, bool shellOn)
        {
            // dead in his shell with a carcass to lie in: the shell stays on him (its chitin is in the carcass), and only
            // what was stuck to it is scattered
            if (shellOn && Carcass.IsOpen) { DropShell(map, at, facing, w, false); Drop(map, at, "OS_CrabChitin", 60); }
            else if (shellOn) DropShell(map, at, facing, w);
            Thing first = Drop(map, at, "OS_CrabPincer", 1);
            Drop(map, at, "OS_CrabStatolith", 1);
            Drop(map, at, "OS_CrabPearl", 1);
            Drop(map, at, "OS_CrabChitin", 60);
            ThingDef race = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Crab");
            ThingDef meat = race != null && race.race != null ? race.race.meatDef : null;
            if (meat != null) Drop(map, at, meat.defName, 280);
            if (w == null || !w.lootFirst)
            {
                if (w != null) w.lootFirst = true;
                Drop(map, at, "OS_CrabCastanets", 1);
            }
            return first;
        }
    }

    // ============================================================================================ the castanets
    public class CompProperties_CrabCastanets : CompProperties
    {
        public int cooldownTicks = 600000;       // ten days
        public CompProperties_CrabCastanets() { compClass = typeof(CompCrabCastanets); }
    }

    public class CompCrabCastanets : ThingComp
    {
        int readyTick;

        CompProperties_CrabCastanets Props { get { return (CompProperties_CrabCastanets)props; } }

        public override void PostExposeData() { base.PostExposeData(); Scribe_Values.Look(ref readyTick, "readyTick"); }

        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetWornGizmosExtra()) yield return g;
            Apparel ap = parent as Apparel;
            Pawn wearer = ap != null ? ap.Wearer : null;
            if (wearer == null || !wearer.Spawned || wearer.Faction != Faction.OfPlayer || wearer.Downed) yield break;
            var cmd = new Command_Action
            {
                defaultLabel = "Click the castanets",
                defaultDesc = "Two halves of a shell on a cord, clicked in the Beachcomber's own rhythm. On a shore by the sea he hears it, and comes up out of the water to dance with whoever called him. If he is dead - or not speaking to you - his crablings come without him.",
                icon = CrabTex.Rave,
                action = delegate { Click(wearer); }
            };
            int left = readyTick - Find.TickManager.TicksGame;
            if (left > 0) cmd.Disable("He has danced lately. Ready in " + left.ToStringTicksToPeriod());
            yield return cmd;
        }

        void Click(Pawn wearer)
        {
            Map map = wearer.Map;
            if (map == null) return;
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Crab_Castanets");
            if (sd != null) sd.PlayOneShot(new TargetInfo(wearer.Position, map));
            CrabSea s = CrabSea.For(map);
            CrabWorld w = CrabWorld.Get;
            bool under = Deep.Is(map);                           // a level under the sea: he hears them there too, and walks in along the floor
            if (s == null || w == null || (!under && (!Sea.IsSeaMap(map) || Sea.IsDeckMap(map))))
            {
                Messages.Message(wearer.LabelShort + " clicks the castanets. There is no sea here to hear them.", wearer, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (s.active)
            {
                Messages.Message(wearer.LabelShort + " clicks the castanets. The Beachcomber is already here.", wearer, MessageTypeDefOf.RejectInput, false);
                return;
            }
            if (CrabSea.Anywhere() != null)
            {
                Messages.Message(wearer.LabelShort + " clicks the castanets. Nothing answers: the Beachcomber is busy on another shore.", wearer, MessageTypeDefOf.RejectInput, false);
                return;
            }
            if (s.Crowded())
            {
                Messages.Message(wearer.LabelShort + " clicks the castanets. Nothing answers. Something far bigger is in the water, and he will not come while it is.", wearer, MessageTypeDefOf.RejectInput, false);
                return;
            }
            bool without = w.slain || w.grudge > 0;
            if (!s.Begin(CrabSea.Visit.Rave, wearer.Position, without) || s.visit != CrabSea.Visit.Rave)
            {
                if (s.active && s.visit == CrabSea.Visit.Pass)
                {
                    readyTick = Find.TickManager.TicksGame + Props.cooldownTicks / 4;
                    Messages.Message(wearer.LabelShort + " clicks the castanets. Something answers from under the water - but there is no beach here for it to come up on.", wearer, MessageTypeDefOf.NeutralEvent, false);
                }
                else Messages.Message(under ? wearer.LabelShort + " clicks the castanets. Nothing can come here: there is no open floor with room for him." : wearer.LabelShort + " clicks the castanets. Nothing can come ashore here: there is no open beach by the sea.", wearer, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            readyTick = Find.TickManager.TicksGame + Props.cooldownTicks;
            if (without)
                Messages.Message(w.slain
                    ? wearer.LabelShort + " clicks the castanets. The Beachcomber does not come. His crablings do, out of the " + (under ? "silt" : "shallows") + ", in their hundreds - and they still know the steps."
                    : wearer.LabelShort + " clicks the castanets. The Beachcomber is not speaking to you. His crablings come anyway.", wearer, MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
