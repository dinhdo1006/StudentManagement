using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class ClassDetailPage : ContentPage
    {
        private readonly IClassService _classService;
        private readonly IStudentService _studentService;
        private Class? _currentClass;
        private readonly int _classId;

        public ClassDetailPage(int classId)
        {
            InitializeComponent();
            _classService = MauiProgram.Services.GetService<IClassService>() ?? throw new Exception("ClassService not found");
            _studentService = MauiProgram.Services.GetService<IStudentService>() ?? throw new Exception("StudentService not found");
            _classId = classId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClassDetails();
        }

        private async Task LoadClassDetails()
        {
            try
            {
                _currentClass = await _classService.GetClassByIdAsync(_classId);

                if (_currentClass != null)
                {
                    // Hiển thị thông tin lớp
                    ClassCodeLabel.Text = _currentClass.ClassCode;
                    ClassNameLabel.Text = _currentClass.ClassName;
                    DepartmentLabel.Text = _currentClass.Department?.DepartmentName ?? "N/A";
                    AcademicYearLabel.Text = _currentClass.AcademicYear ?? "N/A";

                    // Lấy danh sách sinh viên trong lớp
                    var students = await _studentService.GetStudentsByClassAsync(_classId);
                    StudentsCollectionView.ItemsSource = students;

                    StudentCountLabel.Text = _currentClass.MaxStudents > 0
                        ? $"{students.Count} / {_currentClass.MaxStudents}"
                        : $"{students.Count} sinh viên";
                }
                else
                {
                    await DisplayAlert("Lỗi", "Không tìm thấy lớp học", "OK");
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
            if (_currentClass != null)
            {
                await Navigation.PushAsync(new ClassFormPage(_currentClass.ClassID));
            }
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            if (_currentClass == null) return;

            bool confirm = await DisplayAlert("Xác nhận",
                $"Bạn chắc chắn muốn xóa lớp {_currentClass.ClassName}?",
                "Xóa", "Hủy");

            if (confirm)
            {
                var success = await _classService.DeleteClassAsync(_currentClass.ClassID);
                if (success)
                {
                    await DisplayAlert("Thành công", "Đã xóa lớp", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Lỗi", "Xóa lớp thất bại", "OK");
                }
            }
        }
    }
}