using EFCoreCodeFirstApproachDemo.Data;
using EFCoreCodeFirstApproachDemo.DTOs;
using EFCoreCodeFirstApproachDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreCodeFirstApproachDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

       // [HttpGet("{id}")]
        //public IActionResult GetStudentById(int id)
        //{
        //    var student = _context.Students.Find(id);

        //    if (student == null)
        //        return NotFound();

        //    return Ok(student);
        //}
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            var studentDto = new StudentDTO
            {
                Id = student.Id,
                Name = student.Name,
                Marks = student.Marks
            };
           // studentDto = null;
            if (studentDto == null)
                return NotFound("Student not found");  // 404

            return Ok(studentDto);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok("Student Added Successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return NotFound();

            student.Name = updatedStudent.Name;
            student.Marks = updatedStudent.Marks;

            _context.SaveChanges();

            return Ok("Student Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();

            return Ok("Student Deleted Successfully");
        }
    }
}