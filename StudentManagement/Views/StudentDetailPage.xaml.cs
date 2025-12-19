using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class StudentDetailPage : ContentPage
    {
        private readonly IStudentService _studentService;
        private Student? _currentStudent;
        private readonly int _studentId;

        // Constructor nhận int (studentId)
        public StudentDetailPage(int studentId)
        {
            InitializeComponent();
            _studentService = MauiProgram.Services.GetService<IStudentService>() ?? throw new Exception("StudentService not found");
            _studentId = studentId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStudentDetails();
        }

        private async Task LoadStudentDetails()
        {
            try
            {
                _currentStudent = await _studentService.GetStudentByIdAsync(_studentId);

                if (_currentStudent != null)
                {
                    // Hiển thị thông tin sinh viên lên UI
                    StudentCodeLabel.Text = _currentStudent.StudentCode;
                    FullNameLabel.Text = _currentStudent.FullName;
                    EmailLabel.Text = _currentStudent.Email ?? "N/A";
                    PhoneLabel.Text = _currentStudent.Phone ?? "N/A";
                    ClassLabel.Text = _currentStudent.Class?.ClassName ?? "N/A";
                    EnrollmentYearLabel.Text = _currentStudent.EnrollmentYear?.ToString() ?? "N/A";
                }
                else
                {
                    await DisplayAlert("Lỗi", "Không tìm thấy sinh viên", "OK");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnEditClicked(object? sender, EventArgs e)
        {
            if (_currentStudent != null)
            {
                await Navigation.PushAsync(new StudentFormPage(_currentStudent.StudentID));
            }
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            if (_currentStudent == null) return;

            bool confirm = await DisplayAlert("Xác nhận",
                $"Bạn chắc chắn muốn xóa sinh viên {_currentStudent.FullName}?",
                "Xóa", "Hủy");

            if (confirm)
            {
                var success = await _studentService.DeleteStudentAsync(_currentStudent.StudentID);
                if (success)
                {
                    await DisplayAlert("Thành công", "Đã xóa sinh viên", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Lỗi", "Xóa sinh viên thất bại", "OK");
                }
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}