using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class SectionListPage : ContentPage
    {
        private readonly ISectionService _sectionService;
        private readonly IEnrollmentService _enrollmentService;

        public SectionListPage()
        {
            InitializeComponent();
            _sectionService = MauiProgram.Services.GetService<ISectionService>()
                ?? throw new Exception("SectionService not found");
            _enrollmentService = MauiProgram.Services.GetService<IEnrollmentService>()
                ?? throw new Exception("EnrollmentService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadSections();
        }

        private async Task LoadSections()
        {
            try
            {
                var sections = await _sectionService.GetAllSectionsAsync();

                var sectionViewModels = new List<SectionViewModel>();

                foreach (var section in sections)
                {
                    var enrolledCount = await _enrollmentService.GetEnrolledStudentCountAsync(section.SectionID);

                    sectionViewModels.Add(new SectionViewModel
                    {
                        SectionID = section.SectionID,
                        SectionCode = section.SectionCode,
                        Subject = section.Subject ?? new Subject(),
                        LecturerName = section.Lecturer != null
                            ? $"{section.Lecturer.FirstName} {section.Lecturer.LastName}"
                            : "Chưa có",
                        Semester = section.Semester,
                        Year = section.Year,
                        MaxStudents = section.MaxStudents,
                        EnrolledCount = enrolledCount
                    });
                }

                SectionsCollectionView.ItemsSource = sectionViewModels;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách: {ex.Message}", "OK");
            }
        }

        private async void OnAddSectionClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SectionFormPage());
        }

        private async void OnEditSectionClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int sectionId)
            {
                await Navigation.PushAsync(new SectionFormPage(sectionId));
            }
        }

        private async void OnDeleteSectionClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int sectionId)
            {
                bool confirm = await DisplayAlert("Xác nhận",
                    "Bạn chắc chắn muốn xóa lớp học phần này?", "Có", "Không");

                if (!confirm) return;

                bool success = await _sectionService.DeleteSectionAsync(sectionId);

                if (success)
                {
                    await DisplayAlert("Thành công", "Xóa lớp học phần thành công", "OK");
                    await LoadSections();
                }
                else
                {
                    await DisplayAlert("Lỗi", "Không thể xóa lớp học phần này", "OK");
                }
            }
        }

        private class SectionViewModel
        {
            public int SectionID { get; set; }
            public string SectionCode { get; set; } = string.Empty;
            public Subject Subject { get; set; } = new();
            public string LecturerName { get; set; } = string.Empty;
            public int Semester { get; set; }
            public int Year { get; set; }
            public int MaxStudents { get; set; }
            public int EnrolledCount { get; set; }
        }
    }
}