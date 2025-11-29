namespace LearningSystem.ViewModels
{
    public class StudentQuizResultVM
    {
        public string StudentId { get; set; }
        public string FullName { get; set; }
        public List<QuizResultVM> Quizzes { get; set; } = new();
    }
}
