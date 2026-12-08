
using RimWorld;
using Verse;

namespace VanillaBrewingExpanded
{
    [DefOf]
    public static class InternalDefOf
    {
        static InternalDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
        }

        public static ThingDef VBE_Ambrandy;
        public static ThingDef VBE_SimpleCocktail;
        public static ThingDef VBE_FineCocktail;
        public static ThingDef VBE_LavishCocktail;
        public static ThingDef VBE_GourmetCocktail;
        [MayRequire("VanillaExpanded.VBrewECandT")]
        public static ThingDef VBE_IrishCoffee;     

        public static HediffDef VBE_EnergyDrinkCrash;
        public static HediffDef MuscleParasites;
        public static HediffDef GutWorms;
        [MayRequireBiotech]
        public static HediffDef GeneticDrugNeed;

    }
}
