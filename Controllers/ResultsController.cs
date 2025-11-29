using LearningSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LearningSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultsController : ControllerBase
    {
        private readonly ResultSC _service;

        public ResultsController(ResultSC service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetResults([FromQuery] string Type, [FromQuery] int? Chapter, [FromQuery] DateTime? Date)
        {
            if (string.IsNullOrEmpty(Type))
                return BadRequest("Type parameter is required (exam or quiz).");

            var results = await _service.GetStudentResultsAsync(Type, Chapter, Date);
            if (results == null || results.Count == 0)
                return NotFound("No results found.");

            return Ok(results);
        }
    }
}

