using ELearning.Data;
using ELearning.DTOs;
using ELearning.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Services
{
    // Logika bazodanowa i obsługa kont Identity dla studentów (oddzielona od kontrolera)
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentService(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Lista wszystkich studentów (dla Admina) wraz z danymi użytkownika i grupami
        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.StudentGroups.OrderBy(g => g.Name))
                .OrderBy(s => s.User!.LastName)
                .ThenBy(s => s.User!.FirstName)
                .ToListAsync();
        }

        // Lista studentów przypisanych do konkretnego nauczyciela + tylko grupy tego nauczyciela
        public async Task<List<Student>> GetByTeacherAsync(string teacherUserId)
        {
            return await _context.Students
                .Where(s => s.Teachers.Any(t => t.UserId == teacherUserId))
                .Include(s => s.User)
                .Include(s => s.StudentGroups
                    .Where(g => g.Teacher!.UserId == teacherUserId)
                    .OrderBy(g => g.Name))
                .OrderBy(s => s.User!.LastName)
                .ThenBy(s => s.User!.FirstName)
                .ToListAsync();
        }

        // Pojedynczy student ze szczegółami konta, grupami i przedmiotami tych grup
        public async Task<Student?> GetByIdAsync(Guid id)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.StudentGroups.OrderBy(g => g.Name))
                    .ThenInclude(g => g.Subjects)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Sprawdza uprawnienia: Admin może zarządzać każdym, nauczyciel tylko swoimi studentami
        public async Task<bool> CanManageAsync(Guid studentId, string userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return true;
            }

            return await _context.Students
                .AnyAsync(s => s.Id == studentId && s.Teachers.Any(t => t.UserId == userId));
        }

        // Tworzy konto logowania (ApplicationUser), nadaje rolę Student i zapisuje profil Student
        public async Task<string?> CreateAsync(StudentCreateDto dto, string userId, bool isAdmin)
        {
            string email = dto.Email.Trim();
            string albumNumber = dto.AlbumNumber.Trim();

            // Jeśli dodaje nauczyciel, szukamy jego profilu, aby od razu podpiąć studenta
            Teacher? teacher = null;
            if (!isAdmin)
            {
                teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
                if (teacher == null)
                {
                    return "Brak profilu nauczyciela.";
                }
            }

            // Nr albumu ma unikalny indeks w bazie — sprawdzamy wcześniej, żeby zwrócić czytelny komunikat
            if (await _context.Students.AnyAsync(s => s.AlbumNumber == albumNumber))
            {
                return "Student o podanym numerze albumu już istnieje.";
            }

            // UserName ustawiamy taki sam jak Email, bo logowanie w AccountController używa e-maila jako loginu
            ApplicationUser user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim()
            };

            // UserManager sam haszuje hasło i pilnuje reguł hasła oraz unikalności e-maila
            IdentityResult createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                return string.Join(" ", createResult.Errors.Select(e => e.Description));
            }

            await _userManager.AddToRoleAsync(user, AppRoles.Student);

            Student student = new Student
            {
                AlbumNumber = albumNumber,
                UserId = user.Id
            };

            if (teacher != null)
            {
                student.Teachers.Add(teacher);
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return null;
        }

        // Dopina istniejącego już w systemie studenta do listy zalogowanego nauczyciela (bez tworzenia nowego konta)
        public async Task<string?> AssignToTeacherAsync(string identifier, string teacherUserId)
        {
            string query = identifier.Trim();

            Teacher? teacher = await _context.Teachers
                .Include(t => t.Students)
                .FirstOrDefaultAsync(t => t.UserId == teacherUserId);
            if (teacher == null)
            {
                return "Brak profilu nauczyciela.";
            }

            // NormalizeEmail zamienia e-mail na wielkie litery — tak samo Identity trzyma go w NormalizedEmail
            string normalizedEmail = _userManager.NormalizeEmail(query);

            Student? student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s =>
                    s.AlbumNumber == query ||
                    (s.User != null && s.User.NormalizedEmail == normalizedEmail));

            if (student == null)
            {
                return "Nie znaleziono studenta o podanym numerze albumu lub adresie e-mail.";
            }

            if (teacher.Students.Any(s => s.Id == student.Id))
            {
                return "Ten student jest już na Twojej liście.";
            }

            teacher.Students.Add(student);
            await _context.SaveChangesAsync();
            return null;
        }

        // Aktualizuje dane studenta, e-mail/login oraz opcjonalnie ustawia nowe hasło
        public async Task<string?> UpdateAsync(Guid id, StudentEditDto dto)
        {
            Student? student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student?.User == null)
            {
                return "Nie znaleziono studenta.";
            }

            string email = dto.Email.Trim();
            string albumNumber = dto.AlbumNumber.Trim();

            // Sprawdzamy, czy inny student nie ma już takiego samego numeru albumu
            if (await _context.Students.AnyAsync(s => s.AlbumNumber == albumNumber && s.Id != id))
            {
                return "Inny student ma już ten numer albumu.";
            }

            ApplicationUser user = student.User;
            user.FirstName = dto.FirstName.Trim();
            user.LastName = dto.LastName.Trim();

            // Przy zmianie e-maila aktualizujemy też UserName, żeby student nadal logował się nowym adresem
            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                IdentityResult emailResult = await _userManager.SetEmailAsync(user, email);
                if (!emailResult.Succeeded)
                {
                    return string.Join(" ", emailResult.Errors.Select(e => e.Description));
                }

                IdentityResult userNameResult = await _userManager.SetUserNameAsync(user, email);
                if (!userNameResult.Succeeded)
                {
                    return string.Join(" ", userNameResult.Errors.Select(e => e.Description));
                }

                // SetEmailAsync resetuje EmailConfirmed na false, więc przywracamy true
                user.EmailConfirmed = true;
            }

            IdentityResult updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return string.Join(" ", updateResult.Errors.Select(e => e.Description));
            }

            // Reset hasła tylko wtedy, gdy nauczyciel/admin wpisał nowe hasło w formularzu
            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);
                IdentityResult passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                if (!passwordResult.Succeeded)
                {
                    return string.Join(" ", passwordResult.Errors.Select(e => e.Description));
                }
            }

            student.AlbumNumber = albumNumber;
            await _context.SaveChangesAsync();
            return null;
        }

        // Usuwa konto ApplicationUser (kaskada w bazie usuwa też rekord Student oraz powiązania z grupami i nauczycielami)
        public async Task DeleteAsync(Guid id)
        {
            Student? student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
            {
                return;
            }

            if (student.User != null)
            {
                await _userManager.DeleteAsync(student.User);
            }
            else
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }
}
