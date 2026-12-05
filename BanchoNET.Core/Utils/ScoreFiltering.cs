using BanchoNET.Core.Models.Dtos;
using BanchoNET.Core.Models.Scores;

namespace BanchoNET.Core.Utils;

public static class ScoreFiltering
{
    public static IQueryable<ScoreDto> Apply(
        IQueryable<ScoreDto> scores,
        ScoreFilter? filter
    ) {
        if (filter is not { IsActive: true }) return scores;

        var modKeys = filter.Mods
            .Where(m => m != "NM")
            .Select(m => $";{m.ToUpperInvariant()};")
            .Distinct()
            .ToArray();

        foreach (var key in modKeys)
            scores = scores.Where(s => (";" + s.ModKeys).Contains(key));

        if (filter.MatchExactly)
        {
            // Key count makes sure the score has no other mods
            var modCount = modKeys.Length;
            scores = scores.Where(s => s.ModKeys.Length - s.ModKeys.Replace(";", "").Length == modCount);
        }

        if (filter.MinStars is { } minStars)
            scores = scores.Where(s => s.StarRating >= minStars);

        if (filter.MaxStars is { } maxStars)
            scores = scores.Where(s => s.StarRating <= maxStars);

        if (filter.MinLength is { } minLength)
            scores = scores.Where(s => s.Beatmap.TotalLength >= minLength * s.ClockRate);

        if (filter.MaxLength is { } maxLength)
            scores = scores.Where(s => s.Beatmap.TotalLength <= maxLength * s.ClockRate);

        return scores;
    }
}