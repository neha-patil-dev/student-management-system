using StudentManagement.Models;

namespace StudentManagement.Service
{
    public interface IStudentService
    {
        List<Student> GetAll();
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
        Student GetById(int id);
    }
}
