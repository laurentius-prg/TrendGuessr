using Dapper;
using Microsoft.Data.Sqlite;
using System.Runtime.InteropServices.Marshalling;

namespace TrendGuessr.API
{
    public static class SharedEndpoints
    {
        public static async Task InitTablesAsync(Database db)
        {
            const string sql = """
                CREATE TABLE IF NOT EXISTS Trends (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Keyword TEXT NOT NULL UNIQUE,
                    PeakYear INTEGER NOT NULL,
                    ImageURL TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Guesses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TrendId INTEGER NOT NULL REFERENCES Trends(Id),
                    UserGuessYear INTEGER NOT NULL,
                    CreatedAt TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS INDEX_Guesses_TrendId_UserGuessYear 
                ON Guesses(TrendId, UserGuessYear);
                """;
            using var connection = db.CreateConnection();
            await connection.ExecuteAsync(sql);
        }

    }
}
