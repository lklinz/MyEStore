using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class Category
    {
        [Required]
        public int CategoryID {get;set;}

        [Required]
        public string CategoryName {get;set;}

        [DataType(DataType.MultilineText)]
        public string? Description {get;set;}

        public Category(int categoryID, string categoryName, string description)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;
            Description = description;
        }
    }
}