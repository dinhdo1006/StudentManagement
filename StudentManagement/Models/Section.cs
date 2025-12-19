using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Section
    {
        [Key]
        public int SectionID { get; set; }

        public int SubjectID { get; set; }

        public int LecturerID { get; set; }

        [StringLength(50)]
        public string SectionCode { get; set; } = string.Empty;

        public int Semester { get; set; }

        public int Year { get; set; }

        [Column(TypeName = "int")]
        public int MaxStudents { get; set; } = 30;  // ← THAY: decimal thành int + thêm = 30

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("SubjectID")]
        public virtual Subject? Subject { get; set; }

        [ForeignKey("LecturerID")]
        public virtual Lecturer? Lecturer { get; set; }

        public virtual ICollection<GradeItem> GradeItems { get; set; } = [];

        public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
    }
}