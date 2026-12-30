using ELearning.DTOs;
using ELearning.Models;

namespace ELearning.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();
        Task<List<Student>> GetByTeacherAsync(string teacherUserId);
        Task<Student?> GetByIdAsync(Guid id);

        // Admin: każdy student, nauczyciel: tylko student ze swojej listy
        Task<bool> CanManageAsync(Guid studentId, string userId, bool isAdmin);

        // Zwraca null przy sukcesie lub komunikat błędu
        Task<string?> CreateAsync(StudentCreateDto dto, string userId, bool isAdmin);
        Task<string?> AssignToTeacherAsync(string identifier, string teacherUserId);
        Task<string?> UpdateAsync(Guid id, StudentEditDto dto);
        Task DeleteAsync(Guid id);
    }
}
