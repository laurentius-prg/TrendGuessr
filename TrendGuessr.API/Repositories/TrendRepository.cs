using Dapper;
using System.Data;
using TrendGuessr.Shared.Models;

namespace TrendGuessr.API
{
    public class TrendRepository
    {
        private readonly IDbConnection db;
        public TrendRepository(IDbConnection db) => this.db = db;
        public async Task<IEnumerable<Trend>> GetAllAsync ()
        {
            const string sql = "select * from Trends";
            var trends = await db.QueryAsync<Trend>(sql);
            return trends;
        }
        public async Task<Trend> GetByIdAsync( int id)
        {
            const string sql = "select * from Trends where Id=@id";
            var trend = await db.QueryFirstOrDefaultAsync<Trend>(sql, new { id });
            return trend;
        }
        public async Task<Trend> AddAsync(Trend trend)
        {
            const string sql = @"
                insert Trends(Keyword, PeakYear, ImageURL) values (@Keyword, @PeakYear, @ImageURL);
                select last_insert_rowid();
            ";
            int createdId = await db.ExecuteScalarAsync<int>(sql, new
            {
                trend.Keyword,
                trend.PeakYear,
                trend.ImageURL
            });
            trend.Id = createdId;
            return trend;
        }
        public async Task UpdateAsync(Trend trend)
        {
            const string sql = @"
                update Trends set Keyword=@Keyword, PeakYear=@PeakYear, ImageURL=@ImageURL where Id=@Id
            ";
            int createdId = await db.ExecuteAsync(sql, new
            {
                trend.Keyword,
                trend.PeakYear,
                trend.ImageURL,
                trend.Id
            });

        }
    }
}
