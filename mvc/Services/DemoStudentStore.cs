using mvc.Models;

namespace mvc.Services
{
    public class DemoStudentStore : IStudentStore
    {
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
                Name = "Maria Santos",
                Email = "maria@email.com",
                Grade = 88
            },
            new Student
            {
                Id = 3,
                Name = "Pedro Reyes",
                Email = "pedro@email.com",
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

        public void Add(Student student)
        {
            student.Id = _students.Count > 0
                ? _students.Max(s => s.Id) + 1
                : 1;

            _students.Add(student);
        }
    }
}