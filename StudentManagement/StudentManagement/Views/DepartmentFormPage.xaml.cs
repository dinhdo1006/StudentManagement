using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class DepartmentFormPage : ContentPage
    {
        private readonly IDepartmentService _departmentService;
        private Department? _currentDepartment;
        private bool _isEditMode;

        // Constructor cho Add mode
        public DepartmentFormPage()
        {
            InitializeComponent();
            _departmentService = MauiProgram.Services.GetService<IDepartmentService>() ?? throw new Exception("DepartmentService not found");
            _isEditMode = false;
            Title = "➕ Thêm Khoa mới";
        }

        // Constructor cho Edit mode
        public DepartmentFormPage(int departmentId) : this()
        {
            _isEditMode = true;
            Title = "✏️ Chỉnh sửa Khoa";
            LoadDepartmentData(departmentId);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_isEditMode && _currentDepartment != null)
            {
                LoadDepartmentToForm();
            }
        }

        private async void LoadDepartmentData(int departmentId)
        {
            try
            {
                _currentDepartment = await _departmentService.GetDepartmentByIdAsync(departmentId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải thông tin khoa: {ex.Message}", "OK");
            }
        }

        private void LoadDepartmentToForm()
        {
            if (_currentDepartment == null) return;

            DepartmentCodeEntry.Text = _currentDepartment.DepartmentCode;
            DepartmentNameEntry.Text = _currentDepartment.DepartmentName;
            DescriptionEditor.Text = _currentDepartment.Description ?? "";
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DepartmentCodeEntry.Text) ||
                string.IsNullOrWhiteSpace(DepartmentNameEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng điền đầy đủ thông tin bắt buộc", "OK");
                return;
            }

            bool success;

            if (_isEditMode && _currentDepartment != null)
            {
                // Update mode
                _currentDepartment.DepartmentCode = DepartmentCodeEntry.Text;
                _currentDepartment.DepartmentName = DepartmentNameEntry.Text;
                _currentDepartment.Description = DescriptionEditor.Text;

                success = await _departmentService.UpdateDepartmentAsync(_currentDepartment);
            }
            else
            {
                // Add mode
                var department = new Department
                {
                    DepartmentCode = DepartmentCodeEntry.Text,
                    DepartmentName = DepartmentNameEntry.Text,
                    Description = DescriptionEditor.Text
                };

                success = await _departmentService.AddDepartmentAsync(department);
            }

            if (success)
            {
                await DisplayAlert("Thành công",
                    _isEditMode ? "Cập nhật khoa thành công" : "Thêm khoa thành công",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    _isEditMode ? "Cập nhật khoa thất bại" : "Thêm khoa thất bại",
                    "OK");
            }
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}