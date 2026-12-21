namespace Models
{
    public class User
    {
        public string _password {get;set;}//in reality, stored as password hash

        public string _username {get;set;} 

        private string _firstName {get;set;}

        private string _lastName {get;set;}

        private string _email {get;set;}

        private string _address {get;set;}

        public User(string username,string password, string firstName, string lastName, string email, string address)
        {
            _password = password;
            _username = username;
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            _address = address;
        }

    }
}