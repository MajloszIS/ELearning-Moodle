using System.ComponentModel.DataAnnotations;

namespace ELearning.DTOs
{
    public class ClassSessionDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Temat jest wymagany")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Temat musi mieć od 3 do 150 znaków")]
        [Display(Name = "Temat zajęć")]
        public string Title { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "Opis może mieć maksymalnie 4000 znaków")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data zajęć")]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Wybierz przedmiot")]
        [Display(Name = "Przedmiot")]
        public Guid? SubjectId { get; set; }
    }
}