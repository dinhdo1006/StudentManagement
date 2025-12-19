using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class SectionFormPage : ContentPage
    {
        private readonly ISectionService _sectionService;
        private readonly ISubjectService _subjectService;
        private List<Subject> _subjects = new();
        private List<Lecturer> _lecturers = new();
        private Section? _currentSection;
        private bool _isEditMode;

        public SectionFormPage()
        {
            InitializeComponent();
            _sectionService = MauiProgram.Services.GetService<ISectionService>()
                ?? throw new Exception("SectionService not found");
            _subjectService = MauiProgram.Services.GetService<ISubjectService>()
                ?? throw new Exception("SubjectService not found");
            _isEditMode = false;
            Title = "➕ Thêm lớp học phần mới";
        }

        public SectionFormPage(int sectionId) : this()
        {
            _isEditMode = true;
            Title = "✏️ Chỉnh sửa lớp học phần";
            LoadSectionData(sectionId);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadSubjects();
            await LoadLecturers();

            if (_isEditMode && _currentSection != null)
            {
                LoadSectionToForm();
            }
        }

        private async Task LoadSubjects()
        {
            try
            {
                _subjects = await _subjectService.GetAllSubjectsAsync();
                SubjectPicker.ItemsSource = _subjects.Select(s =>
                    $"{s.SubjectCode} - {s.SubjectName}").ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách môn học: {ex.Message}", "OK");
            }
        }

        private async Task LoadLecturers()
        {
            try
            {
                var context = MauiProgram.Services.GetService<Data.AppDbContext>();
                if (context != null)
                {
                    _lecturers = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                        .ToListAsync(context.Lecturers);
                    LecturerPicker.ItemsSource = _lecturers.Select(l =>
                        $"{l.FirstName} {l.LastName}").ToList();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách giảng viên: {ex.Message}", "OK");
            }
        }

        private async void LoadSectionData(int sectionId)
        {
            try
            {
                _currentSection = await _sectionService.GetSectionByIdAsync(sectionId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải thông tin lớp học phần: {ex.Message}", "OK");
            }
        }

        private void LoadSectionToForm()
        {
            if (_currentSection == null) return;

            SectionCodeEntry.Text = _currentSection.SectionCode;
            SemesterEntry.Text = _currentSection.Semester.ToString();
            YearEntry.Text = _currentSection.Year.ToString();
            MaxStudentsEntry.Text = _currentSection.MaxStudents.ToString();
            DescriptionEditor.Text = _currentSection.Description ?? "";

            if (_subjects.Count > 0)
            {
                var selectedSubject = _subjects.FirstOrDefault(s => s.SubjectID == _currentSection.SubjectID);
                if (selectedSubject != null)
                {
                    SubjectPicker.SelectedIndex = _subjects.IndexOf(selectedSubject);
                }
            }

            if (_lecturers.Count > 0)
            {
                var selectedLecturer = _lecturers.FirstOrDefault(l => l.LecturerID == _currentSection.LecturerID);
                if (selectedLecturer != null)
                {
                    LecturerPicker.SelectedIndex = _lecturers.IndexOf(selectedLecturer);
                }
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SectionCodeEntry.Text) ||
                SubjectPicker.SelectedIndex < 0 ||
                LecturerPicker.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(SemesterEntry.Text) ||
                string.IsNullOrWhiteSpace(YearEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng điền đầy đủ thông tin bắt buộc (*)", "OK");
                return;
            }

            if (!int.TryParse(SemesterEntry.Text, out int semester) || semester < 1 || semester > 3)
            {
                await DisplayAlert("Lỗi", "Học kỳ phải là 1, 2 hoặc 3", "OK");
                return;
            }

            if (!int.TryParse(YearEntry.Text, out int year) || year < 2000)
            {
                await DisplayAlert("Lỗi", "Năm học không hợp lệ", "OK");
                return;
            }

            int maxStudents = 30;
            if (!string.IsNullOrWhiteSpace(MaxStudentsEntry.Text))
            {
                if (!int.TryParse(MaxStudentsEntry.Text, out maxStudents) || maxStudents < 1)
                {
                    await DisplayAlert("Lỗi", "Số sinh viên tối đa phải lớn hơn 0", "OK");
                    return;
                }
            }

            bool success;

            if (_isEditMode && _currentSection != null)
            {
                _currentSection.SectionCode = SectionCodeEntry.Text;
                _currentSection.SubjectID = _subjects[SubjectPicker.SelectedIndex].SubjectID;
                _currentSection.LecturerID = _lecturers[LecturerPicker.SelectedIndex].LecturerID;
                _currentSection.Semester = semester;
                _currentSection.Year = year;
                _currentSection.MaxStudents = maxStudents;
                _currentSection.Description = DescriptionEditor.Text;

                success = await _sectionService.UpdateSectionAsync(_currentSection);
            }
            else
            {
                var newSection = new Section
                {
                    SectionCode = SectionCodeEntry.Text,
                    SubjectID = _subjects[SubjectPicker.SelectedIndex].SubjectID,
                    LecturerID = _lecturers[LecturerPicker.SelectedIndex].LecturerID,
                    Semester = semester,
                    Year = year,
                    MaxStudents = maxStudents,
                    Description = DescriptionEditor.Text,
                    Status = "Active"
                };

                success = await _sectionService.AddSectionAsync(newSection);
            }

            if (success)
            {
                await DisplayAlert("Thành công",
                    _isEditMode ? "Cập nhật lớp học phần thành công" : "Thêm lớp học phần thành công",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    _isEditMode ? "Cập nhật lớp học phần thất bại" : "Thêm lớp học phần thất bại",
                    "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}