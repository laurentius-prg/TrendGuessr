using System.Threading.Tasks.Dataflow;
using TrendGuessr.Shared.Models;
namespace TrendGuessr.API.Endpoints
{
    public static class TrendEndpoints
    {
        public static void MapTrendEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/trend")
                .WithTags("Trend")
                .RequireAuthorization();
            group.MapGet("/", GetAll)
                .WithName("GetAllTrends")
                .Produces<IEnumerable<Trend>>(StatusCodes.Status200OK);
            group.MapGet("/{id:int}", GetById)
                .WithName("GetTrendById")
                .Produces<Trend>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);
            group.MapPost("/", Add)
                .WithName("AddTrend")
                .Accepts<Trend>("application/json")
                .Produces<Trend>(StatusCodes.Status201Created);
            group.MapPut("/", Update)
                .WithName("UpdateTrend")
                .Accepts<Trend>("application/json")
                .Produces(StatusCodes.Status204NoContent);
        }
        private static async Task<IResult> GetAll(TrendService trendService)
        {
            var trends = await trendService.GetAllAsync();
            return Results.Ok(trends);
        }
        private static async Task<IResult> GetById(int id, TrendService trendService)
        {
            var trend = await trendService.GetByIdAsync(id);
            if (trend == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(trend);
        }
        private static async Task<IResult> Add(Trend trend, TrendService trendService)
        {
            var createdTrend = await trendService.AddAsync(trend);
            return Results.Created($"/api/trend/{createdTrend.Id}", createdTrend);
        }
        private static async Task<IResult> Update(Trend trend, TrendService trendService)
        {
            await trendService.UpdateAsync(trend);
            return Results.NoContent();
        }
    }
}
