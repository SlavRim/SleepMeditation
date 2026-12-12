using SleepMeditation;

namespace VanillaPsycastsExpanded;

public static class Pawn_EntropyTracker_GainPsyfocus_Postfix
{
    public delegate void GainXpFromPsyfocus_Delegate(Pawn_PsychicEntropyTracker tracker, float gain);

    public static readonly string TypeName =
        Extensions.GetAssemblyQualifiedName(typeof(Pawn_EntropyTracker_GainPsyfocus_Postfix), VPE.AssemblyName);

    public static readonly MethodReference<GainXpFromPsyfocus_Delegate> GainXpFromPsyfocus =
        new(TypeName, "GainXpFromPsyfocus");
}
