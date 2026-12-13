using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using TrendGuessr.Shared.Models;
namespace TrendGuessr.API.Endpoints
{
    public static class GuessEndpoints
    {
        public static void MapGuessEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/guess")
                .WithTags("Guess")
                .RequireAuthorization();
            group.MapGet("/yearcount/{trendId:int}", GetYearCount)
                .WithName("GetYearCount")
                .Produces<IEnumerable<YearGuessCount>>(StatusCodes.Status200OK);
            group.MapPost("/", Create);

        }
        private static async Task<IResult> GetYearCount(int trendId, GuessService guessService)
        {
            var yearCounts = await guessService.GetYearGuessCountsAsync(trendId);
            return Results.Ok(yearCounts);
        }
        private static async Task<IResult> Create(Guess guess, GuessService guessService)
        {
            var createdGuess = await guessService.CreateAsync(guess);
            return Results.Created($"/api/guess/{createdGuess.Id}", createdGuess);
        }
    }
}
