using TrendGuessr.Shared.Models;
namespace TrendGuessr.API
{
    public class TrendService : ITrendService
    {
        private readonly TrendRepository repository;
        public TrendService(TrendRepository repository) => this.repository = repository;
        public async Task<IEnumerable<Trend>> GetAllAsync() =>
            await repository.GetAllAsync();
        public async Task<Trend> GetByIdAsync(int id) =>
            await repository.GetByIdAsync(id);
        public async Task<Trend> AddAsync(Trend trend) =>
            await repository.AddAsync(trend);
        public async Task UpdateAsync(Trend trend) =>
            await repository.UpdateAsync(trend);
    }
}
