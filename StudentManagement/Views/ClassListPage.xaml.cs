using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class ClassListPage : ContentPage
    {
        private readonly IClassService _classService;
        private List<Class> _allClasses;

        public ClassListPage()
        {
            InitializeComponent();
            _classService = MauiProgram.Services.GetService<IClassService>();
            _allClasses = new List<Class>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClasses();
        }

        private async Task LoadClasses()
        {
            try
            {
                _allClasses = await _classService.GetAllClassesAsync();
                ClassesCollectionView.ItemsSource = _allClasses;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        // ✅ ĐÃ SỬA: Kết nối với ClassFormPage để thêm lớp mới
        private async void OnAddClassClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClassFormPage());
        }

        // ✅ ĐÃ SỬA: Kết nối với ClassFormPage để chỉnh sửa lớp
        private async void OnEditClassClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int classId)
            {
                await Navigation.PushAsync(new ClassFormPage(classId));
            }
        }

        private async void OnDeleteClassClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int classId)
            {
                bool confirm = await DisplayAlert("Xác nhận", "Bạn chắc chắn muốn xóa lớp này?", "Có", "Không");
                if (confirm)
                {
                    bool success = await _classService.DeleteClassAsync(classId);
                    if (success)
                    {
                        await DisplayAlert("Thành công", "Xóa lớp thành công", "OK");
                        await LoadClasses();
                    }
                    else
                    {
                        await DisplayAlert("Lỗi", "Không thể xóa lớp này. Có thể lớp đang có sinh viên.", "OK");
                    }
                }
            }
        }
    }
}