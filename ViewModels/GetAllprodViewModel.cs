using System.ComponentModel;

namespace ProjectITI.ViewModels
{
    public class GetAllprodViewModel
    {
        public int ProductId { get; set; }

        [DisplayName("Product Title")]
        public string Title { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public string ImagePath { get; set; }

        public string CategoryName { get; set; }

    }
}
