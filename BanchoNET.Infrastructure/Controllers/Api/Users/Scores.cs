using BanchoNET.Core.Attributes;
using BanchoNET.Core.Models.Api.Scores;
using BanchoNET.Core.Models.Dtos;
using BanchoNET.Core.Models.Scores;
using BanchoNET.Core.Utils;
using BanchoNET.Core.Utils.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BanchoNET.Infrastructure.Controllers.Api.Users;

public partial class UsersController
{
    [HttpGet("{userId:int}/scores/best")]
    [AllowClientCredentials]
    public async Task<ActionResult<List<ApiScoreBest>>> GetBestScores(
        int userId,
        [FromQuery] int offset,
        [FromQuery] int limit,
        [FromQuery] string mode,
        [FromQuery(Name = "mods[]")] string[] mods,
        [FromQuery(Name = "match_exactly")] bool matchExactly = false,
        [FromQuery(Name = "min_stars")] float? minStars = null,
        [FromQuery(Name = "max_stars")] float? maxStars = null,
        [FromQuery(Name = "min_length")] int? minLength = null,
        [FromQuery(Name = "max_length")] int? maxLength = null
    ) {
        var player = await Players.GetPlayerInfo(userId);
        if (player == null) return NotFound();
        
        if (!EnumExtensions.ToModeMap.TryGetValue(mode, out var gameMode))
            return BadRequest();
        
        List<ScoreDto> bestScores;
        var filter = new ScoreFilter(mods, matchExactly, minStars, maxStars, minLength, maxLength);

        if (filter.IsActive)
        {
            bestScores = await scores.GetPlayerFilteredBestScores(userId, gameMode, offset, limit, filter);

            // The player's best scores count doesn't apply to filtered ones, the first page reports how many there are.
            if (offset == 0)
            {
                var total = bestScores.Count < Math.Min(limit, AppSettings.FilteredTopPlaysCount)
                    ? bestScores.Count
                    : await scores.GetPlayerFilteredBestScoresCount(userId, gameMode, filter);

                Response.Headers["X-Total-Count"] = total.ToString();
            }
        }
        else bestScores = await scores.GetPlayerBestScores(userId, gameMode, offset, limit);

        return JsonSnake(bestScores.Select((s, i) => new ApiScoreBest(s, player, s.Beatmap, s.Beatmap.Beatmapset, i)));
    }
    
    [HttpGet("{userId:int}/scores/{type}")]
    [AllowClientCredentials]
    public async Task<ActionResult<List<ApiScoreExtended>>> GetScores(
        int userId,
        string type,
        [FromQuery] int offset,
        [FromQuery] int limit,
        [FromQuery] string mode,
        [FromQuery(Name = "mods[]")] string[] mods,
        [FromQuery] bool failed = false,
        [FromQuery(Name = "match_exactly")] bool matchExactly = false,
        [FromQuery(Name = "min_stars")] float? minStars = null,
        [FromQuery(Name = "max_stars")] float? maxStars = null,
        [FromQuery(Name = "min_length")] int? minLength = null,
        [FromQuery(Name = "max_length")] int? maxLength = null
    ) {
        if (!EnumExtensions.ToModeMap.TryGetValue(mode, out var gameMode)) return BadRequest();

        var filter = new ScoreFilter(mods, matchExactly, minStars, maxStars, minLength, maxLength);
        List<ScoreDto> tempScores;
        switch (type)
        {
            case "recent":
                tempScores = await scores.GetPlayerRecentScores(userId, gameMode, offset, limit, failed, filter);
                
                if (offset == 0)
                    Response.Headers["X-Total-Count"] = (await scores.PlayerRecentScoresCount(userId, gameMode, failed, filter)).ToString();
                
                return JsonSnake(tempScores.Select(s => new ApiScoreExtended(s, s.Player, s.Beatmap, s.Beatmap.Beatmapset)));
            
            case "firsts":
                tempScores = await scores.GetPlayerFirstPlaceScores(userId, gameMode, offset, limit, filter);

                if (offset == 0 && filter.IsActive)
                    Response.Headers["X-Total-Count"] = (await scores.PlayerFirstPlaceScoresCount(userId, gameMode, filter)).ToString();
                return JsonSnake(tempScores.Select(s => new ApiScoreExtended(s, s.Player, s.Beatmap, s.Beatmap.Beatmapset)));
            
            case "pinned":
                return JsonSnake(new List<ApiScoreExtended>());
            
            default:
                return BadRequest();
        }
    }
}