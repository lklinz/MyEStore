using Microsoft.Data.Sqlite;
namespace Models
{
    class AccountCreator
    {   
        private SqliteConnection _connection;
       
        public AccountCreator(SqliteConnection connection)
        {
            _connection = connection;
        }

        public void AddAccount(string username,string password,string firstName, string lastName, string address,string email)
        {
            using SqliteCommand addAccountCmd = new SqliteCommand("Insert into Users (Username,Password,FirstName,LastName,Address,Email) values (@username,@password,@firstName,@lastName,@address,@email)",_connection);
            addAccountCmd.Parameters.AddWithValue("@username",username);
            addAccountCmd.Parameters.AddWithValue("@password",password);
            addAccountCmd.Parameters.AddWithValue("@firstName",firstName);
            addAccountCmd.Parameters.AddWithValue("@lastName",lastName);
            addAccountCmd.Parameters.AddWithValue("@address",address);
            addAccountCmd.Parameters.AddWithValue("@email",email);

            addAccountCmd.ExecuteNonQuery();
        }
    }
}