using ELearning.Data;
using ELearning.DTOs;
using ELearning.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Controllers
{
    public class ClassSessionsController : Controller
    {
        private readonly AppDbContext _context;

        public ClassSessionsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<ClassSession> sessions = await _context.ClassSessions
                .Include(c => c.Subject)
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Title)
                .ToListAsync();

            return View(sessions);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            ClassSession? session = await _context.ClassSessions
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateSubjectsAsync();
            return View(new ClassSessionDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassSessionDto dto)
        {
            if (dto.SubjectId.HasValue)
            {
                bool subjectExists = await _context.Subjects.AnyAsync(s => s.Id == dto.SubjectId.Value);
                if (!subjectExists)
                {
                    ModelState.AddModelError(nameof(dto.SubjectId), "Wybrany przedmiot nie istnieje");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateSubjectsAsync(dto.SubjectId);
                return View(dto);
            }

            ClassSession session = new ClassSession
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                SubjectId = dto.SubjectId!.Value
            };

            _context.ClassSessions.Add(session);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Dodano zajęcia.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            ClassSession? session = await _context.ClassSessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }

            ClassSessionDto dto = new ClassSessionDto
            {
                Id = session.Id,
                Title = session.Title,
                Description = session.Description,
                Date = session.Date,
                SubjectId = session.SubjectId
            };

            await PopulateSubjectsAsync(dto.SubjectId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ClassSessionDto dto)
        {
            if (dto.SubjectId.HasValue)
            {
                bool subjectExists = await _context.Subjects.AnyAsync(s => s.Id == dto.SubjectId.Value);
                if (!subjectExists)
                {
                    ModelState.AddModelError(nameof(dto.SubjectId), "Wybrany przedmiot nie istnieje");
                }
            }

            if (!ModelState.IsValid)
            {
                dto.Id = id;
                await PopulateSubjectsAsync(dto.SubjectId);
                return View(dto);
            }

            ClassSession? existing = await _context.ClassSessions.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Date = dto.Date;
            existing.SubjectId = dto.SubjectId!.Value;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Zapisano zmiany.";
            return RedirectToAction(nameof(Details), new { id = existing.Id });
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            ClassSession? session = await _context.ClassSessions
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            ClassSession? session = await _context.ClassSessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }

            _context.ClassSessions.Remove(session);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Usunięto zajęcia.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSubjectsAsync(Guid? selectedSubjectId = null)
        {
            var subjects = await _context.Subjects
                .OrderBy(s => s.Name)
                .Select(s => new
                {
                    s.Id,
                    Display = string.IsNullOrEmpty(s.Code) ? s.Name : s.Name + " - " + s.Code
                })
                .ToListAsync();

            ViewBag.Subjects = new SelectList(subjects, "Id", "Display", selectedSubjectId);
            ViewBag.HasSubjects = subjects.Count > 0;
        }
    }
}