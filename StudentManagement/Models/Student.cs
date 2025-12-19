using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required, StringLength(20)]
        public string StudentCode { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{LastName} {FirstName}";

        public DateTime? DateOfBirth { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; }

        [Required, StringLength(100), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public int? EnrollmentYear { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        [StringLength(500)]
        public string? Avatar { get; set; }

        public int? ClassID { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("ClassID")]
        public virtual Class? Class { get; set; }

        public virtual ICollection<User> Users { get; set; } = [];
        public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
        public virtual ICollection<Attendance> Attendances { get; set; } = [];
        public virtual ICollection<StudentGrades> StudentGrades { get; set; } = [];
    }
}