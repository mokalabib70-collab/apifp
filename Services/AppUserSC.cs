using LearningSystem.Models;
using LearningSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LearningSystem.Services
{
    public class AppUserSC
    {
        private readonly TeacherLearningSystemContext _context;

        public AppUserSC(TeacherLearningSystemContext context)
        {
            _context = context;
        }

        // ✅ Get all students
        public async Task<List<UserVM>> GetAllStudentsAsync(string? searchString, string? sortBy)
        {
            var query = _context.Users
                .Include(s => s.Parents)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                query = query.Where(s =>
                    (s.FirstName + " " + (s.MiddleName ?? "") + " " + s.LastName)
                    .ToLower()
                    .Contains(searchString));
            }

            switch (sortBy)
            {
                case "name_desc":
                    query = query.OrderByDescending(s => s.FirstName);
                    break;
                case "id":
                    query = query.OrderBy(s => s.Id);
                    break;
                case "id_desc":
                    query = query.OrderByDescending(s => s.Id);
                    break;
                default:
                    query = query.OrderBy(s => s.FirstName);
                    break;
            }

            var students = await query
                .Select(s => new UserVM
                {
                    StudentId = s.Id,
                    FirstName = s.FirstName,
                    MiddleName = s.MiddleName,
                    LastName = s.LastName,
                    StudentEmail = s.Email,
                    City = s.City,
                    School = s.School,
                    PhoneNumber = s.PhoneNumber,
                    ParentFirstName = s.Parents.FirstOrDefault().ParentFirstName,
                    ParentLastName = s.Parents.FirstOrDefault().ParentLastName,
                    ParentPhoneNumber = s.Parents.FirstOrDefault().PhoneNumber,
                    Profession = s.Parents.FirstOrDefault().Profession
                })
                .ToListAsync();

            return students;
        }

        // ✅ Add a new student
        public async Task AddStudentAsync( AddUserVM model)
        {
            var student = new AppUser
            {
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                Email = model.StudentEmail,
                UserName = model.StudentEmail,
                City = model.City,
                School = model.School,
                PhoneNumber = model.PhoneNumber
            };

            _context.Users.Add(student);
            await _context.SaveChangesAsync();
        }

        // ✅ Update student
        public async Task<bool> UpdateStudentAsync(int id, AddUserVM model)
        {
            var student = await _context.Users.FindAsync(id);
            if (student == null)
                return false;

            student.FirstName = model.FirstName;
            student.MiddleName = model.MiddleName;
            student.LastName = model.LastName;
            student.Email = model.StudentEmail;
            student.UserName = model.StudentEmail;
            student.City = model.City;
            student.School = model.School;
            student.PhoneNumber = model.PhoneNumber;

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Delete student
        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Users.FindAsync(id);
            if (student == null)
                return false;

            _context.Users.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Get student quiz results
        //public async Task<List<StudentQuizResultVM>> GetStudentQuizResultsAsync()
        //{
        //    var result = await _context.Users
        //        .Select(x => new StudentQuizResultVM
        //        {
        //            StudentId = x.Id,
        //            FullName = x.FirstName + " " + x.LastName,
        //            Quizzes = _context.QuizResults
        //                .Where(q => q.StudentId == x.Id)
        //                .Join(
        //                    _context.Quizzes,
        //                    qr => qr.QuizId,
        //                    qz => qz.QuizId,
        //                    (qr, qz) => new QuizResultVM
        //                    {
        //                        QuizId = qz.QuizId,
        //                        Score = qr.Score,
        //                        Passed = qr.Passed
        //                    })
        //                    .ToList()
        //        })
        //        .ToListAsync();

        //    return result;
        //}
    }
}
    

