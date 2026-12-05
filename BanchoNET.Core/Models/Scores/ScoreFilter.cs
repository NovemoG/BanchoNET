namespace BanchoNET.Core.Models.Scores;

public record ScoreFilter(
    string[] Mods,
    bool MatchExactly = false,
    float? MinStars = null,
    float? MaxStars = null,
    int? MinLength = null,
    int? MaxLength = null
) {
    public static readonly ScoreFilter None = new([]);

    public bool IsActive => Mods.Length > 0
                            || MatchExactly
                            || MinStars != null
                            || MaxStars != null
                            || MinLength != null
                            || MaxLength != null;
}