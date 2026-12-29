using ELearning.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ELearning.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subject> Subjects { get; set; }
        public DbSet<ClassSession> ClassSessions { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentGroup> StudentGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Teacher)
                .WithOne(t => t.User)
                .HasForeignKey<Teacher>(t => t.UserId);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId);

            builder.Entity<Student>()
                .HasIndex(s => s.AlbumNumber)
                .IsUnique();

            builder.Entity<ClassSession>()
                .HasOne(c => c.Subject)
                .WithMany(s => s.ClassSessions)
                .HasForeignKey(c => c.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Subject>()
                .HasMany(s => s.Teachers)
                .WithMany(t => t.Subjects)
                .UsingEntity(j => j.ToTable("SubjectTeachers"));

            builder.Entity<Subject>()
                .HasMany(s => s.StudentGroups)
                .WithMany(g => g.Subjects)
                .UsingEntity(j => j.ToTable("SubjectGroups"));

            builder.Entity<StudentGroup>()
                .HasOne(g => g.Teacher)
                .WithMany(t => t.StudentGroups)
                .HasForeignKey(g => g.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentGroup>()
                .HasIndex(g => new { g.TeacherId, g.Name })
                .IsUnique();

            builder.Entity<StudentGroup>()
                .HasMany(g => g.Students)
                .WithMany(st => st.StudentGroups)
                .UsingEntity(j => j.ToTable("StudentGroupStudents"));

            builder.Entity<Teacher>()
                .HasMany(t => t.Students)
                .WithMany(st => st.Teachers)
                .UsingEntity<Dictionary<string, object>>(
                    "TeacherStudents",
                    j => j.HasOne<Student>()
                        .WithMany()
                        .HasForeignKey("StudentsId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Teacher>()
                        .WithMany()
                        .HasForeignKey("TeachersId")
                        .OnDelete(DeleteBehavior.Restrict),
                    j =>
                    {
                        j.HasKey("TeachersId", "StudentsId");
                        j.ToTable("TeacherStudents");
                    });
        }
    }
}
