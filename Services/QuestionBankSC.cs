using Microsoft.EntityFrameworkCore;


using LearningSystem.Models;
using Microsoft.EntityFrameworkCore;
using LearningSystem.ViewModels;

namespace LearningSystem.Services
{
    public class QuestionBankSC
    {
        private readonly TeacherLearningSystemContext _context;

        public QuestionBankSC(TeacherLearningSystemContext context)
        {
            _context = context;
        }

        // ✅ Get all questions (optionally filter by lectureId or quizId)
        public async Task<List<QuestionBankVM>> GetAllQuestionsAsync(string? filterType = null, int? chapterNumber = null, int? lectureNumber = null)
        {
            IQueryable<QuestionBank> query = _context.QuestionBanks
                .Include(q => q.Lecture)
                .Include(q => q.Quizzes);

            // ✅ Apply filtering
            if (filterType == "Chapter" && chapterNumber.HasValue)
            {
                query = query.Where(q => q.Chapter == chapterNumber.ToString());
            }
            else if (filterType == "Lecture" && lectureNumber.HasValue)
            {
                query = query.Where(q => q.Lecture.DisplayOrder == lectureNumber.Value);
            }

            return await query.Select(q => new QuestionBankVM
            {
                QuestionId = q.QuestionId,
                QuestionText = q.QuestionText,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer,
                DifficultyLevel = q.DifficultyLevel,
                Chapter = q.Chapter,
                LectureDisplayOrder = q.Lecture.DisplayOrder,
                QuizIds = q.Quizzes.Select(x => x.QuizId).ToList(),
            }).ToListAsync();
        }

        // ✅ Add new question
        public async Task<QuestionBank> AddQuestionAsync(AddQuestionBankVM model)
        {
           
            var lecture = await _context.Lectures
                .FirstOrDefaultAsync(l => l.DisplayOrder == model.LectureDisplayOrder);

            if (lecture == null)
                throw new Exception($"No lecture found with DisplayOrder = {model.LectureDisplayOrder}");

            
            var question = new QuestionBank
            {
                QuestionText = model.QuestionText,
                OptionA = model.OptionA,
                OptionB = model.OptionB,
                OptionC = model.OptionC,
                OptionD = model.OptionD,
                CorrectAnswer = model.CorrectAnswer,
                DifficultyLevel = model.DifficultyLevel,
                Chapter = model.Chapter,
                LectureId = lecture.LectureId, 
            };

           
            _context.QuestionBanks.Add(question);
            await _context.SaveChangesAsync();

            return question;
        }


        // ✅ Update existing question
        public async Task<bool> UpdateQuestionAsync(int id, AddQuestionBankVM model)
        {
            var question = await _context.QuestionBanks.Include(q => q.Lecture).FirstOrDefaultAsync(q => q.QuestionId == id);
            if (question == null) return false;

            question.QuestionText = model.QuestionText;
            question.OptionA = model.OptionA;
            question.OptionB = model.OptionB;
            question.OptionC = model.OptionC;
            question.OptionD = model.OptionD;
            question.CorrectAnswer = model.CorrectAnswer;
            question.DifficultyLevel = model.DifficultyLevel;
            question.Chapter = model.Chapter;

            var lecture = await _context.Lectures.FirstOrDefaultAsync(l => l.DisplayOrder == model.LectureDisplayOrder);
            if (lecture != null)
                question.LectureId = lecture.LectureId;

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Delete question
        public async Task<bool> DeleteQuestionAsync(int id)
        {
            var question = await _context.QuestionBanks.FindAsync(id);
            if (question == null) return false;

            _context.QuestionBanks.Remove(question);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
