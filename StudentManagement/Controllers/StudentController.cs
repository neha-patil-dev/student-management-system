using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;
using StudentManagement.Service;
using Microsoft.AspNetCore.Authorization;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;
        private readonly ILogger<StudentController> _logger;
        public StudentController(ILogger<StudentController> logger, IStudentService service)
        {
            _logger = logger;
            _service = service;
        }
        

        
        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Fetching all students");
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            _logger.LogInformation("Adding new student");
            _service.Add(student);
            return Ok("Student Added");
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetById(id); 

            if (student == null)
                return NotFound();

            return Ok(student);
        }
        [HttpPut]
        public IActionResult Update(Student student)
        {
            _service.Update(student);
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _logger.LogWarning($"Deleting student with id: {id}");
            _service.Delete(id);
            return Ok("Deleted");
        }
    }
}
