using RimWorld;
using Verse;
using Verse.AI;

namespace CarryAnyone
{
    // Adds a "Carry <pawn>" right-click option for drafted pawns on any non-hostile pawn.
    // Vanilla already offers this for downed pawns (FloatMenuOptionProvider_CarryPawn),
    // so downed / shut-down targets are skipped here to avoid duplicate entries.
    // Vanilla picks up all FloatMenuOptionProvider subclasses automatically.
    public class FloatMenuOptionProvider_CarryAnyone : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;

        protected override bool Undrafted => false;

        protected override bool Multiselect => false;

        protected override bool RequiresManipulation => true;

        protected override bool AppliesInt(FloatMenuContext context)
        {
            Pawn carrier = context.FirstSelectedPawn;

            return !carrier.IsCarrying() && (!carrier.IsMutant || !carrier.mutant.Def.canCarryPawns);
        }

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            Pawn carrier = context.FirstSelectedPawn;

            if (clickedPawn.Dead || clickedPawn.Downed || clickedPawn.IsSelfShutdown() || carrier.HostileTo(clickedPawn))
            {
                return null;
            }

            if (carrier.carryTracker.MaxStackSpaceEver(clickedPawn.def) <= 0)
            {
                return DisabledOption(clickedPawn, "TooHeavy");
            }

            if (!carrier.CanReach(clickedPawn, PathEndMode.ClosestTouch, Danger.Deadly))
            {
                return DisabledOption(clickedPawn, "NoPath");
            }

            return FloatMenuUtility.DecoratePrioritizedTask(
                new FloatMenuOption("Carry".Translate(clickedPawn), () => OrderCarry(carrier, clickedPawn)),
                carrier,
                clickedPawn);
        }

        private static FloatMenuOption DisabledOption(Pawn target, string reasonKey)
        {
            return new FloatMenuOption(
                "CannotCarry".Translate(target) + ": " + reasonKey.Translate().CapitalizeFirst(),
                null);
        }

        private static void OrderCarry(Pawn carrier, Pawn target)
        {
            target.SetForbidden(value: false, warnOnFail: false);
            Job job = JobMaker.MakeJob(CarryAnyoneDefOf.CarryAnyone_Carry, target);
            job.count = 1;
            carrier.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }
    }
}
