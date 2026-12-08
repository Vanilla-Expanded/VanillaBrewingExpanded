using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace VanillaBrewingExpanded
{
    [HarmonyPatch(typeof(CompDrug), "PrePostIngested")]
    public static class VanillaBrewingExpanded_CompDrug_PrePostIngested_Patch
    {
        public static List<ThingDef> needAffectingDrinks = new List<ThingDef>() { InternalDefOf.VBE_SimpleCocktail,InternalDefOf.VBE_FineCocktail,
            InternalDefOf.VBE_LavishCocktail,InternalDefOf.VBE_GourmetCocktail,InternalDefOf.VBE_IrishCoffee};

        public static void Postfix(CompDrug __instance, Pawn ingester)
        {
            if(__instance.parent.def!=null&&needAffectingDrinks.Contains(__instance.parent.def)&& InternalDefOf.GeneticDrugNeed!=null)
            {

                Hediff dependency = ingester.health.hediffSet.GetFirstHediffOfDef(InternalDefOf.GeneticDrugNeed);

                if (dependency is Hediff_ChemicalDependency chemicalDependency)
                {
                    chemicalDependency.Severity -= 2f;
                }
            }

        }
    }
}