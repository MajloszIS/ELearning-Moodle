using System.ComponentModel.DataAnnotations;

namespace ELearning.DTOs
{
    public class StudentAssignDto
    {
        [Required(ErrorMessage = "Podaj numer albumu lub e-mail")]
        [Display(Name = "Nr albumu lub e-mail")]
        public string Identifier { get; set; } = string.Empty;
    }
}
