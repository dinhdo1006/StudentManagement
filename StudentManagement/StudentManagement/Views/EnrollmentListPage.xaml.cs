using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class EnrollmentListPage : ContentPage
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private List<Student> _students = new();
        private int _selectedStudentId;

        public EnrollmentListPage()
        {
            InitializeComponent();
            _enrollmentService = MauiProgram.Services.GetService<IEnrollmentService>()
                ?? throw new Exception("EnrollmentService not found");
            _studentService = MauiProgram.Services.GetService<IStudentService>()
                ?? throw new Exception("StudentService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStudents();
            await LoadEnrollments();
        }

        private async Task LoadStudents()
        {
            try
            {
                _students = await _studentService.GetAllStudentsAsync();
                var studentList = new List<string> { "-- Tất cả sinh viên --" };
                studentList.AddRange(_students.Select(s =>
                    $"{s.StudentCode} - {s.FirstName} {s.LastName}"));
                StudentPicker.ItemsSource = studentList;
                StudentPicker.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách sinh viên: {ex.Message}", "OK");
            }
        }

        private async void OnStudentFilterChanged(object sender, EventArgs e)
        {
            await LoadEnrollments();
        }

        private async Task LoadEnrollments()
        {
            try
            {
                List<Enrollment> enrollments;

                if (StudentPicker.SelectedIndex <= 0)
                {
                    // Hiển thị tất cả
                    enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
                    _selectedStudentId = 0;
                }
                else
                {
                    // Hiển thị theo sinh viên
                    var selectedStudent = _students[StudentPicker.SelectedIndex - 1];
                    _selectedStudentId = selectedStudent.StudentID;
                    enrollments = await _enrollmentService.GetEnrollmentsByStudentAsync(_selectedStudentId);
                }

                var enrollmentViewModels = enrollments.Select(e => new EnrollmentViewModel
                {
                    EnrollmentID = e.EnrollmentID,
                    Section = e.Section ?? new Section(),
                    StudentInfo = e.Student != null
                        ? $"{e.Student.StudentCode} - {e.Student.FirstName} {e.Student.LastName}"
                        : "Không có thông tin",
                    LecturerName = e.Section?.Lecturer != null
                        ? $"{e.Section.Lecturer.FirstName} {e.Section.Lecturer.LastName}"
                        : "Chưa có",
                    EnrollmentDate = e.EnrollmentDate,
                    FinalGrade = e.FinalGrade,
                    FinalGradeDisplay = e.FinalGrade.HasValue
                        ? e.FinalGrade.Value.ToString("0.00")
                        : "Chưa có",
                    LetterGrade = e.LetterGrade ?? "N/A",
                    Status = e.Status,
                    StatusColor = e.Status == "Active" ? "#27ae60" : "#95a5a6"
                }).ToList();

                EnrollmentsCollectionView.ItemsSource = enrollmentViewModels;
                TotalEnrolledLabel.Text = enrollmentViewModels.Count.ToString();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách đăng ký: {ex.Message}", "OK");
            }
        }

        private async void OnAddEnrollmentClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EnrollmentFormPage());
        }

        private async void OnCancelEnrollmentClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int enrollmentId)
            {
                bool confirm = await DisplayAlert("Xác nhận",
                    "Bạn có chắc chắn muốn hủy đăng ký môn học này?", "Có", "Không");

                if (!confirm) return;

                bool success = await _enrollmentService.DeleteEnrollmentAsync(enrollmentId);

                if (success)
                {
                    await DisplayAlert("Thành công", "Hủy đăng ký thành công", "OK");
                    await LoadEnrollments();
                }
                else
                {
                    await DisplayAlert("Lỗi", "Không thể hủy đăng ký", "OK");
                }
            }
        }

        // ViewModel để hiển thị
        private class EnrollmentViewModel
        {
            public int EnrollmentID { get; set; }
            public Section Section { get; set; } = new();
            public string StudentInfo { get; set; } = string.Empty;
            public string LecturerName { get; set; } = string.Empty;
            public DateTime EnrollmentDate { get; set; }
            public decimal? FinalGrade { get; set; }
            public string FinalGradeDisplay { get; set; } = string.Empty;
            public string LetterGrade { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string StatusColor { get; set; } = string.Empty;
        }
    }
}