using System.ComponentModel.DataAnnotations;
namespace KENOVA.Web.Models;
public class SupportMessage
{
    public int Id { get; set; }
    public int SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }
    public string SenderId { get; set; } = "";
    [Required, StringLength(5000)] public string Body { get; set; } = "";
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsFromAdmin { get; set; }
}
