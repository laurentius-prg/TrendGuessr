using Dapper;
using TrendGuessr.Shared.Models;

namespace TrendGuessr.API.Data
{
    public static class TrendRepository
    {
        public static async Task<IEnumerable<Trend>> GetAllAsync (Database db)
        {
            const string sql = "select * from Trends";
            using var connection = db.CreateConnection();
            var trends = await connection.QueryAsync<Trend>(sql);
            return trends;
        }
        public static async Task<Trend> GetByIdAsync(Database db, int id)
        {
            const string sql = "select * from Trends where Id=@id";
            using var connection = db.CreateConnection();
            var trend = await connection.QueryFirstOrDefaultAsync<Trend>(sql, new { id });
            return trend;
        }
        public static async Task<Trend> AddAsync(Database db, Trend trend)
        {
            const string sql = @"
                insert Trends(Keyword, PeakYear, ImageURL) values (@Keyword, @PeakYear, @ImageURL);
                select last_insert_rowid();
            ";
            using var connection = db.CreateConnection();
            int createdId = await connection.ExecuteScalarAsync<int>(sql, new
            {
                trend.Keyword,
                trend.PeakYear,
                trend.ImageURL
            });
            trend.Id = createdId;
            return trend;
        }
        public static async Task UpdateAsync(Database db, Trend trend)
        {
            const string sql = @"
                update Trends set Keyword=@Keyword, PeakYear=@PeakYear, ImageURL=@ImageURL where Id=@Id
            ";
            using var connection = db.CreateConnection();
            int createdId = await connection.ExecuteAsync(sql, new
            {
                trend.Keyword,
                trend.PeakYear,
                trend.ImageURL,
                trend.Id
            });

        }
    }
}
