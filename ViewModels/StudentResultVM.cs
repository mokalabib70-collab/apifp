namespace LearningSystem.ViewModels
{
    public class StudentResultVM
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public int Score { get; set; }
        public bool? Passed { get; set; }
        public int Chapter { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } // "Exam" or "Quiz"
    }
}
