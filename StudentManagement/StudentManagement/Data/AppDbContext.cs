using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Lecturer> Lecturers { get; set; } = null!;
        public DbSet<Class> Classes { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<Section> Sections { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<GradeItem> GradeItems { get; set; } = null!;
        public DbSet<StudentGrades> StudentGrades { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== User Relations =====
            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithMany(s => s.Users)
                .HasForeignKey(u => u.StudentID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Lecturer)
                .WithMany(l => l.Users)
                .HasForeignKey(u => u.LecturerID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Student Relations =====
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassID)
                .OnDelete(DeleteBehavior.SetNull);

            // ===== Class Relations =====
            modelBuilder.Entity<Class>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Classes)
                .HasForeignKey(c => c.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Class>()
                .HasOne(c => c.AdvisorLecturer)
                .WithMany()
                .HasForeignKey(c => c.AdvisorLecturerID)
                .OnDelete(DeleteBehavior.SetNull);

            // ===== Lecturer Relations =====
            modelBuilder.Entity<Lecturer>()
                .HasOne(l => l.Department)
                .WithMany(d => d.Lecturers)
                .HasForeignKey(l => l.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Section Relations =====
            modelBuilder.Entity<Section>()
                .HasOne(s => s.Subject)
                .WithMany(s => s.Sections)
                .HasForeignKey(s => s.SubjectID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Section>()
                .HasOne(s => s.Lecturer)
                .WithMany(l => l.Sections)
                .HasForeignKey(s => s.LecturerID)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Enrollment Relations =====
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SectionID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== GradeItem Relations =====
            modelBuilder.Entity<GradeItem>()
                .HasOne(g => g.Section)
                .WithMany(s => s.GradeItems)
                .HasForeignKey(g => g.SectionID)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== StudentGrades Relations =====
            modelBuilder.Entity<StudentGrades>()
                .HasOne(sg => sg.Enrollment)
                .WithMany(e => e.StudentGrades)
                .HasForeignKey(sg => sg.EnrollmentID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentGrades>()
                .HasOne(sg => sg.GradeItem)
                .WithMany(g => g.StudentGrades)
                .HasForeignKey(sg => sg.GradeItemID)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== Attendance Relations =====
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Section)
                .WithMany()
                .HasForeignKey(a => a.SectionID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}