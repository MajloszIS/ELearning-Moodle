using ELearning.Data;
using ELearning.DTOs;
using ELearning.Models;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Services
{
    public class ClassSessionService : IClassSessionService
    {
        private readonly AppDbContext _context;

        public ClassSessionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClassSession>> GetAllAsync()
        {
            return await _context.ClassSessions
                .Include(c => c.Subject)
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<ClassSession>> GetByTeacherAsync(string userId)
        {
            return await _context.ClassSessions
                .Include(c => c.Subject)
                .Where(c => c.Subject!.Teachers.Any(t => t.UserId == userId))
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<ClassSession>> GetByStudentAsync(string userId)
        {
            return await _context.ClassSessions
                .Include(c => c.Subject)
                .Where(c => c.Subject!.Students.Any(st => st.UserId == userId))
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<ClassSession?> GetByIdAsync(Guid id)
        {
            return await _context.ClassSessions
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CreateAsync(ClassSessionDto dto)
        {
            ClassSession session = new ClassSession
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                SubjectId = dto.SubjectId!.Value
            };

            _context.ClassSessions.Add(session);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, ClassSessionDto dto)
        {
            ClassSession session = await _context.ClassSessions.FirstAsync(c => c.Id == id);
            session.Title = dto.Title;
            session.Description = dto.Description;
            session.Date = dto.Date;
            session.SubjectId = dto.SubjectId!.Value;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            ClassSession session = await _context.ClassSessions.FirstAsync(c => c.Id == id);
            _context.ClassSessions.Remove(session);
            await _context.SaveChangesAsync();
        }
    }
}
