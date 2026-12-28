using System.ComponentModel;

namespace ProjectITI.ViewModels
{
    public class DetailsProductViewModel
    {
        public int ProductId { get; set; }

        [DisplayName("Product Title")]
        public string Title { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public string ImagePath { get; set; }

        [DisplayName("Category")]
        public string CategoryName { get; set; }
    }
}




