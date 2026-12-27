using ELearning.DTOs;
using ELearning.Models;

namespace ELearning.Services
{
    public interface IClassSessionService
    {
        Task<List<ClassSession>> GetAllAsync();
        Task<List<ClassSession>> GetByTeacherAsync(string userId);
        Task<List<ClassSession>> GetByStudentAsync(string userId);
        Task<ClassSession?> GetByIdAsync(Guid id);

        Task CreateAsync(ClassSessionDto dto);
        Task UpdateAsync(Guid id, ClassSessionDto dto);
        Task DeleteAsync(Guid id);
    }
}
