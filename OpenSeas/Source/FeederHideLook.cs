// Whoever wears the Feeder's hide IS a small Feeder: the hide (its render node, Defs\FeederLoot.xml, hung off the
// pawn's root) is all that is drawn of them. Their own body and head, and everything hung off those (clothes, hair,
// beard, headgear, tattoos), are not drawn at all. (The game skips a whole branch of the render tree when its node
// says it cannot draw, which is why the hide hangs off the root and not off the body.) Weapons are drawn apart from
// the tree and still show.
using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class FeederHideLook
    {
        static PawnRenderNodeTagDef bodyTag, headTag, apparelBodyTag, apparelHeadTag;
        static bool looked;     // (looked up on first use: this is patched before the defs are loaded)

        public static void Patch(Harmony h, List<string> notes)
        {


            var m = AccessTools.Method(typeof(PawnRenderNode), "AppendRequests");
            if (m == null) { notes.Add("feeder hide look: NO PawnRenderNode.AppendRequests"); return; }
            h.Patch(m, new HarmonyMethod(typeof(FeederHideLook), "AppendRequests_Pre"));
            notes.Add("feeder hide hides its wearer");
        }

        static bool AppendRequests_Pre(PawnRenderNode __instance)
        {
            try
            {
                if (__instance == null || __instance.hediff != null || __instance.Props == null) return true;
                if (!looked) { looked = true; bodyTag = DefDatabase<PawnRenderNodeTagDef>.GetNamedSilentFail("Body"); headTag = DefDatabase<PawnRenderNodeTagDef>.GetNamedSilentFail("Head"); apparelBodyTag = DefDatabase<PawnRenderNodeTagDef>.GetNamedSilentFail("ApparelBody"); apparelHeadTag = DefDatabase<PawnRenderNodeTagDef>.GetNamedSilentFail("ApparelHead"); }
                PawnRenderNodeTagDef tag = __instance.Props.tagDef;
                if (tag == null || (tag != bodyTag && tag != headTag && tag != apparelBodyTag && tag != apparelHeadTag)) return true;
                Pawn p = __instance.tree == null ? null : __instance.tree.pawn;
                return p == null || !FeederLoot.HasHide(p);
            }
            catch (Exception) { return true; }
        }
    }
}
