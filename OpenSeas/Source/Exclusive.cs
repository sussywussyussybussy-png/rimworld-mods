// OPEN SEAS' THINGS ARE THE COLONY'S OWN (the user, 10 Dec: "enemy pawns often spawn with items from open seas... make
// it so no pawn can ever use these items and make it so they don't really spawn anywhere so that they remain player
// exclusive"). Every thing of this mod's (its own defs and the ones it makes at startup):
//  - is never chosen for a pawn's kit: its weapon, apparel and implant tags are cleared, so pawn generation picks
//    something else instead (Strip, at startup);
//  - is never stocked by a trader or given as loot or a reward: traders can buy it but never sell it, and it has no
//    chance in generated sets of things (Strip);
//  - is taken off any pawn that is not the colony's the moment it is made, whatever put it there (Gen_Post), and
//  - can never be equipped or worn by a pawn that is not the colony's (CanEquip_Post): not by raiders picking it up,
//    nor by visitors, prisoners or anyone else. A colonist uses it as before.
// C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class Exclusive
    {
        const string Package = "local.openseas";
        static HashSet<ThingDef> mine;

        public static bool Mine(ThingDef d)
        {
            if (d == null) return false;
            if (mine != null) return mine.Contains(d);
            return Of(d);
        }

        static bool Of(ThingDef d)
        {
            if (d.modContentPack != null && string.Equals(d.modContentPack.PackageId, Package, StringComparison.OrdinalIgnoreCase)) return true;
            return d.defName != null && d.defName.StartsWith("OS_");          // made at startup (a clone may carry another mod's pack)
        }

        static bool Colony(Pawn p)
        {
            Faction f = p == null ? null : p.Faction;
            return f != null && f.IsPlayer;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            h.Patch(AccessTools.Method(typeof(PawnGenerator), "GeneratePawn", new[] { typeof(PawnGenerationRequest) }), null, new HarmonyMethod(typeof(Exclusive), "Gen_Post"));
            var can = AccessTools.Method(typeof(EquipmentUtility), "CanEquip", new[] { typeof(Thing), typeof(Pawn), typeof(string).MakeByRefType(), typeof(bool) });
            if (can != null) h.Patch(can, null, new HarmonyMethod(typeof(Exclusive), "CanEquip_Post"));
            notes.Add("Open Seas' things: the colony's own");
        }

        // At startup: no pawn kit, trader stock or loot will choose them.
        public static void Strip()
        {
            mine = new HashSet<ThingDef>();
            int weapons = 0, worn = 0;
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d == null || d.category != ThingCategory.Item && d.category != ThingCategory.Building || !Of(d)) continue;
                mine.Add(d);
                if (d.weaponTags != null && d.weaponTags.Count > 0) { d.weaponTags = new List<string>(); weapons++; }
                if (d.apparel != null && d.apparel.tags != null && d.apparel.tags.Count > 0) { d.apparel.tags = new List<string>(); worn++; }
                if (d.techHediffsTags != null) d.techHediffsTags = new List<string>();
                if (d.category != ThingCategory.Item) continue;
                if (d.tradeability == Tradeability.All) d.tradeability = Tradeability.Sellable;          // the colony sells, traders never stock
                else if (d.tradeability == Tradeability.Buyable) d.tradeability = Tradeability.None;
                d.generateCommonality = 0f;
                d.generateAllowChance = 0f;
            }
            Log.Message("[Open Seas] the colony's own: " + mine.Count + " things of this mod's are never given to other pawns, stocked by traders or found as loot (" + weapons + " weapons and " + worn + " pieces of apparel off the pawn kits).");
        }

        static void Gen_Post(Pawn __result)
        {
            try
            {
                Pawn p = __result;
                if (p == null || Colony(p) || p is FishPawn) return;
                if (p.equipment != null)
                    foreach (ThingWithComps t in new List<ThingWithComps>(p.equipment.AllEquipmentListForReading))
                        if (Mine(t.def)) p.equipment.DestroyEquipment(t);
                if (p.apparel != null)
                    foreach (Apparel a in new List<Apparel>(p.apparel.WornApparel))
                        if (Mine(a.def)) { p.apparel.Remove(a); a.Destroy(DestroyMode.Vanish); }
                if (p.inventory != null)
                {
                    ThingOwner<Thing> inv = p.inventory.innerContainer;
                    for (int i = inv.Count - 1; i >= 0; i--)
                        if (i < inv.Count && inv[i] != null && Mine(inv[i].def)) inv[i].Destroy(DestroyMode.Vanish);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] taking this mod's things off a new pawn: " + e, 81224401); }
        }

        static void CanEquip_Post(ref bool __result, Thing thing, Pawn pawn, ref string cantReason)
        {
            if (!__result || thing == null || pawn == null || Colony(pawn) || !Mine(thing.def)) return;
            __result = false;
            cantReason = "only the colony's own people can use this";
        }
    }

    [StaticConstructorOnStartup]
    public static class ExclusiveSetup
    {
        static ExclusiveSetup()
        {
            try { Exclusive.Strip(); }
            catch (Exception e) { Log.Error("[Open Seas] making this mod's things the colony's own: " + e); }
        }
    }
}
