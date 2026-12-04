using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace KENOVA.Web.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
