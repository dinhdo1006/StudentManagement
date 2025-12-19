using StudentManagement.Views;
using StudentManagement.ViewModels;
using StudentManagement.Data;
using StudentManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace StudentManagement;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        InitializeDatabaseAsync();

        var loginPage = new LoginPage();
        var loginViewModel = MauiProgram.Services.GetService<LoginViewModel>();
        if (loginViewModel != null)
        {
            loginPage.BindingContext = loginViewModel;
        }

        MainPage = new NavigationPage(loginPage);
    }

    private async void InitializeDatabaseAsync()
    {
        try
        {
            var dbContext = MauiProgram.Services.GetService<AppDbContext>();
            if (dbContext != null)
            {
                // ✅ CHỈ TẠO DATABASE NẾU CHƯA TỒN TẠI
                // Không xóa database cũ nữa!
                var created = await dbContext.Database.EnsureCreatedAsync();

                // CHỈ SEED DATA NẾU DATABASE MỚI TẠO
                if (created)
                {
                    await SeedDataAsync(dbContext);
                }
            }
        }
        catch (Exception ex)
        {
            if (MainPage != null)
            {
                await MainPage.DisplayAlert("Database Error", $"Error: {ex.Message}", "OK");
            }
        }
    }

    private static async Task SeedDataAsync(AppDbContext context)
    {
        // 1. Create Department
        var department = new Department
        {
            DepartmentCode = "IT",
            DepartmentName = "Information Technology",
            Description = "Faculty of Information Technology",
            HeadOfDepartment = "Prof. Nguyen Van A"
        };
        context.Departments.Add(department);
        await context.SaveChangesAsync();

        // 2. Create Roles
        var adminRole = new Role { RoleName = "Admin", Description = "System Administrator" };
        var lecturerRole = new Role { RoleName = "Lecturer", Description = "Lecturer" };
        var studentRole = new Role { RoleName = "Student", Description = "Student" };
        var staffRole = new Role { RoleName = "Staff", Description = "Staff" };

        context.Roles.AddRange(adminRole, lecturerRole, studentRole, staffRole);
        await context.SaveChangesAsync();

        // 3. Create Lecturer
        var lecturer = new Lecturer
        {
            LecturerCode = "GV001",
            FirstName = "Minh",
            LastName = "Nguyen Van",
            Degree = "PhD",
            Email = "nguyenvanminh@university.edu",
            Phone = "0901234567",
            DateOfBirth = new DateTime(1985, 5, 15),
            Gender = "Male",
            DepartmentID = department.DepartmentID,
            IsActive = true
        };
        context.Lecturers.Add(lecturer);
        await context.SaveChangesAsync();

        // 4. Create Classes
        var class1 = new Class
        {
            ClassCode = "IT-K20",
            ClassName = "Information Technology K20",
            AcademicYear = "2020-2024",
            StartYear = 2020,
            EndYear = 2024,
            AdvisorLecturerID = lecturer.LecturerID,
            DepartmentID = department.DepartmentID
        };

        var class2 = new Class
        {
            ClassCode = "IT-K21",
            ClassName = "Information Technology K21",
            AcademicYear = "2021-2025",
            StartYear = 2021,
            EndYear = 2025,
            AdvisorLecturerID = lecturer.LecturerID,
            DepartmentID = department.DepartmentID
        };

        var class3 = new Class
        {
            ClassCode = "IT-K22",
            ClassName = "Information Technology K22",
            AcademicYear = "2022-2026",
            StartYear = 2022,
            EndYear = 2026,
            AdvisorLecturerID = lecturer.LecturerID,
            DepartmentID = department.DepartmentID
        };

        context.Classes.AddRange(class1, class2, class3);
        await context.SaveChangesAsync();

        // 5. Create 30 Students (10 per class)
        var studentNames = new[]
        {
            "An", "Binh", "Chi", "Dung", "Em", "Phong", "Giang", "Hai", "Hoa", "Khoa",
            "Long", "Mai", "Nam", "Oanh", "Phuc", "Quyen", "Son", "Thao", "Tuan", "Uyen",
            "Viet", "Xuan", "Yen", "Dat", "Hang", "Kien", "Linh", "Minh", "Nga", "Phuong"
        };

        for (int i = 0; i < 30; i++)
        {
            var classId = i < 10 ? class1.ClassID : (i < 20 ? class2.ClassID : class3.ClassID);
            var yearPrefix = i < 10 ? "20" : (i < 20 ? "21" : "22");

            var student = new Student
            {
                StudentCode = $"{yearPrefix}{(i % 10 + 1):D3}",
                FirstName = studentNames[i],
                LastName = "Nguyen",
                DateOfBirth = new DateTime(2002 + (i / 10), (i % 12) + 1, (i % 28) + 1),
                Gender = i % 2 == 0 ? "Male" : "Female",
                Email = $"{studentNames[i].ToLower()}@student.edu",
                Phone = $"09123456{i:D2}",
                Address = "Hanoi, Vietnam",
                EnrollmentYear = 2020 + (i / 10),
                Status = "Active",
                ClassID = classId
            };
            context.Students.Add(student);
        }
        await context.SaveChangesAsync();

        // 6. Create Users
        var passwordHash = HashPassword("123456");

        // Admin
        var adminUser = new User
        {
            Username = "admin",
            PasswordHash = passwordHash,
            RoleID = adminRole.RoleID,
            IsActive = true
        };
        context.Users.Add(adminUser);

        // Staff
        var staffUser = new User
        {
            Username = "staff01",
            PasswordHash = passwordHash,
            RoleID = staffRole.RoleID,
            IsActive = true
        };
        context.Users.Add(staffUser);

        // Lecturer
        var lecturerUser = new User
        {
            Username = "gv001",
            PasswordHash = passwordHash,
            RoleID = lecturerRole.RoleID,
            LecturerID = lecturer.LecturerID,
            IsActive = true
        };
        context.Users.Add(lecturerUser);

        // Some student users
        var students = await context.Students.Take(5).ToListAsync();
        foreach (var student in students)
        {
            var studentUser = new User
            {
                Username = student.StudentCode,
                PasswordHash = passwordHash,
                RoleID = studentRole.RoleID,
                StudentID = student.StudentID,
                IsActive = true
            };
            context.Users.Add(studentUser);
        }

        await context.SaveChangesAsync();
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}