using System.Data.Common;

namespace Models
{
    public class Cart //MVC
    {

        private List<Models.CartItem> ItemCollection = null;
        public Cart()
        {
            // List<Item> duplicateItemCollection = [];
            ItemCollection = new List<Models.CartItem>();
        }
        private void AddToCart(Models.CartItem newItem)
        {
            ItemCollection.Add(newItem);
        }

        private bool ExistingItem(int Id)
        {
            foreach (CartItem item in ItemCollection)
            {
                if (item._itemID == Id)
                {
                    return true;
                }
            }
            return false;
        }

        public void AddToCart(int Id, string name, double unitPrice, int quantity,string categoryName)
        {
            var newItem = new Models.CartItem(Id, name,categoryName,unitPrice,quantity);

            bool existed = ExistingItem(Id);
            if (existed)
            {
                //dataAdapter.IncreaseQuantityInShoppingCart(username,Id);
                this.IncreaseQuantity(Id);
            }else
            {
                AddToCart(newItem);
            }
        }

        public void DeleteFromCart(int requestedID)
        {
            foreach (Models.CartItem item in ItemCollection)
            {
                if (item._itemID == requestedID)
                {
                    ItemCollection.Remove(item);
                    break;
                }
            }
        }

        public void IncreaseQuantity(int requestedID)
        {
            foreach(Models.CartItem item in ItemCollection)
            {
                if(item._itemID == requestedID)
                {
                    item._quantity +=1;
                }
            }
        }

        public void DecreaseQuantity(int requestedID)
        {
            foreach(Models.CartItem item in ItemCollection)
            {
                if(item._itemID == requestedID)
                {
                    item._quantity -=1;
                }
            }
        }

        public double GetSubtotal()
        {
            double Subtotal = 0;
            foreach (Models.CartItem item in ItemCollection)
            {
                Subtotal += item.GetItemSubtotal();
            }

            return Subtotal;
        }

        public List<Models.CartItem> GetItemCollection()
        {
            //TO DO: 
            //foreach (CartItem item in ItemCollection)
            // {
            //     return (item.ItemName, item.Price, item.Quantity, item.GetItemSubtotal())
            // }
            return ItemCollection;
        } 

        public CartItem GetCartItem(int itemIndex)
        {
            return ItemCollection[itemIndex];
        }
    }
}