using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceID { get; set; }

        public int StudentID { get; set; }

        public int SectionID { get; set; }

        public DateTime AttendanceDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Present"; // Present, Absent, Late

        [StringLength(300)]
        public string? Note { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("StudentID")]
        public virtual Student? Student { get; set; }

        [ForeignKey("SectionID")]
        public virtual Section? Section { get; set; }
    }
}