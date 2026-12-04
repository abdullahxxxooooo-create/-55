using System.ComponentModel.DataAnnotations;

namespace KENOVA.Web.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [StringLength(80)] public string Category { get; set; } = "";
    [Range(0, 100000)] public decimal Price { get; set; }
    public string? ThumbnailPath { get; set; }
    [Required] public string TeacherId { get; set; } = "";
    public ApplicationUser? Teacher { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAtUtc { get; set; }
    public string? ReviewNote { get; set; }
    public ICollection<CourseSection> Sections { get; set; } = new List<CourseSection>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
public enum CourseStatus { Draft, Pending, Approved, Rejected, Archived }
