using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class ClassFormPage : ContentPage
    {
        private readonly IClassService _classService;
        private readonly IDepartmentService _departmentService;
        private List<Department> _departments = new();
        private Class? _currentClass;
        private bool _isEditMode;

        public ClassFormPage()
        {
            InitializeComponent();
            _classService = MauiProgram.Services.GetService<IClassService>() ?? throw new Exception("ClassService not found");
            _departmentService = MauiProgram.Services.GetService<IDepartmentService>() ?? throw new Exception("DepartmentService not found");
            _isEditMode = false;
            Title = "➕ Thêm Lớp học mới";
        }

        public ClassFormPage(int classId) : this()
        {
            _isEditMode = true;
            Title = "✏️ Chỉnh sửa Lớp học";
            LoadClassData(classId);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDepartments();

            if (_isEditMode && _currentClass != null)
            {
                LoadClassToForm();
            }
        }

        private async Task LoadDepartments()
        {
            try
            {
                _departments = await _departmentService.GetAllDepartmentsAsync();
                DepartmentPicker.ItemsSource = _departments.Select(d => d.DepartmentName).ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void LoadClassData(int classId)
        {
            try
            {
                _currentClass = await _classService.GetClassByIdAsync(classId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải thông tin lớp: {ex.Message}", "OK");
            }
        }

        private void LoadClassToForm()
        {
            if (_currentClass == null) return;

            ClassCodeEntry.Text = _currentClass.ClassCode;
            ClassNameEntry.Text = _currentClass.ClassName;
            AcademicYearEntry.Text = _currentClass.AcademicYear ?? "";
            MaxStudentsEntry.Text = _currentClass.MaxStudents > 0 ? _currentClass.MaxStudents.ToString() : "";

            if (_departments.Count > 0)
            {
                var selectedDept = _departments.FirstOrDefault(d => d.DepartmentID == _currentClass.DepartmentID);
                if (selectedDept != null)
                {
                    DepartmentPicker.SelectedIndex = _departments.IndexOf(selectedDept);
                }
            }
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClassCodeEntry.Text) ||
                string.IsNullOrWhiteSpace(ClassNameEntry.Text) ||
                DepartmentPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Lỗi", "Vui lòng điền đầy đủ thông tin bắt buộc", "OK");
                return;
            }

            bool success;

            if (_isEditMode && _currentClass != null)
            {
                _currentClass.ClassCode = ClassCodeEntry.Text;
                _currentClass.ClassName = ClassNameEntry.Text;
                _currentClass.DepartmentID = _departments[DepartmentPicker.SelectedIndex].DepartmentID;
                _currentClass.AcademicYear = AcademicYearEntry.Text;
                _currentClass.MaxStudents = int.TryParse(MaxStudentsEntry.Text, out int max) ? max : 30;

                success = await _classService.UpdateClassAsync(_currentClass);
            }
            else
            {
                var newClass = new Class
                {
                    ClassCode = ClassCodeEntry.Text,
                    ClassName = ClassNameEntry.Text,
                    DepartmentID = _departments[DepartmentPicker.SelectedIndex].DepartmentID,
                    AcademicYear = AcademicYearEntry.Text,
                    MaxStudents = int.TryParse(MaxStudentsEntry.Text, out int max) ? max : 30
                };

                success = await _classService.AddClassAsync(newClass);
            }

            if (success)
            {
                await DisplayAlert("Thành công",
                    _isEditMode ? "Cập nhật lớp thành công" : "Thêm lớp thành công",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    _isEditMode ? "Cập nhật lớp thất bại" : "Thêm lớp thất bại",
                    "OK");
            }
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}