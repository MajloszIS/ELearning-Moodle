using ELearning.Data;
using ELearning.DTOs;
using ELearning.Models;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _context;

        public SubjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<List<Subject>> GetByTeacherAsync(string userId)
        {
            return await _context.Subjects
                .Where(s => s.Teachers.Any(t => t.UserId == userId))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<List<Subject>> GetByStudentAsync(string userId)
        {
            return await _context.Subjects
                .Where(s => s.StudentGroups.Any(g => g.Students.Any(st => st.UserId == userId)))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Subject?> GetByIdAsync(Guid id)
        {
            return await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Subject?> GetWithSessionsAsync(Guid id)
        {
            return await _context.Subjects
                .Include(s => s.ClassSessions.OrderBy(c => c.Date).ThenBy(c => c.Title))
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> CanEditAsync(Guid subjectId, string userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return true;
            }

            return await _context.Subjects
                .AnyAsync(s => s.Id == subjectId && s.Teachers.Any(t => t.UserId == userId));
        }

        public async Task<bool> CanViewAsync(Guid subjectId, string userId, bool isAdmin)
        {
            if (await CanEditAsync(subjectId, userId, isAdmin))
            {
                return true;
            }

            return await _context.Subjects
                .AnyAsync(s => s.Id == subjectId && s.StudentGroups.Any(g => g.Students.Any(st => st.UserId == userId)));
        }

        public async Task<bool> CreateAsync(SubjectDto dto, string teacherUserId)
        {
            Teacher? teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == teacherUserId);
            if (teacher == null)
            {
                return false;
            }

            Subject subject = new Subject
            {
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description
            };
            subject.Teachers.Add(teacher);

            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateAsync(Guid id, SubjectDto dto)
        {
            Subject subject = await _context.Subjects.FirstAsync(s => s.Id == id);
            subject.Name = dto.Name;
            subject.Code = dto.Code;
            subject.Description = dto.Description;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            Subject subject = await _context.Subjects.FirstAsync(s => s.Id == id);
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }
}
