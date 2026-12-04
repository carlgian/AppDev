using Microsoft.AspNetCore.Mvc;
using mvc.Services;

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
    }
}