using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }

        [Required, StringLength(50)]
        public string RoleName { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<User> Users { get; set; } = [];
    }
}
