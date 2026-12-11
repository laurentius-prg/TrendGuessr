using Microsoft.Data.Sqlite;

namespace TrendGuessr.API
{
    public class Database
    {
        private readonly string connectionString;
        public Database(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public SqliteConnection CreateConnection()
        {
            return new SqliteConnection(connectionString);
        }
    }
}
