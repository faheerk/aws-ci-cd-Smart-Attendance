using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SmartAttendance.API.Models;
using SmartAttendance.API.Services;

namespace SmartAttendance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private readonly IMongoCollection<Teacher> _teachers;

        public TeachersController(MongoDbService mongoService)
        {
            _teachers = mongoService.Teachers;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Teacher>>> GetTeachers()
        {
            return await _teachers.Find(t => t.IsActive).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Teacher>> CreateTeacher(Teacher teacher)
        {
            // Check duplicate email
            var existing = await _teachers.Find(t => t.Email == teacher.Email).FirstOrDefaultAsync();
            if (existing != null) return BadRequest("Teacher with this Email already exists.");

            teacher.CreatedAt = DateTime.UtcNow;
            await _teachers.InsertOneAsync(teacher);

            return CreatedAtAction(nameof(GetTeachers), new { id = teacher.Id }, teacher);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(string id)
        {
            var update = Builders<Teacher>.Update.Set(t => t.IsActive, false);
            var result = await _teachers.UpdateOneAsync(t => t.Id == id, update);

            if (result.ModifiedCount == 0) return NotFound();
            return Ok(new { message = "Teacher deactivated." });
        }
    }
}