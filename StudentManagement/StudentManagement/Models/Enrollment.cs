using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentID { get; set; }

        public int StudentID { get; set; }

        public int SectionID { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? FinalGrade { get; set; }

        [StringLength(50)]
        public string? LetterGrade { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("StudentID")]
        public virtual Student? Student { get; set; }

        [ForeignKey("SectionID")]
        public virtual Section? Section { get; set; }

        public virtual ICollection<StudentGrades> StudentGrades { get; set; } = [];
    }
}