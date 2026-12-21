using System.Collections.Generic;
using Models;
namespace Views
{
    class DisplayCart
    {
        private Cart currentCart = null;

        public DisplayCart()
        {
        }

        public void Display(Cart itemCart)
        {
            currentCart = itemCart;
            var itemCollection = currentCart.GetItemCollection();
            if (itemCollection.Count == 0)
            {
                Console.WriteLine("Your cart is empty");
            }
            else
            {
                foreach (CartItem item in itemCollection)
            {
                Console.WriteLine($"{item._itemName + new string(' ',Padding()-item._itemName.Length)}, {item._unitPrice}, {item._quantity}, {item.GetItemSubtotal()}");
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
                if (item._itemName.Length > maxLength)
                {
                    maxLength = item._itemName.Length;
                }
            }
            return maxLength;
        }
    }
}