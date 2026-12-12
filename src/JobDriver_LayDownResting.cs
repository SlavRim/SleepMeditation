namespace SleepMeditation;

public class JobDriver_LayDownResting : JobDriver_LayDownAwake
{
    public override Rot4 ForcedLayingRotation => Rot4.Invalid;

    public override Toil? LayDownToil(bool hasBed) =>
        AddMeditation(Toils_LayDown.LayDown(
            TargetIndex.A,
            hasBed,
            LookForOtherJobs,
            CanSleep,
            CanRest,
            PawnPosture.LayingOnGroundFaceUp
        ));
}
