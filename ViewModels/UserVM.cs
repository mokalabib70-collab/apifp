namespace LearningSystem.ViewModels
{
    public class UserVM
    {
        public string StudentId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string StudentEmail { get; set; }
        public string? City { get; set; }
        public string? School { get; set; }
        public string? PhoneNumber { get; set; }

        public string? ParentFirstName { get; set; }
        public string? ParentLastName { get; set; }
        public string? ParentPhoneNumber { get; set; }
        public string? Profession { get; set; }
    }
}
