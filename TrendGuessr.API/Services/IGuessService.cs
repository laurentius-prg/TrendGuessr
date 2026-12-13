using TrendGuessr.Shared.Models;
namespace TrendGuessr.API
{
    public interface IGuessService
    {
        Task<IEnumerable<YearGuessCount>> GetYearGuessCountsAsync(int TrendId);
        Task<Guess> CreateAsync(Guess guess);
    }
}
