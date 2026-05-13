using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pronia.Models
{
    public class Product : BaseEntity
    {
        [Required(ErrorMessage ="Title is required")]
        [StringLength(30)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [StringLength(5)]
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public List<Tag> Tags { get; set; }
    }
}
