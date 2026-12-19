using BanchoNET.Core.Models.Api.Beatmaps;
using BanchoNET.Core.Models.Api.Player;
using BanchoNET.Core.Utils.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BanchoNET.Infrastructure.Controllers.Api.Beatmaps;

public partial class BeatmapsController
{
    [HttpGet("{beatmapId:int}/most-played")]
    public async Task<IActionResult> GetMostPlayed(
        int beatmapId,
        [FromQuery] int limit = 25
    ) {
        if (!User.TryGetUserId(out var uid)) return Unauthorized();
        if (limit is < 1 or > 50) return BadRequest();

        var plays = await beatmapsRepository.GetBeatmapMostPlayed(beatmapId, limit);

        return JsonSnake(new BeatmapMostPlayed
        {
            Players = plays.Select((play, i) => new BeatmapPlayer
            {
                Position = i + 1,
                Count = play.Plays,
                User = new BasicApiPlayer(play.Player)
            }).ToList(),
            CurrentUser = await beatmapsRepository.GetPlayerBeatmapPlaysPosition(beatmapId, uid)
        });
    }
}