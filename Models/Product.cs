using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectITI.Models
{
    public class Product
    {

        public int ProductId { get; set; }

        //-----------------------------//

        [Required(ErrorMessage = "Please enter product title")]
        [MinLength(3, ErrorMessage = "Title must be at least 3 characters")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        //------------------------------//

        [Range(1, 1000000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        //------------------------------//

        [Required(ErrorMessage = "Please enter product description")]
        [StringLength(500, MinimumLength = 5,
    ErrorMessage = "Description must be between 5 and 500 characters")]
        public string Description { get; set; }

        //------------------------------//

        [Range(1, 100000, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        //------------------------------//
        public string ImagePath { get; set; }

        //------------------------------//

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category ? Category { get; set; }
    }
}
