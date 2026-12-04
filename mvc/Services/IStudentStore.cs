using mvc.Models;

namespace mvc.Services
{
    public interface IStudentStore
    {
        List<Student> GetAll();
        Student? GetById(int id);
        void Add(Student student);
    }
}