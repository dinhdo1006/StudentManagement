using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required, StringLength(50)]
        public string DepartmentCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? HeadOfDepartment { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100), EmailAddress]
        public string? Email { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<Lecturer> Lecturers { get; set; } = [];
        public virtual ICollection<Class> Classes { get; set; } = [];
    }
}