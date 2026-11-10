using Microsoft.Data.Sqlite;
namespace Users
{
    class UserLogin
    {
        private SqliteConnection _connection;
   
        public UserLogin(SqliteConnection connection)
        {
            _connection = connection;
        }
        public bool IsValidAccount(){

            Console.WriteLine("Username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Password: ");
            string password = Console.ReadLine();

            var CheckUsers = new CheckUsers(_connection);
            var status = CheckUsers.GetUserLogin(username,password);
            return status;
        }
    }
}