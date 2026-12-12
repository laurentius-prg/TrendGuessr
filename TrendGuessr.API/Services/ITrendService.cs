using TrendGuessr.Shared.Models;

namespace TrendGuessr.API.Services
{
    public interface ITrendService
    {
        Task<IEnumerable<Trend>> GetAllAsync();
        Task<Trend> GetByIdAsync(int id);
        Task<Trend> AddAsync(Trend trend);
        Task UpdateAsync(Trend trend);
    }
}
