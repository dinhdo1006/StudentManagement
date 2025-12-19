using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Class
    {
        [Key]
        public int ClassID { get; set; }

        [Required, StringLength(50)]
        public string ClassName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string ClassCode { get; set; } = string.Empty;

        public int DepartmentID { get; set; }

        [StringLength(50)]
        public string? AcademicYear { get; set; }

        public int? StartYear { get; set; }

        public int? EndYear { get; set; }

        public int? AdvisorLecturerID { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal MaxStudents { get; set; } = 30;  // ← THÊM DÒNG NÀY

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }

        [ForeignKey("AdvisorLecturerID")]
        public virtual Lecturer? AdvisorLecturer { get; set; }

        public virtual ICollection<Student> Students { get; set; } = [];
    }
}