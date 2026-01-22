using System.ComponentModel.DataAnnotations;

namespace WebApplication55.ViewModels
{
    public class CreateVM
    {
        public string Id { get; set; }
        [Required]
        public IFormFile? Image { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "max 255 charecter allowed!")]
        public string Title { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "max 255 charecter allowed!")]
        public string Description { get; set; }
    }
}
