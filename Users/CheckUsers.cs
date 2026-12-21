using System.Data;
using Models;
namespace Users
{
    class CheckUsers
    {
        public CheckUsers()
        {
        }

        public bool GetLoginStatus(string username, string password, MyDataAdapter dataAdapter)
        {
            var userList = dataAdapter.GetUserLogin();

            foreach (User user in userList)
            {
                if (username == user._username & password == user._password)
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