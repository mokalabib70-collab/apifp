using LearningSystem.Models;
using LearningSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LearningSystem.Services
{
    public class ResultSC
    {
        private readonly TeacherLearningSystemContext _context;

        public ResultSC(TeacherLearningSystemContext context)
        {
            _context = context;
        }

        public async Task<List<StudentResultVM>> GetStudentResultsAsync(string type, int? chapter = null, DateTime? date = null)
        {
            var results = new List<StudentResultVM>();

            if (type?.ToLower() == "exam")
            {
                var query = _context.ExamResults
                    .Include(r => r.Exam)
                    .Include(r => r.Student)
                    .AsQueryable();

                if (chapter.HasValue)
                    query = query.Where(r => r.Exam.Chapter == chapter.Value);

                if (date.HasValue)
                    query = query.Where(r => r.Exam.ExamDate == date.Value.Date);

                results = await query.Select(r => new StudentResultVM
                {
                    StudentId = r.StudentId,
                    StudentName = r.Student.FirstName + " " + r.Student.LastName,
                    Score = r.Score ?? 0,
                    Passed = r.Passed,
                    Chapter = r.Exam.Chapter,
                    Date = (DateTime)r.Exam.ExamDate,
                    Type = "Exam"
                }).ToListAsync();
            }
            else if (type?.ToLower() == "quiz")
            {
                var query = _context.QuizResults
                    .Include(r => r.Quiz)
                    .Include(r => r.Student)
                    .AsQueryable();

                if (chapter.HasValue)
                    query = query.Where(r => r.QuizId == chapter.Value);

                results = await query.Select(r => new StudentResultVM
                {
                    StudentId = r.StudentId,
                    StudentName = r.Student.FirstName + " " + r.Student.LastName,
                    Score = r.Score ?? 0,
                    Passed = r.Passed,
                    Chapter = r.Quiz.Lecture.Chapter ?? 0,
                    Date = (DateTime)r.Quiz.Lecture.UploadDate,
                    Type = "Quiz"
                }).ToListAsync();
            }

            return results;
        }
    }
}
    

