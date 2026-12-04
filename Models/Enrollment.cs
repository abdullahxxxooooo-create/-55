namespace KENOVA.Web.Models;
public class Enrollment
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public ApplicationUser? Student { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public DateTime EnrolledAtUtc { get; set; } = DateTime.UtcNow;
    public int? PaymentRequestId { get; set; }
}
