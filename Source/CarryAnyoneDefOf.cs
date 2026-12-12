using RimWorld;
using Verse;

namespace CarryAnyone
{
    [DefOf]
    public static class CarryAnyoneDefOf
    {
        public static JobDef CarryAnyone_Carry;

        static CarryAnyoneDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(CarryAnyoneDefOf));
        }
    }
}
