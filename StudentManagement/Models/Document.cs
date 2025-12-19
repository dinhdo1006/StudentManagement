using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

public class Document
{
    [Key]
    public int DocumentID { get; set; }
    [Required, StringLength(200)]
    public string FileName { get; set; } = string.Empty;
    [StringLength(50)]
    public string? FileType { get; set; }
    [Required, StringLength(500)]
    public string FilePath { get; set; } = string.Empty;
    public long? FileSize { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}