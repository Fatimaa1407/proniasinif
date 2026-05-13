using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Pronia.Models
{
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage ="Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }
    }
}
