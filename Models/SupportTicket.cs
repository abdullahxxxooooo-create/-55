using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class SupportTicket
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(180)] public string Subject { get; set; } = "";
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
}
public enum TicketStatus { Open, WaitingForUser, Closed }
