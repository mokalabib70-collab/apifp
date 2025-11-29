using Microsoft.AspNetCore.Identity;

namespace LearningSystem.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? City { get; set; }
        public string? School { get; set; }



        public ICollection<Parent> Parents { get; set; }
        public ICollection<StudentQuizAnswer> StudentQuizAnswers { get; set; }
        public ICollection<StudentExamAnswer> StudentExamAnswers { get; set; }
        public ICollection<QuizResult> QuizResults { get; set; }
        public ICollection<ExamResult> ExamResults { get; set; }
        public ICollection<StudentLectureProgress> StudentLectureProgresses { get; set; }
        public ICollection<HomeworkSubmission> HomeworkSubmissions { get; set; }
        public ICollection<AccessCode> AccessCodes { get; set; }

        // For Admin-type users
        public ICollection<Lecture> UploadedLectures { get; set; }
        public ICollection<QuestionBank> AddedQuestions { get; set; }

    }
}
