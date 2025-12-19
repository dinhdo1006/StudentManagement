using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(100), EmailAddress]
        public string? Email { get; set; }

        public int? StudentID { get; set; }
        public int? LecturerID { get; set; }
        public int RoleID { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? LastLogin { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        [ForeignKey("StudentID")]
        public virtual Student? Student { get; set; }

        [ForeignKey("LecturerID")]
        public virtual Lecturer? Lecturer { get; set; }

        [ForeignKey("RoleID")]
        public virtual Role? Role { get; set; }
    }
}