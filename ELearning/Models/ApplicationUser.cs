using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ELearning.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Imię")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Data rejestracji")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Teacher? Teacher { get; set; }
        public Student? Student { get; set; }
    }
}
