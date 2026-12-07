using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private static readonly List<Student> _students = new();

        public IActionResult Index()
        {
            return View(_students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                return View(student);
            }

            _students.Add(student);
            return RedirectToAction(nameof(Index));
        }
    }
}
