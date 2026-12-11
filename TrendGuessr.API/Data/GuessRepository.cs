using Dapper;
using TrendGuessr.Shared.Models;

namespace TrendGuessr.API.Data
{
    public static class GuessRepository
    {
        public static async Task<IEnumerable<YearGuessCount>> GetYearGuessCountsAsync(Database db, int TrendId)
        {
            const string sql = @"
                select UserGuessYear, count(*) as Count
                from Guesses
                where TrendId = @TrendId
                group by UserGuessYear
            ";
            using var connection = db.CreateConnection();
            var trends = await connection.QueryAsync<YearGuessCount>(sql);
            return trends;
        }
        public static async Task<Guess> AddAsync(Database db, Guess guess)
        {
            const string sql = @"
                insert Guess(TrendId, UserGuessYear, CreatedAt) values (@TrendId, @UserGuessYear, @CreatedAt);
                select last_insert_rowid();
            ";
            using var connection = db.CreateConnection();
            int createdId = await connection.ExecuteScalarAsync<int>(sql, new
            {
                guess.TrendId,
                guess.UserGuessYear,
                guess.CreatedAt
            });
            guess.Id = createdId;
            return guess;
        }
    }
}
