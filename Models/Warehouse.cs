using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class Warehouse : Product
    {

        [Required]
        public int _stock { get; set; }


        public Warehouse(int itemID, string itemName, string categoryName, double unitPrice,int stock)
            : base(itemID,itemName,categoryName,unitPrice)
        {
            _stock = stock;

        }
    }
}