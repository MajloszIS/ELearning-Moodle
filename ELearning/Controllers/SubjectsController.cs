using ELearning.Data;
using ELearning.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Controllers
{
    [Authorize]
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Subjects
        public async Task<IActionResult> Index()
        {
            List<Subject> subjects = await _context.Subjects.ToListAsync();
            return View(subjects);
        }

        // GET: /Subjects/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            Subject? subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // GET: /Subjects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (!ModelState.IsValid)
            {
                return View(subject);
            }

            subject.CreatedAt = DateTime.Now;
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Dodano przedmiot.";
            return RedirectToAction("Index");
        }

        // GET: /Subjects/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            Subject? subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: /Subjects/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Subject subject)
        {
            if (!ModelState.IsValid)
            {
                return View(subject);
            }

            Subject? existing = await _context.Subjects.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = subject.Name;
            existing.Code = subject.Code;
            existing.Description = subject.Description;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Zapisano zmiany.";
            return RedirectToAction("Details", new { id = id });
        }

        // GET: /Subjects/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            Subject? subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: /Subjects/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            Subject? subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Usunięto przedmiot.";
            return RedirectToAction("Index");
        }
    }
}
