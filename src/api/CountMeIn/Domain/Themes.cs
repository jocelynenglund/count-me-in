namespace CountMeIn.Domain;

/// <summary>The looks there are: data, not a fold. Choose Theme checks against it, Look Choices offers it. Their colours are in src/web/lib (calm.css, poster.css).</summary>
public static class Themes
{
    /// <summary>What a check wears until its owner picks. "classic" is the loud yellow Poster, the default until 2026-12-31.</summary>
    public const string Default = "calm";

    public static readonly IReadOnlySet<string> All = new HashSet<string> { Default, "classic", "christmas" };

    /// <summary>The looks with their labels, in the order they are offered.</summary>
    public static readonly IReadOnlyList<(string Theme, string Label)> Labels = [(Default, "Calm"), ("classic", "Poster"), ("christmas", "Christmas")];
}
