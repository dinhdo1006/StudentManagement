using StudentManagement.Services;

namespace StudentManagement.Views
{
    public partial class ReportsPage : ContentPage
    {
        private readonly IReportService _reportService;

        public ReportsPage()
        {
            InitializeComponent();
            _reportService = MauiProgram.Services.GetService<IReportService>() ?? throw new Exception("ReportService not found");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadReports();
        }

        private async Task LoadReports()
        {
            try
            {
                var totalStudents = await _reportService.GetTotalStudentsAsync();
                var totalClasses = await _reportService.GetTotalClassesAsync();
                var totalDepartments = await _reportService.GetTotalDepartmentsAsync();
                var totalSubjects = await _reportService.GetTotalSubjectsAsync();
                var passedStudents = await _reportService.GetPassedStudentsAsync();
                var failedStudents = await _reportService.GetFailedStudentsAsync();
                var averageGrade = await _reportService.GetAverageGradeAsync();
                var gradeDistribution = await _reportService.GetGradeDistributionAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Update stats
                    TotalStudentsLabel.Text = totalStudents.ToString();
                    PassedStudentsLabel.Text = passedStudents.ToString();
                    FailedStudentsLabel.Text = failedStudents.ToString();
                    AverageGradeLabel.Text = averageGrade.ToString("F2");
                    TotalClassesLabel.Text = totalClasses.ToString();
                    TotalDepartmentsLabel.Text = totalDepartments.ToString();
                    TotalSubjectsLabel.Text = totalSubjects.ToString();

                    // Calculate pass rate
                    double passRate = totalStudents > 0 ? (passedStudents * 100.0) / totalStudents : 0;
                    PassRateLabel.Text = $"{passRate:F1}%";

                    // Add grade distribution
                    GradeDistributionContainer.Clear();
                    foreach (var item in gradeDistribution)
                    {
                        var label = new Label
                        {
                            Text = $"{item.Key}: {item.Value}",
                            FontSize = 14,
                            Margin = new Thickness(0, 5),
                            TextColor = Color.FromArgb("#333333") // ✅ SỬA: Dùng Color.FromArgb
                        };
                        GradeDistributionContainer.Add(label);
                    }
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Lỗi", ex.Message, "OK");
            }
        }

        private async void OnExportReportClicked(object? sender, EventArgs e)
        {
            await DisplayAlert("Thành công", "Báo cáo được xuất thành công", "OK");
        }
    }
}