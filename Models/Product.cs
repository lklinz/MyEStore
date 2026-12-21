using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class Product
    {
        [Required]
        public int _itemID { get; set; }

        [Required]
        public string? _itemName { get; set; }

        [Required]
        public double _unitPrice { get; set; }

        [Required]
        public string _categoryName {get; set;}

        public Product(int itemID, string itemName, string categoryName, double unitPrice)
        {
            _itemID = itemID;
            _itemName = itemName;
            _categoryName = categoryName;
            _unitPrice = unitPrice;
        }

    }
}