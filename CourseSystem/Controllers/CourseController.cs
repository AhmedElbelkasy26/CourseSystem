using CourseSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace CourseSystem.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var courses = _dbContext.Courses.ToList();
            return View(courses);
        }
    }
}
