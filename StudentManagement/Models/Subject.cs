using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Subject
    {
        [Key]
        public int SubjectID { get; set; }

        [Required, StringLength(50)]
        public string SubjectCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        public int Credits { get; set; }

        [Column(TypeName = "int")]
        public int TotalHours { get; set; } = 45;  // ← THÊM DÒNG NÀY

        [Column(TypeName = "int")]
        public int TheoryHours { get; set; } = 30;  // ← THÊM DÒNG NÀY

        [Column(TypeName = "int")]
        public int PracticeHours { get; set; } = 15;  // ← THÊM DÒNG NÀY

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<Section> Sections { get; set; } = [];
    }
}