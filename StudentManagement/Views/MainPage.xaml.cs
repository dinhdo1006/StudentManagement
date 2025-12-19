using StudentManagement.Services;

namespace StudentManagement.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly IDepartmentService _departmentService;
        private readonly ISubjectService _subjectService;
        private readonly AuthenticationService _authService;

        public MainPage()
        {
            InitializeComponent();
            _studentService = MauiProgram.Services.GetService<IStudentService>()
                ?? throw new Exception("StudentService not found");
            _classService = MauiProgram.Services.GetService<IClassService>()
                ?? throw new Exception("ClassService not found");
            _departmentService = MauiProgram.Services.GetService<IDepartmentService>()
                ?? throw new Exception("DepartmentService not found");
            _subjectService = MauiProgram.Services.GetService<ISubjectService>()
                ?? throw new Exception("SubjectService not found");
            _authService = MauiProgram.Services.GetService<AuthenticationService>()
                ?? throw new Exception("AuthenticationService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStats();
        }

        private async Task LoadStats()
        {
            try
            {
                var totalStudents = await _studentService.GetTotalStudentsAsync();
                var classes = await _classService.GetAllClassesAsync();
                var departments = await _departmentService.GetAllDepartmentsAsync();
                var subjects = await _subjectService.GetAllSubjectsAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TotalStudentsLabel.Text = totalStudents.ToString();
                    TotalClassesLabel.Text = classes.Count.ToString();
                    TotalDepartmentsLabel.Text = departments.Count.ToString();
                    TotalSubjectsLabel.Text = subjects.Count.ToString();
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnStudentManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StudentListPage());
        }

        private async void OnClassManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClassListPage());
        }

        private async void OnDepartmentManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DepartmentListPage());
        }

        private async void OnSubjectManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SubjectListPage());
        }

        // ✅ HANDLER MỚI: Mở trang quản lý lớp học phần
        private async void OnSectionManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SectionListPage());
        }

        // ✅ HANDLER MỚI: Mở trang đăng ký môn học
        private async void OnEnrollmentManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EnrollmentListPage());
        }

        private async void OnGradeManagementClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GradeManagementPage());
        }

        private async void OnReportsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReportsPage());
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            _authService.Logout();
            await Navigation.PopToRootAsync();
        }
    }
}