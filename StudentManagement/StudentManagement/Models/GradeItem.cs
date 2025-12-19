using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class GradeItem
    {
        [Key]
        public int GradeItemID { get; set; }

        public int SectionID { get; set; }

        [Required, StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal Weight { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal MaxScore { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("SectionID")]
        public virtual Section? Section { get; set; }

        public virtual ICollection<StudentGrades> StudentGrades { get; set; } = [];
    }
}