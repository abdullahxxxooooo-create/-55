using KENOVA.Web.Data;
using KENOVA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KENOVA.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users, KENOVA.Web.Services.FileStorageService storage) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Users = await users.Users.CountAsync();
        ViewBag.Students = await users.GetUsersInRoleAsync("Student") is var s ? s.Count : 0;
        ViewBag.Teachers = (await users.GetUsersInRoleAsync("Teacher")).Count;
        ViewBag.Courses = await db.Courses.CountAsync();
        ViewBag.PendingCourses = await db.Courses.CountAsync(c => c.Status == CourseStatus.Pending);
        ViewBag.PendingPayments = await db.PaymentRequests.CountAsync(p => p.Status == PaymentStatus.Pending);
        return View();
    }
    public async Task<IActionResult> Courses() => View(await db.Courses.Include(c => c.Teacher).OrderByDescending(c => c.CreatedAtUtc).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewCourse(int id, string decision, string? note)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return NotFound();
        if (decision is not ("approve" or "reject")) return BadRequest("قرار المراجعة غير صحيح.");
        course.Status = decision == "approve" ? CourseStatus.Approved : CourseStatus.Rejected;
        course.ReviewNote = note;
        course.ReviewedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Courses));
    }

    public async Task<IActionResult> Payments() => View(await db.PaymentRequests.Include(p => p.Student).Include(p => p.Course).OrderByDescending(p => p.SubmittedAtUtc).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> PaymentProof(int id)
    {
        var payment = await db.PaymentRequests.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (payment is null) return NotFound();
        var file = storage.OpenPaymentProof(payment.ProofImagePath);
        if (file is null) return NotFound("ملف الإثبات غير موجود.");
        return File(file.Value.Stream, file.Value.ContentType);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewPayment(int id, string decision, string? note)
    {
        var payment = await db.PaymentRequests.Include(p => p.Course).FirstOrDefaultAsync(p => p.Id == id);
        if (payment is null) return NotFound();
        if (payment.Status != PaymentStatus.Pending) return BadRequest("تمت مراجعة هذا الطلب بالفعل.");
        if (decision is not ("approve" or "reject")) return BadRequest("قرار المراجعة غير صحيح.");
        payment.Status = decision == "approve" ? PaymentStatus.Approved : PaymentStatus.Rejected;
        payment.AdminNote = note;
        payment.ReviewedAtUtc = DateTime.UtcNow;
        payment.ReviewedById = users.GetUserId(User);
        if (payment.Status == PaymentStatus.Approved &&
            !await db.Enrollments.AnyAsync(e => e.StudentId == payment.StudentId && e.CourseId == payment.CourseId))
            db.Enrollments.Add(new Enrollment { StudentId = payment.StudentId, CourseId = payment.CourseId, PaymentRequestId = payment.Id });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Payments));
    }
}
