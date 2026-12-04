using KENOVA.Web.Data;
using KENOVA.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace KENOVA.Web.Controllers;
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var courses = await db.Courses.Include(c => c.Teacher)
            .Where(c => c.Status == CourseStatus.Approved)
            .OrderByDescending(c => c.CreatedAtUtc).Take(8).ToListAsync();
        return View(courses);
    }
    public IActionResult Error() => View();
}
