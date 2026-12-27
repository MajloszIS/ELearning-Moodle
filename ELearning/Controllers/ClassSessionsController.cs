using ELearning.DTOs;
using ELearning.Models;
using ELearning.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELearning.Controllers
{
    public class ClassSessionsController : BaseController
    {
        private readonly ISubjectService _subjectService;
        private readonly IClassSessionService _classSessionService;

        public ClassSessionsController(ISubjectService subjectService, IClassSessionService classSessionService)
        {
            _subjectService = subjectService;
            _classSessionService = classSessionService;
        }

        // GET: /ClassSessions
        public async Task<IActionResult> Index()
        {
            List<ClassSession> sessions;

            if (IsAdmin)
            {
                sessions = await _classSessionService.GetAllAsync();
            }
            else if (IsTeacher)
            {
                sessions = await _classSessionService.GetByTeacherAsync(UserId);
            }
            else
            {
                sessions = await _classSessionService.GetByStudentAsync(UserId);
            }

            return View(sessions);
        }

        // GET: /ClassSessions/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            ClassSession? session = await _classSessionService.GetByIdAsync(id);
            if (session == null || !await _subjectService.CanViewAsync(session.SubjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(session);
        }

        // GET: /ClassSessions/Create
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Create()
        {
            await PopulateSubjectsAsync();
            return View(new ClassSessionDto());
        }

        // POST: /ClassSessions/Create
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassSessionDto dto)
        {
            await ValidateSubjectAsync(dto);

            if (!ModelState.IsValid)
            {
                await PopulateSubjectsAsync(dto.SubjectId);
                return View(dto);
            }

            await _classSessionService.CreateAsync(dto);

            TempData["Success"] = "Dodano zajęcia.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /ClassSessions/Edit/{id}
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Edit(Guid id)
        {
            ClassSession? session = await _classSessionService.GetByIdAsync(id);
            if (session == null || !await _subjectService.CanEditAsync(session.SubjectId, UserId, IsAdmin))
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

        // POST: /ClassSessions/Edit/{id}
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ClassSessionDto dto)
        {
            ClassSession? session = await _classSessionService.GetByIdAsync(id);
            if (session == null || !await _subjectService.CanEditAsync(session.SubjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            await ValidateSubjectAsync(dto);

            if (!ModelState.IsValid)
            {
                dto.Id = id;
                await PopulateSubjectsAsync(dto.SubjectId);
                return View(dto);
            }

            await _classSessionService.UpdateAsync(id, dto);

            TempData["Success"] = "Zapisano zmiany.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /ClassSessions/Delete/{id}
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Delete(Guid id)
        {
            ClassSession? session = await _classSessionService.GetByIdAsync(id);
            if (session == null || !await _subjectService.CanEditAsync(session.SubjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: /ClassSessions/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            ClassSession? session = await _classSessionService.GetByIdAsync(id);
            if (session == null || !await _subjectService.CanEditAsync(session.SubjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            await _classSessionService.DeleteAsync(id);

            TempData["Success"] = "Usunięto zajęcia.";
            return RedirectToAction(nameof(Index));
        }

        // Przedmiot z formularza musi istnieć i należeć do zalogowanego nauczyciela
        private async Task ValidateSubjectAsync(ClassSessionDto dto)
        {
            if (!dto.SubjectId.HasValue)
            {
                return;
            }

            Subject? subject = await _subjectService.GetByIdAsync(dto.SubjectId.Value);
            if (subject == null || !await _subjectService.CanEditAsync(subject.Id, UserId, IsAdmin))
            {
                ModelState.AddModelError(nameof(dto.SubjectId), "Wybrany przedmiot nie istnieje");
            }
        }

        private async Task PopulateSubjectsAsync(Guid? selectedSubjectId = null)
        {
            // Formularz zajęć otwiera tylko admin albo nauczyciel
            List<Subject> subjects = IsAdmin
                ? await _subjectService.GetAllAsync()
                : await _subjectService.GetByTeacherAsync(UserId);

            var options = subjects.Select(s => new
            {
                s.Id,
                Display = string.IsNullOrEmpty(s.Code) ? s.Name : s.Name + " - " + s.Code
            });

            ViewBag.Subjects = new SelectList(options, "Id", "Display", selectedSubjectId);
            ViewBag.HasSubjects = subjects.Count > 0;
        }
    }
}
