using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Lecturer
    {
        [Key]
        public int LecturerID { get; set; }

        [Required, StringLength(20)]
        public string LecturerCode { get; set; } = string.Empty;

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

        [StringLength(50)]
        public string? Degree { get; set; }

        public int DepartmentID { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string? Avatar { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }

        public virtual ICollection<User> Users { get; set; } = [];
        public virtual ICollection<Section> Sections { get; set; } = [];
    }
}
