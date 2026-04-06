using StudentManagement.Models;
using StudentManagement.Repository;

namespace StudentManagement.Service
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public List<Student> GetAll() => _repo.GetAll();

        public void Add(Student student) => _repo.Add(student);

        public void Update(Student student) => _repo.Update(student);

        public void Delete(int id) => _repo.Delete(id);
        public Student GetById(int id)
        {
            return _repo.GetById(id);
        }
    }
}
