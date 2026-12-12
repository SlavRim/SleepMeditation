namespace SleepMeditation;

public static class Extensions
{
    public static ModSettings Settings => Mod.Instance.Settings;

    public static Rect GetRect(this Listing_Standard layout, float height, float widthFactor)
    {
        return layout.GetRect(height
#if RW_1_4_OR_GREATER
            , widthFactor
#endif
        );
    }

    public static string GetAssemblyQualifiedName(Type type, string assemblyName) =>
        $"{type.FullName}, {assemblyName}";
}
