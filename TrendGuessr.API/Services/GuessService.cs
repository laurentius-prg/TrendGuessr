using TrendGuessr.Shared.Models;
namespace TrendGuessr.API.Services
{
    public class GuessService : IGuessService
    {
        private readonly GuessRepository repository;
        public GuessService(GuessRepository repository) => this.repository = repository;
        public async Task<IEnumerable<YearGuessCount>> GetYearGuessCountsAsync(int TrendId) =>
            await repository.GetYearGuessCountsAsync(TrendId);
        public async Task<Guess> CreateAsync(Guess guess) =>
            await repository.CreateAsync(guess);
    }
}
