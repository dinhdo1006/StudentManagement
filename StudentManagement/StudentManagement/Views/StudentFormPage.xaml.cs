using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class StudentFormPage : ContentPage
    {
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private List<Class> _classes = new();
        private Student? _currentStudent;
        private bool _isEditMode;

        // Constructor mặc định (cho Add mode)
        public StudentFormPage()
        {
            InitializeComponent();
            _studentService = MauiProgram.Services.GetService<IStudentService>() ?? throw new Exception("StudentService not found");
            _classService = MauiProgram.Services.GetService<IClassService>() ?? throw new Exception("ClassService not found");
            _isEditMode = false;
        }

        // Constructor cho Edit mode - NHẬN INT (studentId)
        public StudentFormPage(int studentId) : this()
        {
            _isEditMode = true;
            LoadStudentData(studentId);
        }

        // Constructor nhận Student object
        public StudentFormPage(Student student) : this()
        {
            _isEditMode = true;
            _currentStudent = student;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClasses();

            if (_isEditMode && _currentStudent != null)
            {
                LoadStudentToForm();
            }
        }

        private async void LoadStudentData(int studentId)
        {
            try
            {
                _currentStudent = await _studentService.GetStudentByIdAsync(studentId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải thông tin sinh viên: {ex.Message}", "OK");
            }
        }

        private void LoadStudentToForm()
        {
            if (_currentStudent == null) return;

            StudentCodeEntry.Text = _currentStudent.StudentCode;
            FirstNameEntry.Text = _currentStudent.FirstName;
            LastNameEntry.Text = _currentStudent.LastName;
            EmailEntry.Text = _currentStudent.Email ?? "";
            PhoneEntry.Text = _currentStudent.Phone ?? "";
            EnrollmentYearEntry.Text = _currentStudent.EnrollmentYear?.ToString() ?? "";

            // Set selected class
            if (_currentStudent.ClassID.HasValue && _classes.Count > 0)
            {
                var selectedClass = _classes.FirstOrDefault(c => c.ClassID == _currentStudent.ClassID.Value);
                if (selectedClass != null)
                {
                    ClassPicker.SelectedIndex = _classes.IndexOf(selectedClass);
                }
            }
        }

        private async Task LoadClasses()
        {
            try
            {
                _classes = await _classService.GetAllClassesAsync();
                ClassPicker.ItemsSource = _classes.Select(c => c.ClassName).ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StudentCodeEntry.Text) ||
                string.IsNullOrWhiteSpace(FirstNameEntry.Text) ||
                string.IsNullOrWhiteSpace(LastNameEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng điền đầy đủ thông tin bắt buộc", "OK");
                return;
            }

            bool success;

            if (_isEditMode && _currentStudent != null)
            {
                // Update mode
                _currentStudent.StudentCode = StudentCodeEntry.Text;
                _currentStudent.FirstName = FirstNameEntry.Text;
                _currentStudent.LastName = LastNameEntry.Text;
                _currentStudent.Email = EmailEntry.Text ?? "";
                _currentStudent.Phone = PhoneEntry.Text;
                _currentStudent.ClassID = ClassPicker.SelectedIndex >= 0 ? _classes[ClassPicker.SelectedIndex].ClassID : null;
                _currentStudent.EnrollmentYear = int.TryParse(EnrollmentYearEntry.Text, out int year) ? year : null;

                success = await _studentService.UpdateStudentAsync(_currentStudent);
            }
            else
            {
                // Add mode
                var student = new Student
                {
                    StudentCode = StudentCodeEntry.Text,
                    FirstName = FirstNameEntry.Text,
                    LastName = LastNameEntry.Text,
                    Email = EmailEntry.Text ?? "",
                    Phone = PhoneEntry.Text,
                    ClassID = ClassPicker.SelectedIndex >= 0 ? _classes[ClassPicker.SelectedIndex].ClassID : null,
                    EnrollmentYear = int.TryParse(EnrollmentYearEntry.Text, out int year) ? year : null
                };

                success = await _studentService.AddStudentAsync(student);
            }

            if (success)
            {
                await DisplayAlert("Thành công",
                    _isEditMode ? "Cập nhật sinh viên thành công" : "Thêm sinh viên thành công",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    _isEditMode ? "Cập nhật sinh viên thất bại" : "Thêm sinh viên thất bại",
                    "OK");
            }
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}