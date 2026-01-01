using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SmartAttendance.API.Models;
using SmartAttendance.API.Services;

namespace SmartAttendance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IMongoCollection<Student> _students;

        // Inject our Mongo Service
        public StudentsController(MongoDbService mongoService)
        {
            _students = mongoService.Students;
        }

        // 1. GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            // Find all students where IsActive is true
            return await _students.Find(s => s.IsActive).ToListAsync();
        }

        // 2. ADD STUDENT
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            // Check for duplicate Roll Number
            var existingStudent = await _students.Find(s => s.RollNumber == student.RollNumber).FirstOrDefaultAsync();
            if (existingStudent != null)
            {
                return BadRequest("Student with this Roll Number already exists.");
            }

            student.CreatedAt = DateTime.UtcNow;
            await _students.InsertOneAsync(student); // Saves instantly to MongoDB

            return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student);
        }

        // 3. SOFT DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(string id)
        {
            var update = Builders<Student>.Update.Set(s => s.IsActive, false);
            var result = await _students.UpdateOneAsync(s => s.Id == id, update);

            if (result.ModifiedCount == 0) return NotFound();

            return Ok(new { message = "Student deactivated." });
        }
    }
}