using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class StudentListPage : ContentPage
    {
        private readonly IStudentService _studentService;
        private List<Student> _allStudents = new();

        public StudentListPage()
        {
            InitializeComponent();
            _studentService = MauiProgram.Services.GetService<IStudentService>() ?? throw new Exception("StudentService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStudents();
        }

        private async Task LoadStudents()
        {
            try
            {
                _allStudents = await _studentService.GetAllStudentsAsync();
                StudentsCollectionView.ItemsSource = _allStudents;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            var searchTerm = e.NewTextValue ?? "";
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                StudentsCollectionView.ItemsSource = _allStudents;
            }
            else
            {
                var filtered = _allStudents
                    .Where(s => s.StudentCode.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               s.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               s.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                StudentsCollectionView.ItemsSource = filtered;
            }
        }

        private async void OnAddStudentClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new StudentFormPage());
        }

        private async void OnEditStudentClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int studentId)
            {
                var student = _allStudents.FirstOrDefault(s => s.StudentID == studentId);
                if (student != null)
                {
                    // Mở StudentFormPage ở chế độ Edit
                    await Navigation.PushAsync(new StudentFormPage()); 
                }
            }
        }

        private async void OnDeleteStudentClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int studentId)
            {
                bool confirm = await DisplayAlert("Xác nhận", "Bạn chắc chắn muốn xóa?", "Có", "Không");
                if (confirm)
                {
                    var success = await _studentService.DeleteStudentAsync(studentId);
                    if (success)
                    {
                        await DisplayAlert("Thành công", "Xóa sinh viên thành công", "OK");
                        await LoadStudents();
                    }
                    else
                    {
                        await DisplayAlert("Lỗi", "Xóa sinh viên thất bại", "OK");
                    }
                }
            }
        }
    }
}