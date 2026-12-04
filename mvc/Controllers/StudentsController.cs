using Microsoft.AspNetCore.Mvc;
using mvc.Models;
using mvc.Services;
using mvc.ViewModels;

namespace mvc.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentStore _studentStore;

        // Receive the student service through dependency injection.
        public StudentsController(IStudentStore studentStore)
        {
            _studentStore = studentStore;
        }

        // Displays all students.
        public IActionResult Index()
        {
            var students = _studentStore.GetAll();

            return View(students);
        }

        // Displays one student's details.
        public IActionResult Details(int id)
        {
            var student = _studentStore.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Displays the student creation form.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Processes the submitted student form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var student = new Student
            {
                Name = vm.Name,
                Email = vm.Email
            };

            _studentStore.Add(student);

            return RedirectToAction(nameof(Index));
        }
    }
}