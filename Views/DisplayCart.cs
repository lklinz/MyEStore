using System.Collections.Generic;
using Models;
namespace Views
{
    class DisplayCart
    {
        private Cart currentCart = null;

        public DisplayCart(Cart itemCart)
        {
            currentCart = itemCart;

        }

        public void Display()
        {
            var itemCollection = currentCart.GetItemCollection();
            if (itemCollection.Count == 0)
            {
                Console.WriteLine("Your cart is empty");
            }
            else
            {
                foreach (CartItem item in itemCollection)
            {
                Console.WriteLine($"{item.ItemName + new string(' ',Padding()-item.ItemName.Length)}, {item.Price}, {item.Quantity}, {item.GetItemSubtotal()}");
            }
            Console.WriteLine("Subtotal: ");
            Console.WriteLine(currentCart.GetSubtotal());
            }
        }

        private int Padding()
        {
            int maxLength = 0;
            foreach (CartItem item in currentCart.GetItemCollection())
            {
                if (item.ItemName.Length > maxLength)
                {
                    maxLength = item.ItemName.Length;
                }
            }
            return maxLength;
        }
    }
}