using KENOVA.Web.Data;
using KENOVA.Web.Models;
using KENOVA.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KENOVA.Web.Controllers;

[Authorize(Roles = "Student")]
public class StudentController(ApplicationDbContext db, UserManager<ApplicationUser> users, FileStorageService storage, IConfiguration config) : Controller
{
    public async Task<IActionResult> MyCourses()
    {
        var id = users.GetUserId(User)!;
        return View(await db.Enrollments.Include(e => e.Course).Where(e => e.StudentId == id).ToListAsync());
    }

    [HttpGet] public async Task<IActionResult> Checkout(int courseId)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.Status == CourseStatus.Approved);
        if (course is null) return NotFound();
        ViewBag.Course = course;
        ViewBag.Vodafone = config["Payment:VodafoneCash"];
        ViewBag.InstaPay = config["Payment:InstaPay"];
        return View(new PaymentVm { CourseId = courseId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(PaymentVm vm, IFormFile proof)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == vm.CourseId && c.Status == CourseStatus.Approved);
        if (course is null) return NotFound();
        if (proof is null) ModelState.AddModelError("", "ارفع صورة إثبات الدفع.");
        if (string.IsNullOrWhiteSpace(vm.SenderPhone) || vm.SenderPhone.Length > 30)
            ModelState.AddModelError(nameof(vm.SenderPhone), "اكتب رقم الهاتف الذي تم الدفع منه بشكل صحيح.");
        var studentId = users.GetUserId(User)!;
        if (await db.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == course.Id))
            return RedirectToAction(nameof(MyCourses));
        if (await db.PaymentRequests.AnyAsync(p => p.StudentId == studentId && p.CourseId == course.Id && p.Status == PaymentStatus.Pending))
        {
            TempData["Success"] = "لديك بالفعل طلب دفع قيد المراجعة لهذا الكورس.";
            return RedirectToAction(nameof(MyCourses));
        }
        if (vm.Method is not ("VodafoneCash" or "InstaPay")) ModelState.AddModelError(nameof(vm.Method), "اختر طريقة دفع صحيحة.");
        if (!ModelState.IsValid) { ViewBag.Course = course; ViewBag.Vodafone = config["Payment:VodafoneCash"]; ViewBag.InstaPay = config["Payment:InstaPay"]; return View(vm); }
        string proofKey;
        try { proofKey = await storage.SavePaymentProofAsync(proof!); }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); ViewBag.Course = course; ViewBag.Vodafone = config["Payment:VodafoneCash"]; ViewBag.InstaPay = config["Payment:InstaPay"]; return View(vm); }
        db.PaymentRequests.Add(new PaymentRequest { StudentId = studentId, CourseId = course.Id, Method = vm.Method, SenderPhone = vm.SenderPhone.Trim(), ProofImagePath = proofKey });
        await db.SaveChangesAsync();
        TempData["Success"] = "تم إرسال إثبات الدفع. انتظر مراجعة المدير.";
        return RedirectToAction(nameof(MyCourses));
    }
}
public class PaymentVm
{
    public int CourseId { get; set; }
    public string Method { get; set; } = "VodafoneCash";
    public string SenderPhone { get; set; } = "";
}
