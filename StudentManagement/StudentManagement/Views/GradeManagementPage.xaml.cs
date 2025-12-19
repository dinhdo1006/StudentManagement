using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class GradeManagementPage : ContentPage
    {
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly IGradeService _gradeService;
        private List<Class> _classes = new();
        private List<Subject> _subjects = new();
        private List<Enrollment> _enrollments = new();

        public GradeManagementPage()
        {
            InitializeComponent();
            _classService = MauiProgram.Services.GetService<IClassService>() ?? throw new Exception("ClassService not found");
            _subjectService = MauiProgram.Services.GetService<ISubjectService>() ?? throw new Exception("SubjectService not found");
            _gradeService = MauiProgram.Services.GetService<IGradeService>() ?? throw new Exception("GradeService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadClassesAndSubjects();
        }

        private async Task LoadClassesAndSubjects()
        {
            try
            {
                _classes = await _classService.GetAllClassesAsync();
                ClassPicker.ItemsSource = _classes.Select(c => c.ClassName).ToList();

                _subjects = await _subjectService.GetAllSubjectsAsync();
                SubjectPicker.ItemsSource = _subjects.Select(s => s.SubjectName).ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnLoadDataClicked(object sender, EventArgs e)
        {
            if (ClassPicker.SelectedIndex < 0 || SubjectPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Lỗi", "Vui lòng chọn lớp và môn học", "OK");
                return;
            }

            try
            {
                var selectedClass = _classes[ClassPicker.SelectedIndex];
                var selectedSubject = _subjects[SubjectPicker.SelectedIndex];

                // Lấy danh sách sinh viên từ lớp
                var students = await _classService.GetStudentCountByClassAsync(selectedClass.ClassID);

                await DisplayAlert("Thành công", $"Đã tải {students} sinh viên từ lớp {selectedClass.ClassName}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnSaveGradesClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Thành công", "Lưu điểm thành công", "OK");
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
