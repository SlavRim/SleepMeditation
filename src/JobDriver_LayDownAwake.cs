namespace SleepMeditation;

public class JobDriver_LayDownAwake : JobDriver_LayDown
{
    public const string LayingDownReportTranslation = "ReportLayingDown";

    public override bool CanSleep => false;

    public override bool CanRest => false;

    public override bool LookForOtherJobs => false;

    public override Rot4 ForcedLayingRotation =>
        TargetA.Thing?.Rotation.Rotated(RotationDirection.Clockwise)
        ?? base.ForcedLayingRotation;

    public override Vector3 ForcedBodyOffset =>
        TargetA.Thing is { def: { Size.z: > 1 } } thing
            ? new Vector3(0f, 0f, 0.5f).RotatedBy(thing.Rotation)
            : base.ForcedBodyOffset;

    public override string GetReport() =>
        LayingDownReportTranslation.Translate() + PsyfocusPerDayReport();
}
