using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace CarryAnyone
{
    // Walks to the target and picks them up. The target does not have to be downed, and keeps their guest status.
    // The job ends once the pawn is picked up; the JobDef's carryThingAfterJob keeps them carried.
    public class JobDriver_CarryAnyone : JobDriver
    {
        private const TargetIndex TakeeIndex = TargetIndex.A;

        private Pawn Takee => (Pawn)job.GetTarget(TakeeIndex).Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(Takee, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDestroyedOrNull(TakeeIndex);
            this.FailOnAggroMentalStateAndHostile(TakeeIndex);
            yield return Toils_Goto.GotoThing(TakeeIndex, PathEndMode.ClosestTouch)
                .FailOnDespawnedNullOrForbidden(TakeeIndex)
                .FailOnSomeonePhysicallyInteracting(TakeeIndex);
            yield return Toils_Haul.StartCarryThing(TakeeIndex);
        }
    }
}
