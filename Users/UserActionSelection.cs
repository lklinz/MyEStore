using Microsoft.Data.Sqlite;
using Models;
using Views;
namespace Users
{
    class UserActionSelection
    {
        private SqliteConnection _connection;
        public UserActionSelection(SqliteConnection connection)
        {
            _connection = connection;
        }

        public string GetValidUserSelection(string[] validActions)
        {
            var userInput = Console.ReadLine();
            while (!validActions.Contains(userInput))
            {
               Console.WriteLine($"{userInput} is not a valid input. Please select from {validActions}.");
               userInput = Console.ReadLine(); 
            }
            return userInput;
        }

        public string[] GetValidActionsForCatalog()
        {
            using SqliteCommand command = new SqliteCommand("SELECT * From Catalog;",_connection);

            using var reader = command.ExecuteReader();

            List<string> totalItems = new List<string>();
            int num = 1;

            while (reader.Read())
            {
                string numStr = num.ToString();
                totalItems.Add(numStr);
                num += 1;
            }
            totalItems.Add("C");
            totalItems.Add("Cancel");
            return totalItems.ToArray();
        }

        public string[] GetValidActionsForCart(Cart cart)
        {
            List<string> totalItemsInCart = new List<string>();
            var itemCollection =  cart.GetItemCollection();
            for (int item = 1; item <= itemCollection.Count; item++)
            {
                string itemStr = item.ToString();
                totalItemsInCart.Add(itemStr);
            }
            totalItemsInCart.Add("P");
            totalItemsInCart.Add("Candel");
            return totalItemsInCart.ToArray();
        }
    }
}