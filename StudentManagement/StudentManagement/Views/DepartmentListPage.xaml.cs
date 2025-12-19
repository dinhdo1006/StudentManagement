using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class DepartmentListPage : ContentPage
    {
        private readonly IDepartmentService _departmentService;
        private List<Department> _allDepartments = new();

        public DepartmentListPage()
        {
            InitializeComponent();
            _departmentService = MauiProgram.Services.GetService<IDepartmentService>() ?? throw new Exception("DepartmentService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDepartments();
        }

        private async Task LoadDepartments()
        {
            try
            {
                _allDepartments = await _departmentService.GetAllDepartmentsAsync();
                DepartmentsCollectionView.ItemsSource = _allDepartments;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnAddDepartmentClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new DepartmentFormPage());
        }

        private async void OnEditDepartmentClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int departmentId)
            {
                await Navigation.PushAsync(new DepartmentFormPage(departmentId));
            }
        }

        private async void OnDeleteDepartmentClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int departmentId)
            {
                var department = _allDepartments.FirstOrDefault(d => d.DepartmentID == departmentId);
                if (department != null)
                {
                    bool confirm = await DisplayAlert("Xác nhận",
                        $"Bạn chắc chắn muốn xóa khoa {department.DepartmentName}?",
                        "Có", "Không");

                    if (confirm)
                    {
                        var success = await _departmentService.DeleteDepartmentAsync(departmentId);
                        if (success)
                        {
                            await DisplayAlert("Thành công", "Xóa khoa thành công", "OK");
                            await LoadDepartments();
                        }
                        else
                        {
                            await DisplayAlert("Lỗi", "Xóa khoa thất bại", "OK");
                        }
                    }
                }
            }
        }
    }
}