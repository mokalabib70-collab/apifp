using System.ComponentModel.DataAnnotations;

namespace LearningSystem.ViewModels
{
    public class RegisterStudentVM
    {
        [Required(ErrorMessage = "FirstName is required")]
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "LastName is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        public string? City { get; set; }

        public string? School { get; set; }

        [Required(ErrorMessage = "PhoneNumber is required")]
        public string PhoneNumber { get; set; }



        // بيانات ولي الأمر
        public string ParentFirstName { get; set; }
        public string ParentLastName { get; set; }
        public string ParentPhoneNumber { get; set; }
        public string? Profession { get; set; }

    }
}
