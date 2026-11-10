using Microsoft.Data.Sqlite;
using System.Data;
namespace Users
{
    class CheckUsers
    {
        private SqliteConnection _connection; 
        public CheckUsers (SqliteConnection connection)
        {
            _connection = connection;
        }

        public bool GetUserLogin(string username, string password)
        {
            using SqliteCommand userCommand = new SqliteCommand("Select Username, Password from Users",_connection);
            using var reader = userCommand.ExecuteReader();
            while (reader.Read())
            {
                if (username == (string)reader.GetValue(0) & password == (string)reader.GetValue(1))
                {
                    Console.WriteLine("Log In Succesfully");
                    return true;
                }
            }
            //Console.WriteLine("Invalid username or password");
            return false;
        }
    }
}