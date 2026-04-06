using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll() => _context.Students.ToList();

        public Student GetById(int id) => _context.Students.Find(id);

        public void Add(Student student)
        {
            student.CreatedDate = DateTime.Now;
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            student.CreatedDate = DateTime.Now;
            _context.Students.Update(student);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
       
    }
}
