using System.ComponentModel.DataAnnotations;

namespace ELearning.Models
{
    public class Teacher
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [StringLength(50)]
        [Display(Name = "Tytuł naukowy")]
        public string? AcademicTitle { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();

        public ICollection<Student> Students { get; set; } = new List<Student>();

        public ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
    }
}
