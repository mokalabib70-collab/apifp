namespace LearningSystem.ViewModels
{
    public class QuestionBankVM
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? DifficultyLevel { get; set; }
        public string? Chapter { get; set; }
        public int LectureDisplayOrder { get; set; }
        public List<int>? QuizIds { get; set; }
        
    }
}
