namespace SleepMeditation;

public sealed partial class ModSettings : Verse.ModSettings
{
    public ModSettings()
    {
        Elements = (elements = new List<IElement>
        {
            PlaySound,
            ShowMote,
            AnimaTree,
            VPE_ExperienceMultiplier,
            GainModifier
        })
            .AsReadOnly();
    }

    public readonly Listing_Standard Layout = new();

    public Toggle PlaySound = new("PlaySound", "Play meditation sound", true);

    public Toggle ShowMote = new("ShowMote", "Show meditation mote", true);

    public Toggle AnimaTree = new("AnimaTree", "Add progress to anima tree", true);

    public Numeric<float> VPE_ExperienceMultiplier = new(
        "VPE_ExperienceMultiplier", "VPE Experience Multiplier", 0f, float.MaxValue, 1f);

    public Numeric<float> GainModifier = new(
        "GainModifier", "Psyfocus gain modifier", 0f, float.MaxValue, 1f);

    public void Draw(IElement element) => Draw(element, null);

    public void Draw(Rect rect)
    {
        rect = new Rect(25f, 50f, rect.width, rect.height - 16f);

        Layout.Begin(rect);

        ForEach(Draw);

        Layout.End();
    }

    public void ExposeData(IElement element) => element.ExposeData();

    public override void ExposeData() => ForEach(ExposeData);
}
