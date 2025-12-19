using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Views;

namespace StudentManagement.ViewModels;

public partial class StudentListViewModel : ObservableObject
{
    private readonly IStudentService _studentService;

    [ObservableProperty] private ObservableCollection<Student> students = [];
    [ObservableProperty] private ObservableCollection<Student> filteredStudents = [];
    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isRefreshing;
    [ObservableProperty] private Student? selectedStudent;
    [ObservableProperty] private int totalStudents;

    public StudentListViewModel(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task InitializeAsync() => await LoadStudentsAsync();

    [RelayCommand]
    private async Task LoadStudentsAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var studentList = await _studentService.GetAllStudentsAsync();
            Students = new ObservableCollection<Student>(studentList);
            FilteredStudents = new ObservableCollection<Student>(studentList);
            TotalStudents = studentList.Count;
        }
        catch (Exception ex)
        {
            if (Application.Current?.MainPage != null)
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task SearchStudentsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            FilteredStudents = new ObservableCollection<Student>(Students);
        else
        {
            var results = await _studentService.SearchStudentsAsync(SearchText);
            FilteredStudents = new ObservableCollection<Student>(results);
        }
    }

    [RelayCommand]
    private async Task StudentSelectedAsync(Student? student)
    {
        if (student == null || Application.Current?.MainPage == null) return;

        // ✅ SỬA: Truyền int (studentId) thay vì Student object
        await Application.Current.MainPage.Navigation.PushAsync(
            new StudentDetailPage(student.StudentID));
        SelectedStudent = null;
    }

    [RelayCommand]
    private async Task AddStudentAsync()
    {
        if (Application.Current?.MainPage == null) return;
        await Application.Current.MainPage.Navigation.PushAsync(new StudentFormPage());
    }

    [RelayCommand]
    private async Task EditStudentAsync(Student? student)
    {
        if (student == null || Application.Current?.MainPage == null) return;

        // ✅ ĐÃ ĐÚNG: Truyền int (studentId)
        await Application.Current.MainPage.Navigation.PushAsync(
            new StudentFormPage(student.StudentID));
    }

    [RelayCommand]
    private async Task DeleteStudentAsync(Student? student)
    {
        if (student == null || Application.Current?.MainPage == null) return;

        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Xác nhận", $"Xóa sinh viên {student.FullName}?", "Xóa", "Hủy");

        if (confirm)
        {
            var success = await _studentService.DeleteStudentAsync(student.StudentID);
            if (success)
            {
                await LoadStudentsAsync();
                await Application.Current.MainPage.DisplayAlert("Thành công", "Đã xóa sinh viên", "OK");
            }
        }
    }

    partial void OnSearchTextChanged(string value) => _ = SearchStudentsAsync();
}