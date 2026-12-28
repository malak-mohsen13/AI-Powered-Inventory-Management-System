using System.ComponentModel.DataAnnotations;

namespace ProjectITI.ViewModels
{
    public class AIChatViewModel
    {
        [Required(ErrorMessage = "Please enter your question")]
        public string Question { get; set; }

        public string? Answer { get; set; }
    }
}



