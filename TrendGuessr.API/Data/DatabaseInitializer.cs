using Dapper;
using Microsoft.Data.Sqlite;
using System.Runtime.InteropServices.Marshalling;

namespace TrendGuessr.API
{
    public static class DatabaseInitializer
    {
        public static async Task InitTablesAsync(Database db)
        {
            const string sql = @"
                create table if not exists Trends (
                    Id integer primary key autoincrement,
                    Keyword text not null unique,
                    PeakYear integer not null,
                    ImageURL text not null
                );
                create table if not exists Guesses (
                    Id integer primary key autoincrement,
                    TrendId integer not null references Trends(Id),
                    UserGuessYear integer not null,
                    CreatedAt text not null
                );
                create index if not exists INDEX_Guesses_TrendId_UserGuessYear 
                on Guesses(TrendId, UserGuessYear);
                ";
            using var connection = db.CreateConnection();
            await connection.ExecuteAsync(sql);
        }

    }
}
