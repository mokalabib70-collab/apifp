using LearningSystem.Services;
using LearningSystem.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LearningSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LectureController : ControllerBase
    {
        private readonly LectureSC _service;
        private readonly IWebHostEnvironment _env;

        public LectureController(LectureSC service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lectures = await _service.GetAllLecturesAsync();
            return Ok(lectures);
        }


        [HttpPost]
        public async Task<IActionResult> AddLecture([FromForm] AddLectureVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var lecture = await _service.AddLectureAsync(model, _env, baseUrl);
            return Ok(lecture);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLecture(int id)
        {
            var success = await _service.DeleteLectureAsync(id);
            if (!success)
                return NotFound("Lecture not found");

            return Ok("Lecture deleted successfully");
        }
    }
}

