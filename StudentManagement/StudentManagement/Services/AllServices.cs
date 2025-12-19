// ===== Services/AllServices.cs =====

using StudentManagement.Models;
using StudentManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement.Services
{
    // ========== INTERFACES ==========

    public interface IEnrollmentService
    {
        Task<List<Enrollment>> GetAllEnrollmentsAsync();
        Task<List<Enrollment>> GetEnrollmentsByStudentAsync(int studentId);
        Task<List<Enrollment>> GetEnrollmentsBySectionAsync(int sectionId);
        Task<Enrollment?> GetEnrollmentByIdAsync(int id);
        Task<bool> AddEnrollmentAsync(Enrollment enrollment);
        Task<bool> UpdateEnrollmentAsync(Enrollment enrollment);
        Task<bool> DeleteEnrollmentAsync(int id);
        Task<bool> IsStudentEnrolledAsync(int studentId, int sectionId);
        Task<int> GetEnrolledStudentCountAsync(int sectionId);
        Task<List<Section>> GetAvailableSectionsForStudentAsync(int studentId);
    }

    public interface ISectionService
    {
        Task<List<Section>> GetAllSectionsAsync();
        Task<Section?> GetSectionByIdAsync(int id);
        Task<List<Section>> GetSectionsBySubjectAsync(int subjectId);
        Task<List<Section>> GetSectionsByLecturerAsync(int lecturerId);
        Task<bool> AddSectionAsync(Section section);
        Task<bool> UpdateSectionAsync(Section section);
        Task<bool> DeleteSectionAsync(int id);
        Task<int> GetAvailableSeatsAsync(int sectionId);
    }

    public interface IStudentService
    {
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<List<Student>> GetStudentsByClassAsync(int classId);
        Task<List<Student>> SearchStudentsAsync(string searchTerm);
        Task<bool> AddStudentAsync(Student student);
        Task<bool> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);
        Task<int> GetTotalStudentsAsync();
    }

    public interface IClassService
    {
        Task<List<Class>> GetAllClassesAsync();
        Task<Class?> GetClassByIdAsync(int id);
        Task<List<Class>> GetClassesByDepartmentAsync(int departmentId);
        Task<bool> AddClassAsync(Class @class);
        Task<bool> UpdateClassAsync(Class @class);
        Task<bool> DeleteClassAsync(int id);
        Task<int> GetStudentCountByClassAsync(int classId);
    }

    public interface IDepartmentService
    {
        Task<List<Department>> GetAllDepartmentsAsync();
        Task<Department?> GetDepartmentByIdAsync(int id);
        Task<bool> AddDepartmentAsync(Department department);
        Task<bool> UpdateDepartmentAsync(Department department);
        Task<bool> DeleteDepartmentAsync(int id);
    }

    public interface ISubjectService
    {
        Task<List<Subject>> GetAllSubjectsAsync();
        Task<Subject?> GetSubjectByIdAsync(int id);
        Task<bool> AddSubjectAsync(Subject subject);
        Task<bool> UpdateSubjectAsync(Subject subject);
        Task<bool> DeleteSubjectAsync(int id);
    }

    public interface IGradeService
    {
        Task<List<StudentGrades>> GetGradesByEnrollmentAsync(int enrollmentId);
        Task<bool> AddGradeAsync(StudentGrades grade);
        Task<bool> UpdateGradeAsync(StudentGrades grade);
        Task<bool> DeleteGradeAsync(int id);
        Task<decimal?> CalculateFinalGradeAsync(int enrollmentId);
        Task<string?> GetLetterGradeAsync(decimal? score);
    }

    public interface IReportService
    {
        Task<int> GetTotalStudentsAsync();
        Task<int> GetTotalClassesAsync();
        Task<int> GetTotalDepartmentsAsync();
        Task<int> GetTotalSubjectsAsync();
        Task<decimal> GetAverageGradeAsync();
        Task<int> GetPassedStudentsAsync();
        Task<int> GetFailedStudentsAsync();
        Task<Dictionary<string, int>> GetGradeDistributionAsync();
    }

    // ========== IMPLEMENTATIONS ==========

    public class EnrollmentService(AppDbContext context) : IEnrollmentService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Enrollment>> GetAllEnrollmentsAsync()
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s!.Subject)
                .Include(e => e.Section)
                    .ThenInclude(s => s!.Lecturer)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetEnrollmentsByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentID == studentId)
                .Include(e => e.Section)
                    .ThenInclude(s => s!.Subject)
                .Include(e => e.Section)
                    .ThenInclude(s => s!.Lecturer)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetEnrollmentsBySectionAsync(int sectionId)
        {
            return await _context.Enrollments
                .Where(e => e.SectionID == sectionId)
                .Include(e => e.Student)
                .OrderBy(e => e.Student!.StudentCode)
                .ToListAsync();
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s!.Subject)
                .Include(e => e.StudentGrades)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id);
        }

        public async Task<bool> AddEnrollmentAsync(Enrollment enrollment)
        {
            try
            {
                var exists = await _context.Enrollments
                    .AnyAsync(e => e.StudentID == enrollment.StudentID &&
                                  e.SectionID == enrollment.SectionID);

                if (exists)
                    return false;

                var section = await _context.Sections.FindAsync(enrollment.SectionID);
                if (section == null)
                    return false;

                var enrolledCount = await _context.Enrollments
                    .CountAsync(e => e.SectionID == enrollment.SectionID && e.Status == "Active");

                if (enrolledCount >= section.MaxStudents)
                    return false;

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateEnrollmentAsync(Enrollment enrollment)
        {
            try
            {
                enrollment.UpdatedDate = DateTime.Now;
                _context.Enrollments.Update(enrollment);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            try
            {
                var enrollment = await _context.Enrollments.FindAsync(id);
                if (enrollment != null)
                {
                    _context.Enrollments.Remove(enrollment);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsStudentEnrolledAsync(int studentId, int sectionId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.StudentID == studentId &&
                              e.SectionID == sectionId &&
                              e.Status == "Active");
        }

        public async Task<int> GetEnrolledStudentCountAsync(int sectionId)
        {
            return await _context.Enrollments
                .CountAsync(e => e.SectionID == sectionId && e.Status == "Active");
        }

        public async Task<List<Section>> GetAvailableSectionsForStudentAsync(int studentId)
        {
            var enrolledSectionIds = await _context.Enrollments
                .Where(e => e.StudentID == studentId && e.Status == "Active")
                .Select(e => e.SectionID)
                .ToListAsync();

            return await _context.Sections
                .Where(s => !enrolledSectionIds.Contains(s.SectionID) && s.Status == "Active")
                .Include(s => s.Subject)
                .Include(s => s.Lecturer)
                .Include(s => s.Enrollments)
                .OrderBy(s => s.Subject!.SubjectName)
                .ToListAsync();
        }
    }

    public class SectionService(AppDbContext context) : ISectionService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Section>> GetAllSectionsAsync()
        {
            return await _context.Sections
                .Include(s => s.Subject)
                .Include(s => s.Lecturer)
                .Include(s => s.Enrollments)
                .OrderBy(s => s.SectionCode)
                .ToListAsync();
        }

        public async Task<Section?> GetSectionByIdAsync(int id)
        {
            return await _context.Sections
                .Include(s => s.Subject)
                .Include(s => s.Lecturer)
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.SectionID == id);
        }

        public async Task<List<Section>> GetSectionsBySubjectAsync(int subjectId)
        {
            return await _context.Sections
                .Where(s => s.SubjectID == subjectId)
                .Include(s => s.Lecturer)
                .Include(s => s.Enrollments)
                .OrderBy(s => s.SectionCode)
                .ToListAsync();
        }

        public async Task<List<Section>> GetSectionsByLecturerAsync(int lecturerId)
        {
            return await _context.Sections
                .Where(s => s.LecturerID == lecturerId)
                .Include(s => s.Subject)
                .Include(s => s.Enrollments)
                .OrderBy(s => s.Subject!.SubjectName)
                .ToListAsync();
        }

        public async Task<bool> AddSectionAsync(Section section)
        {
            try
            {
                _context.Sections.Add(section);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateSectionAsync(Section section)
        {
            try
            {
                section.UpdatedDate = DateTime.Now;
                _context.Sections.Update(section);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteSectionAsync(int id)
        {
            try
            {
                var section = await _context.Sections.FindAsync(id);
                if (section != null)
                {
                    _context.Sections.Remove(section);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetAvailableSeatsAsync(int sectionId)
        {
            var section = await _context.Sections.FindAsync(sectionId);
            if (section == null) return 0;

            var enrolledCount = await _context.Enrollments
                .CountAsync(e => e.SectionID == sectionId && e.Status == "Active");

            return section.MaxStudents - enrolledCount;
        }
    }

    public class StudentService(AppDbContext context) : IStudentService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.Class)
                .OrderBy(s => s.StudentCode)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Enrollments)
                .Include(s => s.Attendances)
                .FirstOrDefaultAsync(s => s.StudentID == id);
        }

        public async Task<List<Student>> GetStudentsByClassAsync(int classId)
        {
            return await _context.Students
                .Where(s => s.ClassID == classId)
                .OrderBy(s => s.StudentCode)
                .ToListAsync();
        }

        public async Task<List<Student>> SearchStudentsAsync(string searchTerm)
        {
            var lowerSearch = searchTerm.ToLower();
            return await _context.Students
                .Where(s => s.StudentCode.ToLower().Contains(lowerSearch) ||
                           s.FirstName.ToLower().Contains(lowerSearch) ||
                           s.LastName.ToLower().Contains(lowerSearch) ||
                           (s.Email != null && s.Email.ToLower().Contains(lowerSearch)))
                .Include(s => s.Class)
                .OrderBy(s => s.StudentCode)
                .ToListAsync();
        }

        public async Task<bool> AddStudentAsync(Student student)
        {
            try
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateStudentAsync(Student student)
        {
            try
            {
                _context.Students.Update(student);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);
                if (student != null)
                {
                    _context.Students.Remove(student);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetTotalStudentsAsync()
        {
            return await _context.Students.CountAsync();
        }
    }

    public class ClassService(AppDbContext context) : IClassService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Class>> GetAllClassesAsync()
        {
            return await _context.Classes
                .Include(c => c.Department)
                .Include(c => c.AdvisorLecturer)
                .Include(c => c.Students)
                .OrderBy(c => c.ClassCode)
                .ToListAsync();
        }

        public async Task<Class?> GetClassByIdAsync(int id)
        {
            return await _context.Classes
                .Include(c => c.Department)
                .Include(c => c.AdvisorLecturer)
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.ClassID == id);
        }

        public async Task<List<Class>> GetClassesByDepartmentAsync(int departmentId)
        {
            return await _context.Classes
                .Where(c => c.DepartmentID == departmentId)
                .Include(c => c.Students)
                .OrderBy(c => c.ClassCode)
                .ToListAsync();
        }

        public async Task<bool> AddClassAsync(Class @class)
        {
            try
            {
                _context.Classes.Add(@class);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateClassAsync(Class @class)
        {
            try
            {
                _context.Classes.Update(@class);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteClassAsync(int id)
        {
            try
            {
                var @class = await _context.Classes.FindAsync(id);
                if (@class != null)
                {
                    _context.Classes.Remove(@class);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetStudentCountByClassAsync(int classId)
        {
            return await _context.Students.CountAsync(s => s.ClassID == classId);
        }
    }

    public class DepartmentService(AppDbContext context) : IDepartmentService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Department>> GetAllDepartmentsAsync()
        {
            return await _context.Departments
                .Include(d => d.Classes)
                .Include(d => d.Lecturers)
                .OrderBy(d => d.DepartmentCode)
                .ToListAsync();
        }

        public async Task<Department?> GetDepartmentByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.Classes)
                .Include(d => d.Lecturers)
                .FirstOrDefaultAsync(d => d.DepartmentID == id);
        }

        public async Task<bool> AddDepartmentAsync(Department department)
        {
            try
            {
                _context.Departments.Add(department);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateDepartmentAsync(Department department)
        {
            try
            {
                _context.Departments.Update(department);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department != null)
                {
                    _context.Departments.Remove(department);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }

    public class SubjectService(AppDbContext context) : ISubjectService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<Subject>> GetAllSubjectsAsync()
        {
            return await _context.Subjects
                .Include(s => s.Sections)
                .OrderBy(s => s.SubjectCode)
                .ToListAsync();
        }

        public async Task<Subject?> GetSubjectByIdAsync(int id)
        {
            return await _context.Subjects
                .Include(s => s.Sections)
                .FirstOrDefaultAsync(s => s.SubjectID == id);
        }

        public async Task<bool> AddSubjectAsync(Subject subject)
        {
            try
            {
                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateSubjectAsync(Subject subject)
        {
            try
            {
                _context.Subjects.Update(subject);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            try
            {
                var subject = await _context.Subjects.FindAsync(id);
                if (subject != null)
                {
                    _context.Subjects.Remove(subject);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }

    public class GradeService(AppDbContext context) : IGradeService
    {
        private readonly AppDbContext _context = context;

        public async Task<List<StudentGrades>> GetGradesByEnrollmentAsync(int enrollmentId)
        {
            return await _context.StudentGrades
                .Where(sg => sg.EnrollmentID == enrollmentId)
                .Include(sg => sg.GradeItem)
                .ToListAsync();
        }

        public async Task<bool> AddGradeAsync(StudentGrades grade)
        {
            try
            {
                _context.StudentGrades.Add(grade);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateGradeAsync(StudentGrades grade)
        {
            try
            {
                _context.StudentGrades.Update(grade);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteGradeAsync(int id)
        {
            try
            {
                var grade = await _context.StudentGrades.FindAsync(id);
                if (grade != null)
                {
                    _context.StudentGrades.Remove(grade);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<decimal?> CalculateFinalGradeAsync(int enrollmentId)
        {
            var grades = await _context.StudentGrades
                .Where(sg => sg.EnrollmentID == enrollmentId)
                .Include(sg => sg.GradeItem)
                .ToListAsync();

            if (grades.Count == 0) return null;

            decimal totalWeight = 0;
            decimal weightedSum = 0;

            foreach (var grade in grades)
            {
                if (grade.Score.HasValue && grade.GradeItem != null)
                {
                    totalWeight += grade.GradeItem.Weight;
                    weightedSum += grade.Score.Value * grade.GradeItem.Weight;
                }
            }

            return totalWeight > 0 ? weightedSum / totalWeight : null;
        }

        public Task<string?> GetLetterGradeAsync(decimal? score)
        {
            if (!score.HasValue) return Task.FromResult<string?>(null);

            var letterGrade = score >= 8.5m ? "A" :
                   score >= 7.5m ? "B+" :
                   score >= 7.0m ? "B" :
                   score >= 6.5m ? "C+" :
                   score >= 6.0m ? "C" :
                   score >= 5.0m ? "D" : "F";

            return Task.FromResult<string?>(letterGrade);
        }
    }

    public class ReportService(AppDbContext context) : IReportService
    {
        private readonly AppDbContext _context = context;

        public async Task<int> GetTotalStudentsAsync()
        {
            return await _context.Students.CountAsync();
        }

        public async Task<int> GetTotalClassesAsync()
        {
            return await _context.Classes.CountAsync();
        }

        public async Task<int> GetTotalDepartmentsAsync()
        {
            return await _context.Departments.CountAsync();
        }

        public async Task<int> GetTotalSubjectsAsync()
        {
            return await _context.Subjects.CountAsync();
        }

        public async Task<decimal> GetAverageGradeAsync()
        {
            var grades = await _context.Enrollments
                .Where(e => e.FinalGrade.HasValue)
                .Select(e => e.FinalGrade!.Value)
                .ToListAsync();

            return grades.Count > 0 ? (decimal)grades.Average() : 0;
        }

        public async Task<int> GetPassedStudentsAsync()
        {
            return await _context.Enrollments
                .CountAsync(e => e.FinalGrade.HasValue && e.FinalGrade.Value >= 5.0m);
        }

        public async Task<int> GetFailedStudentsAsync()
        {
            return await _context.Enrollments
                .CountAsync(e => e.FinalGrade.HasValue && e.FinalGrade.Value < 5.0m);
        }

        public async Task<Dictionary<string, int>> GetGradeDistributionAsync()
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.FinalGrade.HasValue)
                .Select(e => e.FinalGrade!.Value)
                .ToListAsync();

            return new Dictionary<string, int>
            {
                ["A (8.5+)"] = enrollments.Count(g => g >= 8.5m),
                ["B+ (7.5-8.4)"] = enrollments.Count(g => g >= 7.5m && g < 8.5m),
                ["B (7.0-7.4)"] = enrollments.Count(g => g >= 7.0m && g < 7.5m),
                ["C+ (6.5-6.9)"] = enrollments.Count(g => g >= 6.5m && g < 7.0m),
                ["C (6.0-6.4)"] = enrollments.Count(g => g >= 6.0m && g < 6.5m),
                ["D (5.0-5.9)"] = enrollments.Count(g => g >= 5.0m && g < 6.0m),
                ["F (<5.0)"] = enrollments.Count(g => g < 5.0m)
            };
        }
    }
}