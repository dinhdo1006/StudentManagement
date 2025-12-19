using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class SubjectFormPage : ContentPage
    {
        private readonly ISubjectService _subjectService;
        private Subject? _currentSubject;
        private bool _isEditMode;

        // Constructor cho Add mode
        public SubjectFormPage()
        {
            InitializeComponent();
            _subjectService = MauiProgram.Services.GetService<ISubjectService>() ?? throw new Exception("SubjectService not found");
            _isEditMode = false;
            Title = "➕ Thêm Môn học mới";
        }

        // Constructor cho Edit mode
        public SubjectFormPage(int subjectId) : this()
        {
            _isEditMode = true;
            Title = "✏️ Chỉnh sửa Môn học";
            LoadSubjectData(subjectId);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_isEditMode && _currentSubject != null)
            {
                LoadSubjectToForm();
            }
        }

        private async void LoadSubjectData(int subjectId)
        {
            try
            {
                _currentSubject = await _subjectService.GetSubjectByIdAsync(subjectId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải thông tin môn học: {ex.Message}", "OK");
            }
        }

        private void LoadSubjectToForm()
        {
            if (_currentSubject == null) return;

            SubjectCodeEntry.Text = _currentSubject.SubjectCode;
            SubjectNameEntry.Text = _currentSubject.SubjectName;
            CreditsEntry.Text = _currentSubject.Credits.ToString();
            TotalHoursEntry.Text = _currentSubject.TotalHours > 0 ? _currentSubject.TotalHours.ToString() : "";
            TheoryHoursEntry.Text = _currentSubject.TheoryHours > 0 ? _currentSubject.TheoryHours.ToString() : "";
            PracticeHoursEntry.Text = _currentSubject.PracticeHours > 0 ? _currentSubject.PracticeHours.ToString() : "";
            DescriptionEditor.Text = _currentSubject.Description ?? "";
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SubjectCodeEntry.Text) ||
                string.IsNullOrWhiteSpace(SubjectNameEntry.Text) ||
                !int.TryParse(CreditsEntry.Text, out int credits))
            {
                await DisplayAlert("Lỗi", "Vui lòng điền đầy đủ thông tin bắt buộc", "OK");
                return;
            }

            bool success;

            if (_isEditMode && _currentSubject != null)
            {
                // Update mode
                _currentSubject.SubjectCode = SubjectCodeEntry.Text;
                _currentSubject.SubjectName = SubjectNameEntry.Text;
                _currentSubject.Credits = credits;
                _currentSubject.TotalHours = int.TryParse(TotalHoursEntry.Text, out int total) ? total : 45;
                _currentSubject.TheoryHours = int.TryParse(TheoryHoursEntry.Text, out int theory) ? theory : 30;
                _currentSubject.PracticeHours = int.TryParse(PracticeHoursEntry.Text, out int practice) ? practice : 15;
                _currentSubject.Description = DescriptionEditor.Text;

                success = await _subjectService.UpdateSubjectAsync(_currentSubject);
            }
            else
            {
                // Add mode
                var subject = new Subject
                {
                    SubjectCode = SubjectCodeEntry.Text,
                    SubjectName = SubjectNameEntry.Text,
                    Credits = credits,
                    TotalHours = int.TryParse(TotalHoursEntry.Text, out int total) ? total : 45,
                    TheoryHours = int.TryParse(TheoryHoursEntry.Text, out int theory) ? theory : 30,
                    PracticeHours = int.TryParse(PracticeHoursEntry.Text, out int practice) ? practice : 15,
                    Description = DescriptionEditor.Text
                };

                success = await _subjectService.AddSubjectAsync(subject);
            }

            if (success)
            {
                await DisplayAlert("Thành công",
                    _isEditMode ? "Cập nhật môn học thành công" : "Thêm môn học thành công",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    _isEditMode ? "Cập nhật môn học thất bại" : "Thêm môn học thất bại",
                    "OK");
            }
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}