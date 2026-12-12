using Dapper;
using System.Data;
using TrendGuessr.Shared.Models;

namespace TrendGuessr.API
{
    public class GuessRepository
    {
        private readonly IDbConnection db;
        public GuessRepository(IDbConnection db) => this.db = db;
        public async Task<IEnumerable<YearGuessCount>> GetYearGuessCountsAsync(int TrendId)
        {
            const string sql = @"
                select UserGuessYear, count(*) as Count
                from Guesses
                where TrendId = @TrendId
                group by UserGuessYear
            ";
            var trends = await db.QueryAsync<YearGuessCount>(sql);
            return trends;
        }
        public async Task<Guess> CreateAsync(Guess guess)
        {
            const string sql = @"
                insert Guess(TrendId, UserGuessYear, CreatedAt) values (@TrendId, @UserGuessYear, @CreatedAt);
                select last_insert_rowid();
            ";
            int createdId = await db.ExecuteScalarAsync<int>(sql, new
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
