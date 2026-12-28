using System.ComponentModel.DataAnnotations;

namespace ProjectITI.ViewModels
{
    public class AddProductViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Image Path is required")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        public int CategoryId { get; set; }
    }
}





