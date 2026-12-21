using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class CartItem : Product
    {

        [Range(0, 20)]
        [Required]
        public int _quantity { get; set; }

        public double GetItemSubtotal()
        {
            return _quantity * _unitPrice;
        }

        public CartItem(int itemID, string itemName, string categoryName, double unitPrice,int quantity)
            : base(itemID,itemName,categoryName,unitPrice)
        {
            _quantity = quantity;

        }
    }
}