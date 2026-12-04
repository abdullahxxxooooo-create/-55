using KENOVA.Web.Data;
using KENOVA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KENOVA.Web.Controllers;

[Authorize]
public class SupportController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = users.GetUserId(User)!;
        var query = db.SupportTickets.Include(t => t.User).AsQueryable();
        if (!User.IsInRole("Admin")) query = query.Where(t => t.UserId == id);
        return View(await query.OrderByDescending(t => t.CreatedAtUtc).ToListAsync());
    }

    [HttpGet] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body)) { ModelState.AddModelError("", "اكتب عنوان الرسالة ومحتواها."); return View(); }
        var ticket = new SupportTicket { UserId = users.GetUserId(User)!, Subject = subject };
        ticket.Messages.Add(new SupportMessage { SenderId = ticket.UserId, Body = body });
        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await db.SupportTickets.Include(t => t.Messages).ThenInclude(m => m.SupportTicket)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        if (!User.IsInRole("Admin") && ticket.UserId != users.GetUserId(User)) return Forbid();
        return View(ticket);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string body)
    {
        var ticket = await db.SupportTickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        if (!User.IsInRole("Admin") && ticket.UserId != users.GetUserId(User)) return Forbid();
        if (string.IsNullOrWhiteSpace(body)) return RedirectToAction(nameof(Details), new { id });
        db.SupportMessages.Add(new SupportMessage { SupportTicketId = id, SenderId = users.GetUserId(User)!, Body = body, IsFromAdmin = User.IsInRole("Admin") });
        if (User.IsInRole("Admin")) ticket.Status = TicketStatus.WaitingForUser;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
}
