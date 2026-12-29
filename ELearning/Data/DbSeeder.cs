using ELearning.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Data
{
    // Uzupełnia brakujące dane startowe. Istniejących kont i przedmiotów nie zmienia.
    public class DbSeeder
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DbSeeder> _logger;

        public DbSeeder(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger<DbSeeder> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SeedRolesAsync()
        {
            foreach (string role in new[] { AppRoles.Admin, AppRoles.Teacher, AppRoles.Student })
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    ThrowIfFailed(await _roleManager.CreateAsync(new IdentityRole(role)));
                }
            }
        }

        public async Task SeedTestDataAsync()
        {
            string? password = _configuration["TestAccounts:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Pominięto konta testowe: brak TestAccounts:Password w User Secrets (instrukcja w README).");
                return;
            }

            await EnsureUserAsync("admin@elearning.pl", "Adam", "Admin", AppRoles.Admin, password);

            Teacher nowak = await EnsureTeacherAsync("nowak@elearning.pl", "Jan", "Nowak", "dr inż.", password);
            Teacher wisniewska = await EnsureTeacherAsync("wisniewska@elearning.pl", "Anna", "Wiśniewska", "dr", password);

            Student kowalski = await EnsureStudentAsync("kowalski@elearning.pl", "Piotr", "Kowalski", "100001", password);
            Student zielinska = await EnsureStudentAsync("zielinska@elearning.pl", "Maria", "Zielińska", "100002", password);
            Student lewandowski = await EnsureStudentAsync("lewandowski@elearning.pl", "Tomasz", "Lewandowski", "100003", password);

            // Przypisanie przykładowych studentów do nauczycieli, jeśli relacja jest jeszcze pusta
            if (!await _context.Teachers.AnyAsync(t => t.Students.Any()))
            {
                nowak.Students.Add(kowalski);
                nowak.Students.Add(zielinska);

                wisniewska.Students.Add(zielinska);
                wisniewska.Students.Add(lewandowski);

                await _context.SaveChangesAsync();
            }

            // Przykładowe przedmioty tylko wtedy, gdy żaden przedmiot nie ma jeszcze nauczyciela
            if (!await _context.Subjects.AnyAsync(s => s.Teachers.Any()))
            {
                _context.Subjects.AddRange(
                    new Subject
                    {
                        Name = "Aplikacje webowe w ASP MVC",
                        Code = "AW-MVC",
                        Description = "Tworzenie aplikacji webowych w ASP.NET Core MVC z bazą danych i systemem kont.",
                        Teachers = { nowak },
                        ClassSessions =
                        {
                            new ClassSession { Title = "Wprowadzenie do MVC", Description = "Kontrolery, widoki, modele i routing.", Date = new DateTime(2026, 10, 5) },
                            new ClassSession { Title = "Formularze i walidacja", Description = "Tag helpery, DataAnnotations, ModelState.", Date = new DateTime(2026, 10, 12) },
                            new ClassSession { Title = "Entity Framework Core", Description = "DbContext, migracje i relacje.", Date = new DateTime(2026, 10, 19) }
                        }
                    },
                    new Subject
                    {
                        Name = "Bazy danych",
                        Code = "BD",
                        Description = "Projektowanie relacyjnych baz danych i język SQL.",
                        Teachers = { nowak },
                        ClassSessions =
                        {
                            new ClassSession { Title = "Model relacyjny", Description = "Tabele, klucze i normalizacja.", Date = new DateTime(2026, 10, 7) },
                            new ClassSession { Title = "Zapytania SELECT", Description = "Złączenia, grupowanie i podzapytania.", Date = new DateTime(2026, 10, 14) }
                        }
                    },
                    new Subject
                    {
                        Name = "Algorytmy i struktury danych",
                        Code = "AISD",
                        Description = "Złożoność obliczeniowa, sortowanie, drzewa i grafy.",
                        Teachers = { wisniewska },
                        ClassSessions =
                        {
                            new ClassSession { Title = "Złożoność obliczeniowa", Description = "Notacja O i analiza algorytmów.", Date = new DateTime(2026, 10, 6) },
                            new ClassSession { Title = "Algorytmy sortowania", Description = "Quicksort, mergesort i heapsort.", Date = new DateTime(2026, 10, 13) }
                        }
                    });

                await _context.SaveChangesAsync();
            }

            // Przykładowe grupy studentów i ich dostęp do przedmiotów
            if (!await _context.StudentGroups.AnyAsync())
            {
                StudentGroup ps1 = new StudentGroup
                {
                    Name = "PS-1",
                    Description = "Grupa pracowni specjalistycznej 1",
                    TeacherId = nowak.Id,
                    Students = { kowalski, zielinska }
                };

                StudentGroup bd1 = new StudentGroup
                {
                    Name = "BD-1",
                    Description = "Grupa laboratoryjna z baz danych",
                    TeacherId = nowak.Id,
                    Students = { kowalski }
                };

                StudentGroup aisd1 = new StudentGroup
                {
                    Name = "AISD-1",
                    Description = "Grupa ćwiczeniowa z algorytmów",
                    TeacherId = wisniewska.Id,
                    Students = { zielinska, lewandowski }
                };

                Subject? awMvc = await _context.Subjects.FirstOrDefaultAsync(s => s.Code == "AW-MVC");
                if (awMvc != null)
                {
                    ps1.Subjects.Add(awMvc);
                }

                Subject? bd = await _context.Subjects.FirstOrDefaultAsync(s => s.Code == "BD");
                if (bd != null)
                {
                    bd1.Subjects.Add(bd);
                }

                Subject? aisd = await _context.Subjects.FirstOrDefaultAsync(s => s.Code == "AISD");
                if (aisd != null)
                {
                    aisd1.Subjects.Add(aisd);
                }

                _context.StudentGroups.AddRange(ps1, bd1, aisd1);
                await _context.SaveChangesAsync();
            }
        }

        private async Task<ApplicationUser> EnsureUserAsync(string email, string firstName, string lastName, string role, string password)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName
                };
                ThrowIfFailed(await _userManager.CreateAsync(user, password));
            }

            if (!await _userManager.IsInRoleAsync(user, role))
            {
                ThrowIfFailed(await _userManager.AddToRoleAsync(user, role));
            }

            return user;
        }

        private async Task<Teacher> EnsureTeacherAsync(string email, string firstName, string lastName, string academicTitle, string password)
        {
            ApplicationUser user = await EnsureUserAsync(email, firstName, lastName, AppRoles.Teacher, password);

            Teacher? teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (teacher == null)
            {
                teacher = new Teacher { UserId = user.Id, AcademicTitle = academicTitle };
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();
            }

            return teacher;
        }

        private async Task<Student> EnsureStudentAsync(string email, string firstName, string lastName, string albumNumber, string password)
        {
            ApplicationUser user = await EnsureUserAsync(email, firstName, lastName, AppRoles.Student, password);

            Student? student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
            if (student == null)
            {
                // Numer albumu musi być unikalny, a w bazie mogą być już inni studenci
                int number = int.Parse(albumNumber);
                while (await _context.Students.AnyAsync(s => s.AlbumNumber == number.ToString()))
                {
                    number++;
                }

                student = new Student { UserId = user.Id, AlbumNumber = number.ToString() };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }

            return student;
        }

        private static void ThrowIfFailed(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new Exception("Błąd tworzenia danych startowych: " + string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
