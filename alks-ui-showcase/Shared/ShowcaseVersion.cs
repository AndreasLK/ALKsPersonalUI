using ALKsPersonalUI.Core;

namespace ALKsPersonalUI.Showcase;

/// <summary>
/// Exposes the active <c>ALKsPersonalUI</c> library version resolved directly from the loaded assembly metadata.
/// </summary>
public static class ShowcaseVersion
{
    /// <summary>
    /// Gets the semantic version string (Major.Minor.Build) of the referenced <c>ALKsPersonalUI</c> package.
    /// </summary>
    public static string Current { get; } = ResolveVersion();

    private static string ResolveVersion()
    {
        Version? version = typeof(UITheme).Assembly.GetName().Version;
        if (version is null)
        {
            return "0.0.0";
        }

        int build = version.Build >= 0 ? version.Build : 0;
        return $"{version.Major}.{version.Minor}.{build}";
    }
}
