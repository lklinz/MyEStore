using Models;
namespace Users
{
    class UserLogin
    {
   
        public UserLogin()
        {
        }

        //to store the final login information of user
        public (string,string) GetUserLoginInfo()
        {
            Console.WriteLine("Username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Password: ");
            string password = Console.ReadLine();

            return (username,password);
        }
        public bool IsValidAccount(string username, string password, MyDataAdapter dataAdapter){


            var CheckUsers = new CheckUsers();
            var status = CheckUsers.GetLoginStatus(username,password,dataAdapter);
            return status;
        }
    }
}