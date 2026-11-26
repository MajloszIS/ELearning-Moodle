using System.ComponentModel.DataAnnotations;

namespace ELearning.DTOs
{
    // DTO (Data Transfer Object) — dane przesyłane z formularza logowania do kontrolera.
    // Nie jest encją: nie ma tabeli w bazie.
    public class LoginDto
    {
        [Required(ErrorMessage = "Podaj adres e-mail")]
        [EmailAddress(ErrorMessage = "Niepoprawny adres e-mail")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Zapamiętaj mnie")]
        public bool RememberMe { get; set; }
    }
}
