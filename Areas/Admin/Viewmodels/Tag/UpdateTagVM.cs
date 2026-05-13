using System.ComponentModel.DataAnnotations;

namespace Pronia.Areas.Admin.Viewmodels.Tag
{
    public class UpdateTagVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
