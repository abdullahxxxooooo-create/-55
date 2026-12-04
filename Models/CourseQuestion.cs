using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class CourseQuestion
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    [Required, StringLength(2000)] public string QuestionText { get; set; } = "";
    public string? AnswerText { get; set; }
}
