using System.ComponentModel.DataAnnotations;

namespace ELearning.Models
{
    public class Student
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Numer albumu jest wymagany")]
        [RegularExpression(@"^\d{5,6}$", ErrorMessage = "Numer albumu to 5–6 cyfr")]
        [Display(Name = "Nr albumu")]
        public string AlbumNumber { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
