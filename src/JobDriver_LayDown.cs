using VanillaPsycastsExpanded;
using Verse.Sound;

namespace SleepMeditation;

public class JobDriver_LayDown : RimWorld.JobDriver_LayDown
{
    public Thing? FocusThing;

    public Mote? PsyfocusMote;

    public Sustainer? PsyfocusSustainer;

    public virtual Thing Focus => FocusThing ??= Bed;

    // Vanilla translation key for the psyfocus gained per day of meditation.
    // It is appended to the job report so the player can see the rate.
    public const string PsyfocusGainReportTranslation = "PsyfocusPerDayOfMeditation";

    public virtual bool AllowPsyfocusGain()
    {
        if (!pawn.HasPsylink) return false;
        if (!pawn.psychicEntropy.IsPsychicallySensitive) return false;

        return true;
    }

    public override string GetReport()
    {
        var report = base.GetReport();

        return report + PsyfocusPerDayReport();
    }

    public float GetPsyfocusGainPerTick(Thing? focus = null) =>
        MeditationUtility.PsyfocusGainPerTick(pawn, focus ?? Focus) * Extensions.Settings.GainModifier;

    public virtual string PsyfocusPerDayReport()
    {
        if (!pawn.HasPsylink) return string.Empty;

        var num = GetPsyfocusGainPerTick() * 60000f;
        return "\n" + PsyfocusGainReportTranslation.Translate(num.ToStringPercent()).CapitalizeFirst();
    }

    public override Toil? LayDownToil(bool hasBed) => AddMeditation(base.LayDownToil(hasBed));

    public virtual Toil? AddMeditation(Toil? toil)
    {
        if (toil is null) 
            return toil;

        if (!ModsConfig.RoyaltyActive)
            return toil;

        toil.AddPreInitAction(PsyfocusMoteTick);

        toil.AddPreInitAction(PsyfocusSoundTick);

        toil.AddPreTickAction(PsyfocusGainTick);

        if (MeditationFocusDefOf.Natural.CanPawnUse(pawn))
            toil.AddPreTickAction(AnimaProgressTick);

        return toil;
    }

    public virtual void AnimaProgressTick()
    {
        if (!Extensions.Settings.AnimaTree) return;

        var map = pawn.Map;
        var position = pawn.Position;

        var num = GenRadial.NumCellsInRadius(MeditationUtility.FocusObjectSearchRadius);
        for (var i = 0; i < num; i++)
        {
            var cell = position + GenRadial.RadialPattern[i];
            if (!cell.InBounds(map))
                continue;

            var plant = cell.GetPlant(map);
            if (plant?.TryGetComp<CompSpawnSubplant>() is not { } comp)
                continue;

            comp.AddProgress(JobDriver_Meditate.AnimaTreeSubplantProgressPerTick);
        }
    }

    public virtual void PsyfocusGainTick()
    {
        var tracker = pawn.psychicEntropy;
        if (tracker is null) return;

        tracker.Notify_Meditated();

        if (!AllowPsyfocusGain())
            return;

        GainPsyfocus();
    }

    public virtual void GainPsyfocus(Thing? focus = null)
    {
        var tracker = pawn.psychicEntropy;
        ref var psyfocus = ref tracker.currentPsyfocus;

        var gain = GetPsyfocusGainPerTick(focus);

        psyfocus = Mathf.Clamp(psyfocus + gain, 0f, 1f);

        var xp = gain * Extensions.Settings.VPE_ExperienceMultiplier;
        Pawn_EntropyTracker_GainPsyfocus_Postfix.GainXpFromPsyfocus.Delegate?.Invoke(tracker, xp);

        if (focus == null || focus.Destroyed)
            return;

        focus.TryGetComp<CompMeditationFocus>()?.Used(pawn);
    }

    public virtual void PsyfocusSoundTick()
    {
        if (!Extensions.Settings.PlaySound) return;

        if (PsyfocusSustainer is not { Ended: false })
        {
            var info = SoundInfo.InMap(pawn, MaintenanceType.PerTick);
            PsyfocusSustainer = SoundDefOf.MeditationGainPsyfocus.TrySpawnSustainer(info);
        }

        PsyfocusSustainer.Maintain();
    }

    public virtual void PsyfocusMoteTick()
    {
        if (!Extensions.Settings.ShowMote) return;

        if (PsyfocusMote is not { Destroyed: false })
        {
            var yOffset = (pawn.Position.x % 2 + pawn.Position.z % 2) / 10f;
            PsyfocusMote = MoteMaker.MakeAttachedOverlay(pawn, ThingDefOf.Mote_PsyfocusPulse, Vector3.zero);
            PsyfocusMote.yOffset = yOffset;
        }

        PsyfocusMote.Maintain();
    }
}
