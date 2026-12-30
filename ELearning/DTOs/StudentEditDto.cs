using System.ComponentModel.DataAnnotations;

namespace ELearning.DTOs
{
    public class StudentEditDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Imię jest wymagane")]
        [Display(Name = "Imię")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail jest wymagany")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nr albumu jest wymagany")]
        [Display(Name = "Nr albumu")]
        public string AlbumNumber { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Nowe hasło (opcjonalnie)")]
        public string? NewPassword { get; set; }
    }
}
