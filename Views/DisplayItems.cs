using System.Data;
using Microsoft.Data.Sqlite;
using Models;

namespace Views
{
    class DisplayItem  
    {
        public DisplayItem()
        {
            
        }

        public void Display(MyDataAdapter dataAdapter)
        {

            var productList = dataAdapter.Display();
            foreach (Product product in productList){
                Console.WriteLine(product._itemName);
                Console.WriteLine(product._categoryName);
                Console.WriteLine(product._unitPrice);
            }
        }

    }
}