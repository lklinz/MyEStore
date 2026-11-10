using Microsoft.Data.Sqlite;
namespace Models
{
    class DataAdapter
    {
        private SqliteConnection _connection;
        public DataAdapter (SqliteConnection connection)
        {
            _connection = connection;
        }
    }
}