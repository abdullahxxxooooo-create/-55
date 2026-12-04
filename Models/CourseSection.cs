using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class CourseSection
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    public int SortOrder { get; set; }
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
