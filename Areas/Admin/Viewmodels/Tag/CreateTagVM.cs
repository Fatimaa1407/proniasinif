using System.ComponentModel.DataAnnotations;

namespace Pronia.Areas.Admin.Viewmodels.Tag
{
    public class CreateTagVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int ProductId { get; set; }
    }
}
