using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class SubjectListPage : ContentPage
    {
        private readonly ISubjectService _subjectService;
        private List<Subject> _allSubjects = new();

        public SubjectListPage()
        {
            InitializeComponent();
            _subjectService = MauiProgram.Services.GetService<ISubjectService>() ?? throw new Exception("SubjectService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadSubjects();
        }

        private async Task LoadSubjects()
        {
            try
            {
                _allSubjects = await _subjectService.GetAllSubjectsAsync();
                SubjectsCollectionView.ItemsSource = _allSubjects;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnAddSubjectClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new SubjectFormPage());
        }

        private async void OnEditSubjectClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int subjectId)
            {
                await Navigation.PushAsync(new SubjectFormPage(subjectId));
            }
        }

        private async void OnDeleteSubjectClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int subjectId)
            {
                var subject = _allSubjects.FirstOrDefault(s => s.SubjectID == subjectId);
                if (subject != null)
                {
                    bool confirm = await DisplayAlert("Xác nhận",
                        $"Bạn chắc chắn muốn xóa môn {subject.SubjectName}?",
                        "Có", "Không");

                    if (confirm)
                    {
                        var success = await _subjectService.DeleteSubjectAsync(subjectId);
                        if (success)
                        {
                            await DisplayAlert("Thành công", "Xóa môn học thành công", "OK");
                            await LoadSubjects();
                        }
                        else
                        {
                            await DisplayAlert("Lỗi", "Xóa môn học thất bại", "OK");
                        }
                    }
                }
            }
        }
    }
}