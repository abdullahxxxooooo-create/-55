using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class Lesson
{
    public int Id { get; set; }
    public int CourseSectionId { get; set; }
    public CourseSection? CourseSection { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    public string? VideoUrl { get; set; }
    public string? PdfPath { get; set; }
    public int SortOrder { get; set; }
    public ICollection<CourseQuestion> Questions { get; set; } = new List<CourseQuestion>();
}
