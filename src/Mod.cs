namespace SleepMeditation;

public sealed class Mod : Verse.Mod
{
    public static Mod Instance { get; private set; }

    public ModSettings Settings => field ??= GetSettings<ModSettings>();

    public Mod(ModContentPack content) : base(content)
    {
        Instance = this;
    }

    public override string SettingsCategory() => GenText.SplitCamelCase(nameof(SleepMeditation));

    public override void DoSettingsWindowContents(Rect rect) => Settings.Draw(rect);
}
