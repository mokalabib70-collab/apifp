using LearningSystem.Services;
using LearningSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LearningSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionBankController : ControllerBase
    {
        private readonly QuestionBankSC _service;

        public QuestionBankController(QuestionBankSC service)
        {
            _service = service;
        }

        // ✅ Add new question
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] AddQuestionBankVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newQuestion = await _service.AddQuestionAsync(model);
            return Ok(newQuestion);
        }
        // ✅ Get all questions (with optional filters)
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(string? filterType = null, int? chapterNumber = null, int? lectureNumber = null)
        {
            var questions = await _service.GetAllQuestionsAsync(filterType, chapterNumber, lectureNumber);
            return Ok(questions);
        }


        // ✅ Update question
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] AddQuestionBankVM model)
        {
            var result = await _service.UpdateQuestionAsync(id, model);
            if (!result)
                return NotFound("Question not found.");

            return Ok("Question updated successfully.");
        }

        // ✅ Delete question
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteQuestionAsync(id);
            if (!result)
                return NotFound("Question not found.");

            return Ok("Question deleted successfully.");
        }
    }
}


