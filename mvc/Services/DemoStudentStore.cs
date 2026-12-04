using mvc.Models;

namespace mvc.Services
{
    public class DemoStudentStore : IStudentStore
    {
        // Temporary in-memory student records.
        private readonly List<Student> _students = new()
        {
            new Student
            {
                Id = 1,
                Name = "Juan Dela Cruz",
                Email = "juan@email.com"
            },
            new Student
            {
                Id = 2,
                Name = "Carl Gian",
                Email = "carl@email.com"
            },
            new Student
            {
                Id = 3,
                Name = "Chris Gutierrez",
                Email = "christian@email.com"
            }
        };

        // Returns all students.
        public List<Student> GetAll()
        {
            return _students;
        }

        // Finds a student using their ID.
        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        // Adds a new student and assigns an ID.
        public void Add(Student student)
        {
            student.Id = _students.Count > 0
                ? _students.Max(s => s.Id) + 1
                : 1;

            _students.Add(student);
        }
    }
}