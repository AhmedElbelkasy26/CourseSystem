using CourseSystem.Data;
using CourseSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CourseSystem.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var enrollments= _dbContext.Enrollments.Include(e=>e.Course).Include(e=>e.Student).ToList();
            return View(enrollments);
        }

        public IActionResult Enroll(int id)
        {
            var course = _dbContext.Courses.FirstOrDefault(e=>e.Id== id);
            if (course == null) 
                return NotFound();

            return View(course);
        }
        [HttpPost]
        public IActionResult Enroll(int crsId , Student std)
        {
            _dbContext.Students.Add(new Student() 
            {
                Name = std.Name,
                Email = std.Email,
                BirthDay = std.BirthDay 
            });
            _dbContext.SaveChanges();
            var stdId = _dbContext.Students.OrderByDescending(e => e.Id).Select(e => e.Id).FirstOrDefault();
            _dbContext.Enrollments.Add(new Enrollment()
            {
                CourseId = crsId,
                StudentId = stdId,
                EnrollmentDate=DateTime.UtcNow
                
            });
            _dbContext.SaveChanges();
            return RedirectToAction("index" );
        }
    }
}
