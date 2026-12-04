using KENOVA.Web.Data;
using KENOVA.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace KENOVA.Web.Controllers;

[Authorize(Roles = "Teacher")]
public class TeacherCoursesController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = users.GetUserId(User)!;
        return View(await db.Courses.Where(c => c.TeacherId == id).OrderByDescending(c => c.CreatedAtUtc).ToListAsync());
    }

    [HttpGet] public IActionResult Create() => View(new CourseVm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var course = new Course { Title = vm.Title, Description = vm.Description, Category = vm.Category, Price = vm.Price, TeacherId = users.GetUserId(User)!, Status = CourseStatus.Pending };
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم إرسال الكورس للمدير للمراجعة.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == users.GetUserId(User));
        if (course is null) return NotFound();
        return View(new CourseVm { Id = course.Id, Title = course.Title, Description = course.Description, Category = course.Category, Price = course.Price });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CourseVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == vm.Id && c.TeacherId == users.GetUserId(User));
        if (course is null) return NotFound();
        course.Title = vm.Title; course.Description = vm.Description; course.Category = vm.Category; course.Price = vm.Price;
        course.Status = CourseStatus.Pending; course.ReviewNote = null;
        await db.SaveChangesAsync();
        TempData["Success"] = "تم حفظ التعديلات وإعادة إرسال الكورس للمراجعة.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == users.GetUserId(User));
        if (course is null) return NotFound();
        db.Courses.Remove(course);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
public class CourseVm
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [StringLength(80)] public string Category { get; set; } = "";
    [Range(0, 100000)] public decimal Price { get; set; }
}
