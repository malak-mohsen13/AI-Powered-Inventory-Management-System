using System.ComponentModel.DataAnnotations;

namespace ProjectITI.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please enter category name")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; }

        //------------------------------//

        [Required(ErrorMessage = "Please enter category description")]
        [StringLength(300, MinimumLength = 5,
        ErrorMessage = "Description must be between 5 and 300 characters")]
        public string Description { get; set; }



        public ICollection<Product> products { get; set; } = new HashSet<Product>();
    }
}

