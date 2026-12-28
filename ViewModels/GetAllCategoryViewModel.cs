using System.ComponentModel;

namespace ProjectITI.ViewModels
{
    public class GetAllCategoryViewModel
    {
        public int CategoryId { get; set; }

        [DisplayName("Category Name")]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}





