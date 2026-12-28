using System.ComponentModel.DataAnnotations;

namespace ProjectITI.ViewModels
{
    public class AddCategoryViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
    }
}



