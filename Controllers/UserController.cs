using LearningSystem.Services;
using LearningSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LearningSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly AppUserSC _userService;

        public UserController(AppUserSC userService)
        {
            _userService = userService;
        }

        // ✅ GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers([FromQuery] string? searchString, [FromQuery] string? sortBy)
        {
            var users = await _userService.GetAllStudentsAsync(searchString, sortBy);
            return Ok(users);
        }

        // ✅ POST: api/users
        [HttpPost]
        public async Task<IActionResult> AddUser([FromForm] AddUserVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userService.AddStudentAsync(model);
            return Ok(new { message = "User added successfully" });
        }

        // ✅ PUT: api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromForm] AddUserVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _userService.UpdateStudentAsync(id, model);
            if (!updated)
                return NotFound();

            return Ok(new { message = "User updated successfully" });
        }

        // ✅ DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var deleted = await _userService.DeleteStudentAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = "User deleted successfully" });
        }

        // ✅ GET: api/users/quiz-results
        //[HttpGet("quiz-results")]
        //public async Task<IActionResult> GetUserQuizResults()
        //{
        //    var results = await _userService.GetStudentQuizResultsAsync();
        //    return Ok(results);
        //}
    }
}
    

