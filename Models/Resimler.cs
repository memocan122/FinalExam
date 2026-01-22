using System.ComponentModel.DataAnnotations;

namespace WebApplication55.Models
{
    public class Resimler
    {
        public string Id { get; set; }

        [Required]
        public string Image { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "max 255 charecter allowed!")]
        public string Title { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "max 255 charecter allowed!")]
        public string Description { get; set; }
    }
}
