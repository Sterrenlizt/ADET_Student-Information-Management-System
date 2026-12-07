using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private static readonly List<Student> Students = new();

        public IActionResult Index()
        {
            return View(Students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (Students.Any(s => s.StudentId == student.StudentId))
            {
                ModelState.AddModelError(nameof(Student.StudentId), "A student with this Student ID already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            Students.Add(student);
            return RedirectToAction(nameof(Index));
        }
    }
}