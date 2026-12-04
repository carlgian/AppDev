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
                Email = "juan@email.com",
                Grade = 95
            },
            new Student
            {
                Id = 2,
                Name = "Carl Gian",
                Email = "carl@email.com",
                Grade = 88
            },
            new Student
            {
                Id = 3,
                Name = "Christian Gutierrez",
                Email = "christian@email.com",
                Grade = 92
            }
        };

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
    }
}