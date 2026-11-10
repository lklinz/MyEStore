using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class CartItem
    {
        [Required]
        public int ItemID { get; set; }

        [Required]
        public string ItemName { get; set; }

        [Required]
        public double Price { get; set; }

        [Range(0, 20)]
        [Required]
        public int Quantity { get; set; }

        [Required]
        private int CategoryID { get; set; }

        [Required]
        private string CategoryName { get; set; }

        public double GetItemSubtotal()
        {
            return Quantity * Price;
        }

        public CartItem(int id, string name, double price, int quantity, int categoryID, string categoryName)
        {
            ItemName = name;
            ItemID = id;
            Price = price;
            Quantity = quantity;
            CategoryID = categoryID;
            CategoryName = categoryName;

        }
    }
}