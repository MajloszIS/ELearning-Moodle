using System.ComponentModel.DataAnnotations;

namespace ELearning.Models
{
    public class ClassSession
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Temat jest wymagany")]
        [StringLength(150, ErrorMessage = "Temat może mieć maksymalnie 150 znaków")]
        [Display(Name = "Temat zajęć")]
        public string Title { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "Opis może mieć maksymalnie 4000 znaków")]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data zajęć")]
        public DateTime? Date { get; set; }

        [Display(Name = "Przedmiot")]
        public Guid SubjectId { get; set; }
        public Subject? Subject { get; set; }
    }
}
