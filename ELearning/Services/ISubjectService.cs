using ELearning.DTOs;
using ELearning.Models;

namespace ELearning.Services
{
    public interface ISubjectService
    {
        Task<List<Subject>> GetAllAsync();
        Task<List<Subject>> GetByTeacherAsync(string userId);
        Task<List<Subject>> GetByStudentAsync(string userId);
        Task<Subject?> GetByIdAsync(Guid id);
        Task<Subject?> GetWithSessionsAsync(Guid id);

        // Admin: każdy przedmiot, nauczyciel: tylko swój
        Task<bool> CanEditAsync(Guid subjectId, string userId, bool isAdmin);

        // Jak wyżej, a dodatkowo student należący do grupy z dostępem do przedmiotu
        Task<bool> CanViewAsync(Guid subjectId, string userId, bool isAdmin);

        // false, gdy konto nie ma profilu nauczyciela
        Task<bool> CreateAsync(SubjectDto dto, string teacherUserId);
        Task UpdateAsync(Guid id, SubjectDto dto);
        Task DeleteAsync(Guid id);
    }
}
