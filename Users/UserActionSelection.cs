using Microsoft.Data.Sqlite;
using Models;
using Views;
namespace Users
{
    class UserActionSelection
    {
        public UserActionSelection()
        {
            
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

        public string[] GetValidActionsForCatalog(MyDataAdapter dataAdapter)
        {

            int num = dataAdapter.GetValidActionsForCatalog();
            List<string> totalItems = new List<string>();

            for (int i = 1; i<num;i++)
            {
                string numStr = i.ToString();
                totalItems.Add(numStr);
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