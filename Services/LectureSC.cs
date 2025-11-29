using Azure.Core;
using LearningSystem.Models;
using LearningSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LearningSystem.Services
{
    public class LectureSC
    {
        private readonly TeacherLearningSystemContext _context;

        public LectureSC(TeacherLearningSystemContext context)
        {
            _context = context;
        }

         //✅ Get all lectures
        public async Task<List<LectureVM>> GetAllLecturesAsync()
        {
            return await _context.Lectures
                .Select(l => new LectureVM
                {
                   LectureId = l.LectureId,
                    DisplayOrder = l.DisplayOrder,
                    Chapter = l.Chapter,
                    Title = l.Title,
                    VideoUrl = l.VideoUrl,
                    HomeworkUrl = l.HomeworkUrl,
                    Description = l.Description,
                    UploadDate = (DateTime)l.UploadDate,
                    ImageUrl = l.ImageUrl
                })
                .OrderBy(l => l.DisplayOrder)
                .ToListAsync();
        }

        // ✅ Add new lecture
        public async Task<LectureVM> AddLectureAsync(AddLectureVM model, IWebHostEnvironment env, string baseUrl)
        {
            string? imagePath = null;

            if (model.Image != null)
            {
                string imagesFolder = Path.Combine(env.WebRootPath, "images");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
                var savePath = Path.Combine(imagesFolder, fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await model.Image.CopyToAsync(stream);
                }

                // رابط الصورة الكامل
                imagePath = $"{baseUrl}/images/{fileName}";
            }

            var lecture = new Lecture
            {
            
                DisplayOrder = model.DisplayOrder,
                Chapter = model.Chapter,
                Title = model.Title,
                VideoUrl = model.VideoUrl,
                HomeworkUrl = model.HomeworkUrl,
                Description = model.Description,
                UploadDate = DateTime.Now,
                ImageUrl = imagePath

            };

            _context.Lectures.Add(lecture);
            await _context.SaveChangesAsync();

            return new LectureVM
            {
                LectureId = lecture.LectureId,
                DisplayOrder = lecture.DisplayOrder,
                Chapter = lecture.Chapter,
                Title = lecture.Title,
                VideoUrl = lecture.VideoUrl,
                HomeworkUrl = lecture.HomeworkUrl,
                Description = lecture.Description,
                UploadDate = (DateTime)lecture.UploadDate,
                 ImageUrl = lecture.ImageUrl
            };
        }

        // ✅ Delete lecture
        public async Task<bool> DeleteLectureAsync(int id)
        {
            var lecture = await _context.Lectures.FindAsync(id);
            if (lecture == null)
                return false;

            _context.Lectures.Remove(lecture);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

