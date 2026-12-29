using System.ComponentModel.DataAnnotations;

namespace ELearning.Models
{
    public class StudentGroup
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Nazwa grupy jest wymagana")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa grupy musi mieć od 2 do 100 znaków")]
        [Display(Name = "Nazwa grupy")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Opis może mieć maksymalnie 1000 znaków")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Display(Name = "Utworzono")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Nauczyciel")]
        public Guid TeacherId { get; set; }
        public Teacher? Teacher { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
