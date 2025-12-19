using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Views;

namespace StudentManagement.ViewModels;

public partial class StudentDetailViewModel : ObservableObject
{
    private readonly StudentService _studentService;

    [ObservableProperty] private Student? student;
    [ObservableProperty] private bool isBusy;

    public StudentDetailViewModel(StudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task LoadStudentAsync(int studentId)
    {
        IsBusy = true;
        try
        {
            Student = await _studentService.GetStudentByIdAsync(studentId);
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
    private async Task EditAsync()
    {
        if (Student != null)
        {
            await Application.Current.MainPage.Navigation.PushAsync(
                new StudentFormPage(Student.StudentID));
        }
    }

    [RelayCommand]
    private async Task BackAsync()
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }
}