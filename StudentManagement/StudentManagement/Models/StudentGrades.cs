using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class StudentGrades
    {
        [Key]
        public int StudentGradeID { get; set; }

        public int EnrollmentID { get; set; }

        public int GradeItemID { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Score { get; set; }

        [StringLength(300)]
        public string? Note { get; set; }

        public DateTime GradedDate { get; set; } = DateTime.Now;

        [ForeignKey("EnrollmentID")]
        public virtual Enrollment? Enrollment { get; set; }

        [ForeignKey("GradeItemID")]
        public virtual GradeItem? GradeItem { get; set; }
    }
}