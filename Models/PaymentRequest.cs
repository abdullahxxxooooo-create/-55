using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class PaymentRequest
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public ApplicationUser? Student { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    [Required] public string Method { get; set; } = "";
    [Required, StringLength(30)] public string SenderPhone { get; set; } = "";
    [Required] public string ProofImagePath { get; set; } = "";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAtUtc { get; set; }
    public string? ReviewedById { get; set; }
    public string? AdminNote { get; set; }
}
public enum PaymentStatus { Pending, Approved, Rejected }
