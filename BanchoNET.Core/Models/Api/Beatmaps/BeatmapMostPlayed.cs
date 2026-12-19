using BanchoNET.Core.Models.Api.Player;
using BanchoNET.Core.Models.Beatmaps;

namespace BanchoNET.Core.Models.Api.Beatmaps;

public class BeatmapMostPlayed
{
    public required List<BeatmapPlayer> Players { get; set; }
    public BeatmapPlaysPosition? CurrentUser { get; set; }
}

public class BeatmapPlayer
{
    public int Position { get; set; }
    public int Count { get; set; }
    public required BasicApiPlayer User { get; set; }
}