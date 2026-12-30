using ELearning.DTOs;
using ELearning.Models;

namespace ELearning.Services
{
    public interface IClassSessionService
    {
        Task<ClassSession?> GetByIdAsync(Guid id);

        Task CreateAsync(ClassSessionDto dto);
        Task UpdateAsync(Guid id, ClassSessionDto dto);
        Task DeleteAsync(Guid id);
    }
}
