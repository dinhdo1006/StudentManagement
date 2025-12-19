using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services;
using System.Collections.ObjectModel;
using System.Net;
using Windows.Networking;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace StudentManagement.ViewModels;

public partial class StudentFormViewModel : ObservableObject
{
    private readonly AppDbContext _context;
    private readonly StudentService _studentService;

    [ObservableProperty] private int? studentId;
    [ObservableProperty] private string studentCode = string.Empty;
    [ObservableProperty] private string firstName = string.Empty;
    [ObservableProperty] private string lastName = string.Empty;
    [ObservableProperty] private DateTime? dateOfBirth = DateTime.Now.AddYears(-20);
    [ObservableProperty] private string selectedGender = "Male";
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string phone = string.Empty;
    [ObservableProperty] private string address = string.Empty;
    [ObservableProperty] private int? enrollmentYear = DateTime.Now.Year;
    [ObservableProperty] private string selectedStatus = "Active";
    [ObservableProperty] private int? selectedClassId;
    [ObservableProperty] private ObservableCollection<Class> classes = new();
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string pageTitle = "Add Student";

    public List<string> Genders { get; } = new() { "Male", "Female", "Other" };
    public List<string> Statuses { get; } = new() { "Active", "Graduated", "Suspended", "Dropped" };

    public StudentFormViewModel(AppDbContext context, StudentService studentService)
    {
        _context = context;
        _studentService = studentService;
        LoadClassesAsync();
    }

    public async Task LoadStudentAsync(int id)
    {
        StudentId = id;
        PageTitle = "Edit Student";

        var student = await _studentService.GetStudentByIdAsync(id);
        if (student != null)
        {
            StudentCode = student.StudentCode;
            FirstName = student.FirstName;
            LastName = student.LastName;
            DateOfBirth = student.DateOfBirth;
            SelectedGender = student.Gender ?? "Male";
            Email = student.Email;
            Phone = student.Phone ?? string.Empty;
            Address = student.Address ?? string.Empty;
            EnrollmentYear = student.EnrollmentYear;
            SelectedStatus = student.Status;
            SelectedClassId = student.ClassID;
        }
    }

    private async void LoadClassesAsync()
    {
        var classList = await _context.Classes
            .Include(c => c.Department)
            .OrderBy(c => c.ClassName)
            .ToListAsync();
        Classes = new ObservableCollection<Class>(classList);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!ValidateInput())
            return;

        IsBusy = true;
        try
        {
            var student = StudentId.HasValue
                ? await _context.Students.FindAsync(StudentId.Value)
                : new Student();

            if (student == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Student not found", "OK");
                return;
            }

            student.StudentCode = StudentCode;
            student.FirstName = FirstName;
            student.LastName = LastName;
            student.DateOfBirth = DateOfBirth;
            student.Gender = SelectedGender;
            student.Email = Email;
            student.Phone = Phone;
            student.Address = Address;
            student.EnrollmentYear = EnrollmentYear;
            student.Status = SelectedStatus;
            student.ClassID = SelectedClassId;

            if (!StudentId.HasValue)
            {
                _context.Students.Add(student);
            }
            else
            {
                student.UpdatedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            await Application.Current.MainPage.DisplayAlert("Success", "Student saved successfully", "OK");
            await Application.Current.MainPage.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(StudentCode))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Student code is required", "OK");
            return false;
        }
        if (string.IsNullOrWhiteSpace(FirstName))
        {
            Application.Current.MainPage.DisplayAlert("Error", "First name is required", "OK");
            return false;
        }
        if (string.IsNullOrWhiteSpace(LastName))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Last name is required", "OK");
            return false;
        }
        if (string.IsNullOrWhiteSpace(Email))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Email is required", "OK");
            return false;
        }
        return true;
    }
}