using ELearning.DTOs;
using ELearning.Models;
using ELearning.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearning.Controllers
{
    // Kontroler dostępny tylko dla Admina i Nauczyciela (studenci dostają AccessDenied);
    // dziedziczenie po BaseController daje dostęp do UserId, IsAdmin i IsTeacher
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Teacher)]
    public class StudentsController : BaseController
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Students — lista wszystkich studentów (Admin) lub tylko własnych (Nauczyciel)
        public async Task<IActionResult> Index()
        {
            List<Student> students = IsAdmin
                ? await _studentService.GetAllAsync()
                : await _studentService.GetByTeacherAsync(UserId);

            return View(students);
        }

        // GET: /Students/Details/{id} — podgląd danych studenta i jego grup
        public async Task<IActionResult> Details(Guid id)
        {
            Student? student = await _studentService.GetByIdAsync(id);
            // Zwracamy NotFound także przy braku uprawnień, żeby nie ujawniać istnienia cudzych rekordów
            if (student == null || !await _studentService.CanManageAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: /Students/Create — wyświetla pusty formularz dodawania nowego studenta
        public IActionResult Create()
        {
            return View(new StudentCreateDto());
        }

        // POST: /Students/Create — odbiera formularz, sprawdza walidację i zakłada konto studenta
        [HttpPost]
        [ValidateAntiForgeryToken] // chroni formularz przed atakiem CSRF
        public async Task<IActionResult> Create(StudentCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Serwis zwraca null przy sukcesie albo tekst błędu do pokazania nad formularzem
            string? error = await _studentService.CreateAsync(dto, UserId, IsAdmin);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(dto);
            }

            // TempData przetrwa jedno przekierowanie — wyświetli zielony komunikat na liście
            TempData["Success"] = "Dodano studenta.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Assign — formularz przypisania istniejącego studenta (tylko dla Nauczyciela)
        [Authorize(Roles = AppRoles.Teacher)]
        public IActionResult Assign()
        {
            return View(new StudentAssignDto());
        }

        // POST: /Students/Assign — wyszukuje studenta po nr albumu / e-mailu i dopina do nauczyciela
        [HttpPost]
        [Authorize(Roles = AppRoles.Teacher)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(StudentAssignDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            string? error = await _studentService.AssignToTeacherAsync(dto.Identifier, UserId);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(dto);
            }

            TempData["Success"] = "Przypisano studenta do Twojej listy.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Edit/{id} — ładuje aktualne dane studenta do DTO i pokazuje formularz edycji
        public async Task<IActionResult> Edit(Guid id)
        {
            Student? student = await _studentService.GetByIdAsync(id);
            if (student?.User == null || !await _studentService.CanManageAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            StudentEditDto dto = new StudentEditDto
            {
                Id = student.Id,
                FirstName = student.User.FirstName,
                LastName = student.User.LastName,
                Email = student.User.Email ?? string.Empty,
                AlbumNumber = student.AlbumNumber
            };

            return View(dto);
        }

        // POST: /Students/Edit/{id} — zapisuje zmienione dane studenta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, StudentEditDto dto)
        {
            // Ponowna weryfikacja uprawnień przy POST (żeby nikt nie wysłał żądania dla cudzego id)
            if (!await _studentService.CanManageAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                dto.Id = id;
                return View(dto);
            }

            string? error = await _studentService.UpdateAsync(id, dto);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                dto.Id = id;
                return View(dto);
            }

            TempData["Success"] = "Zapisano zmiany.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /Students/Delete/{id} — wyświetla stronę z potwierdzeniem usunięcia
        public async Task<IActionResult> Delete(Guid id)
        {
            Student? student = await _studentService.GetByIdAsync(id);
            if (student == null || !await _studentService.CanManageAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: /Students/Delete/{id} — faktycznie usuwa studenta po kliknięciu potwierdzenia
        // ActionName("Delete") sprawia, że adres URL to nadal /Students/Delete/{id}, mimo innej nazwy metody w C#
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!await _studentService.CanManageAsync(id, UserId, IsAdmin))
            {
                return NotFound();
            }

            await _studentService.DeleteAsync(id);

            TempData["Success"] = "Usunięto studenta.";
            return RedirectToAction(nameof(Index));
        }
    }
}
