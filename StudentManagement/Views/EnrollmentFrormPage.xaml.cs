using StudentManagement.Services;
using StudentManagement.Models;

namespace StudentManagement.Views
{
    public partial class EnrollmentFormPage : ContentPage
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ISectionService _sectionService;
        private List<Student> _students = new();
        private int _selectedStudentId;

        public EnrollmentFormPage()
        {
            InitializeComponent();
            _enrollmentService = MauiProgram.Services.GetService<IEnrollmentService>()
                ?? throw new Exception("EnrollmentService not found");
            _studentService = MauiProgram.Services.GetService<IStudentService>()
                ?? throw new Exception("StudentService not found");
            _sectionService = MauiProgram.Services.GetService<ISectionService>()
                ?? throw new Exception("SectionService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStudents();
        }

        private async Task LoadStudents()
        {
            try
            {
                _students = await _studentService.GetAllStudentsAsync();
                StudentPicker.ItemsSource = _students.Select(s =>
                    $"{s.StudentCode} - {s.FirstName} {s.LastName}").ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách sinh viên: {ex.Message}", "OK");
            }
        }

        private async void OnStudentChanged(object sender, EventArgs e)
        {
            if (StudentPicker.SelectedIndex < 0) return;

            var selectedStudent = _students[StudentPicker.SelectedIndex];
            _selectedStudentId = selectedStudent.StudentID;

            // Hiển thị thông tin sinh viên
            StudentInfoFrame.IsVisible = true;
            StudentInfoLabel.Text = $"Mã SV: {selectedStudent.StudentCode}\n" +
                                   $"Họ tên: {selectedStudent.FirstName} {selectedStudent.LastName}\n" +
                                   $"Lớp: {selectedStudent.Class?.ClassName ?? "Chưa có"}";

            await LoadAvailableSections();
        }

        private async Task LoadAvailableSections()
        {
            try
            {
                var sections = await _enrollmentService.GetAvailableSectionsForStudentAsync(_selectedStudentId);

                var sectionViewModels = new List<SectionViewModel>();

                foreach (var section in sections)
                {
                    var enrolledCount = await _enrollmentService.GetEnrolledStudentCountAsync(section.SectionID);
                    var availableSeats = section.MaxStudents - enrolledCount;

                    sectionViewModels.Add(new SectionViewModel
                    {
                        Section = section,
                        LecturerName = section.Lecturer != null
                            ? $"{section.Lecturer.FirstName} {section.Lecturer.LastName}"
                            : "Chưa có",
                        AvailableSeats = availableSeats,
                        CanEnroll = availableSeats > 0
                    });
                }

                SectionsCollectionView.ItemsSource = sectionViewModels;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", $"Không thể tải danh sách môn học: {ex.Message}", "OK");
            }
        }

        private async void OnEnrollClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int sectionId)
            {
                if (_selectedStudentId == 0)
                {
                    await DisplayAlert("Lỗi", "Vui lòng chọn sinh viên", "OK");
                    return;
                }

                // Kiểm tra lại xem sinh viên đã đăng ký chưa
                var isEnrolled = await _enrollmentService.IsStudentEnrolledAsync(_selectedStudentId, sectionId);
                if (isEnrolled)
                {
                    await DisplayAlert("Thông báo", "Sinh viên đã đăng ký môn học này rồi", "OK");
                    return;
                }

                // Kiểm tra còn chỗ không
                var availableSeats = await _sectionService.GetAvailableSeatsAsync(sectionId);
                if (availableSeats <= 0)
                {
                    await DisplayAlert("Thông báo", "Lớp học đã đầy, không thể đăng ký", "OK");
                    return;
                }

                bool confirm = await DisplayAlert("Xác nhận",
                    "Bạn có chắc chắn muốn đăng ký môn học này?", "Có", "Không");

                if (!confirm) return;

                var enrollment = new Enrollment
                {
                    StudentID = _selectedStudentId,
                    SectionID = sectionId,
                    EnrollmentDate = DateTime.Now,
                    Status = "Active"
                };

                bool success = await _enrollmentService.AddEnrollmentAsync(enrollment);

                if (success)
                {
                    await DisplayAlert("Thành công", "Đăng ký môn học thành công!", "OK");
                    await LoadAvailableSections(); // Reload danh sách
                }
                else
                {
                    await DisplayAlert("Lỗi",
                        "Đăng ký thất bại. Có thể lớp đã đầy hoặc bạn đã đăng ký môn này rồi.", "OK");
                }
            }
        }

        private async void OnCloseClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        // ViewModel để hiển thị thông tin section
        private class SectionViewModel
        {
            public Section Section { get; set; } = new();
            public string LecturerName { get; set; } = string.Empty;
            public int AvailableSeats { get; set; }
            public bool CanEnroll { get; set; }
        }
    }
}