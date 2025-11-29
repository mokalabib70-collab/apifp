namespace LearningSystem.ViewModels
{
    public class LectureVM
    {
        public int LectureId { get; set; }
        public int DisplayOrder { get; set; } // Lecture number
        public int? Chapter { get; set; }
        public string Title { get; set; }
        public string VideoUrl { get; set; }
        public string? HomeworkUrl { get; set; }
        public string? Description { get; set; }
        public DateTime UploadDate { get; set; }
        public string? ImageUrl { get; set; }
    }
    public class AddLectureVM
    {

        public int DisplayOrder { get; set; }
        public int? Chapter { get; set; }
        public string Title { get; set; }
        public string VideoUrl { get; set; }
        public string? HomeworkUrl { get; set; }
        public string? Description { get; set; }
       

        // للرفع
        public IFormFile? Image { get; set; }
    }
}
