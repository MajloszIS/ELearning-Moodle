using ELearning.DTOs;
using ELearning.Models;
using ELearning.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        // GET: /ClassSessions/Create?subjectId={id}
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Create(Guid subjectId)
        {
            Subject? subject = await _subjectService.GetByIdAsync(subjectId);
            if (subject == null || !await _subjectService.CanEditAsync(subjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            ViewBag.SubjectName = subject.Name;
            return View(new ClassSessionDto { SubjectId = subjectId });
        }

        // POST: /ClassSessions/Create
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassSessionDto dto)
        {
            Subject? subject = await _subjectService.GetByIdAsync(dto.SubjectId);
            if (subject == null || !await _subjectService.CanEditAsync(dto.SubjectId, UserId, IsAdmin))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.SubjectName = subject.Name;
                return View(dto);
            }

            await _classSessionService.CreateAsync(dto);

            TempData["Success"] = "Dodano zajęcia.";
            return RedirectToAction("Details", "Subjects", new { id = dto.SubjectId });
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

            ViewBag.SubjectName = session.Subject?.Name;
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

            if (!ModelState.IsValid)
            {
                dto.Id = id;
                ViewBag.SubjectName = session.Subject?.Name;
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
            return RedirectToAction("Details", "Subjects", new { id = session.SubjectId });
        }
    }
}
