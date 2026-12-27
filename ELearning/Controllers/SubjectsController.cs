using ELearning.DTOs;
using ELearning.Models;
using ELearning.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearning.Controllers
{
    public class SubjectsController : BaseController
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // GET: /Subjects
        public async Task<IActionResult> Index()
        {
            List<Subject> subjects;

            if (IsAdmin)
            {
                subjects = await _subjectService.GetAllAsync();
            }
            else if (IsTeacher)
            {
                subjects = await _subjectService.GetByTeacherAsync(UserId);
            }
            else
            {
                subjects = await _subjectService.GetByStudentAsync(UserId);
            }

            return View(subjects);
        }

        // GET: /Subjects/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            Subject? subject = await _subjectService.GetWithSessionsAsync(id);
            if (subject == null || !await _subjectService.CanViewAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(subject);
        }

        // GET: /Subjects/Create
        [Authorize(Roles = AppRoles.Teacher)]
        public IActionResult Create()
        {
            return View(new SubjectDto());
        }

        // POST: /Subjects/Create
        [HttpPost]
        [Authorize(Roles = AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubjectDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            bool created = await _subjectService.CreateAsync(dto, UserId);
            if (!created)
            {
                return Forbid();
            }

            TempData["Success"] = "Dodano przedmiot.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Subjects/Edit/{id}
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Edit(Guid id)
        {
            Subject? subject = await _subjectService.GetByIdAsync(id);
            if (subject == null || !await _subjectService.CanEditAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            SubjectDto dto = new SubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Code = subject.Code,
                Description = subject.Description
            };

            return View(dto);
        }

        // POST: /Subjects/Edit/{id}
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, SubjectDto dto)
        {
            Subject? subject = await _subjectService.GetByIdAsync(id);
            if (subject == null || !await _subjectService.CanEditAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                dto.Id = id;
                return View(dto);
            }

            await _subjectService.UpdateAsync(id, dto);

            TempData["Success"] = "Zapisano zmiany.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /Subjects/Delete/{id}
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        public async Task<IActionResult> Delete(Guid id)
        {
            Subject? subject = await _subjectService.GetByIdAsync(id);
            if (subject == null || !await _subjectService.CanEditAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(subject);
        }

        // POST: /Subjects/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            Subject? subject = await _subjectService.GetByIdAsync(id);
            if (subject == null || !await _subjectService.CanEditAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            await _subjectService.DeleteAsync(id);

            TempData["Success"] = "Usunięto przedmiot.";
            return RedirectToAction(nameof(Index));
        }
    }
}
