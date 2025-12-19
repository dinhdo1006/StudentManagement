using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StudentManagement.Data;
using StudentManagement.Services;
using StudentManagement.ViewModels;
using StudentManagement.Views;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using System.IO;


namespace StudentManagement;

public static class MauiProgram
{
    public static IServiceProvider Services { get; private set; } = null!;

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Load configuration
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "student.db");

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}")
        );


        // Register Authentication Service
        builder.Services.AddSingleton<AuthenticationService>();

        // Register All Services - Business Logic
        builder.Services.AddScoped<IStudentService, StudentService>();
        builder.Services.AddScoped<IClassService, ClassService>();
        builder.Services.AddScoped<IDepartmentService, DepartmentService>();
        builder.Services.AddScoped<ISubjectService, SubjectService>();
        builder.Services.AddScoped<IGradeService, GradeService>();
        builder.Services.AddScoped<IReportService, ReportService>();

        // Register ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<StudentListViewModel>();
        builder.Services.AddTransient<StudentFormViewModel>();
        builder.Services.AddTransient<StudentDetailViewModel>();

        // Register Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<StudentListPage>();
        builder.Services.AddTransient<StudentFormPage>();
        builder.Services.AddTransient<StudentDetailPage>();
        builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
        builder.Services.AddScoped<ISectionService, SectionService>();
        builder.Services.AddScoped<ISubjectService, SubjectService>();
        var app = builder.Build();
        Services = app.Services;

        return app;
    }
}