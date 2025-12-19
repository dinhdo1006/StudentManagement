using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentManagement.Services;
using StudentManagement.Models;
using StudentManagement.Views;

namespace StudentManagement.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly AuthenticationService _authService;

    [ObservableProperty] private User? currentUser;
    [ObservableProperty] private string welcomeMessage = string.Empty;
    [ObservableProperty] private bool isAdmin;
    [ObservableProperty] private bool isLecturer;
    [ObservableProperty] private bool isStudent;
    [ObservableProperty] private bool isStaff;

    public MainViewModel(AuthenticationService authService)
    {
        _authService = authService;
        LoadUserInfo();
    }

    private void LoadUserInfo()
    {
        CurrentUser = _authService.CurrentUser;
        if (CurrentUser != null)
        {
            var name = CurrentUser.Student?.FullName ??
                      CurrentUser.Lecturer?.FullName ??
                      CurrentUser.Username;
            WelcomeMessage = $"Xin chào, {name}!";
            IsAdmin = _authService.HasRole("Admin");
            IsLecturer = _authService.HasRole("Lecturer");
            IsStudent = _authService.HasRole("Student");
            IsStaff = _authService.HasRole("Staff");
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Đăng xuất", "Bạn có chắc muốn đăng xuất?", "Có", "Không");
        if (confirm)
        {
            _authService.Logout();
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }

    [RelayCommand]
    private async Task NavigateToStudentsAsync()
    {
        await Application.Current.MainPage.Navigation.PushAsync(new StudentListPage());
    }
}