using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LearningSystem.Models;

public partial class TeacherLearningSystemContext : IdentityDbContext<AppUser>
{

    public TeacherLearningSystemContext(DbContextOptions<TeacherLearningSystemContext> options)
        : base(options)
    {
    }

    //public virtual DbSet<AccessCode> AccessCodes { get; set; }

    //public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    //public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    //public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    //public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    //public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    //public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamResult> ExamResults { get; set; }

    public virtual DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }

    public virtual DbSet<Lecture> Lectures { get; set; }

    public virtual DbSet<Parent> Parents { get; set; }

    public virtual DbSet<QuestionBank> QuestionBanks { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<QuizResult> QuizResults { get; set; }

    public virtual DbSet<StudentExamAnswer> StudentExamAnswers { get; set; }

    public virtual DbSet<StudentLectureProgress> StudentLectureProgresses { get; set; }

    public virtual DbSet<StudentQuizAnswer> StudentQuizAnswers { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=DESKTOP-6ED51JM\\SQLEXPRESS;Database=teacher_LearningSystem;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Parent - Student relation
        modelBuilder.Entity<Parent>()
            .HasOne(p => p.Student)
            .WithMany(u => u.Parents)
            .HasForeignKey(p => p.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // StudentQuizAnswer - Student
        modelBuilder.Entity<StudentQuizAnswer>()
            .HasOne(a => a.Student)
            .WithMany(u => u.StudentQuizAnswers)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // StudentExamAnswer - Student
        modelBuilder.Entity<StudentExamAnswer>()
            .HasOne(a => a.Student)
            .WithMany(u => u.StudentExamAnswers)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // QuizResult - Student
        modelBuilder.Entity<QuizResult>()
            .HasOne(q => q.Student)
            .WithMany(u => u.QuizResults)
            .HasForeignKey(q => q.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExamResult - Student
        modelBuilder.Entity<ExamResult>()
            .HasOne(e => e.Student)
            .WithMany(u => u.ExamResults)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // StudentLectureProgress - Student
        modelBuilder.Entity<StudentLectureProgress>()
            .HasOne(s => s.Student)
            .WithMany(u => u.StudentLectureProgresses)
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // HomeworkSubmission - Student
        modelBuilder.Entity<HomeworkSubmission>()
            .HasOne(h => h.Student)
            .WithMany(u => u.HomeworkSubmissions)
            .HasForeignKey(h => h.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // AccessCode - Student
        modelBuilder.Entity<AccessCode>()
            .HasOne(a => a.Student)
            .WithMany(u => u.AccessCodes)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Lecture - Admin
        modelBuilder.Entity<Lecture>()
            .HasOne(l => l.Admin)
            .WithMany(u => u.UploadedLectures)
            .HasForeignKey(l => l.UploadedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // QuestionBank - Admin
        modelBuilder.Entity<QuestionBank>()
            .HasOne(q => q.Admin)
            .WithMany(u => u.AddedQuestions)
            .HasForeignKey(q => q.AddedBy)
            .OnDelete(DeleteBehavior.Restrict);




        modelBuilder.Entity<AccessCode>(entity =>
        {
            entity.HasKey(e => e.CodeId).HasName("PK__AccessCo__C6DE2C358579CD9E");

            entity.ToTable("AccessCodes", "Content");

            entity.HasIndex(e => e.CodeValue, "UQ__AccessCo__5A6CD8E25A2E8FAA").IsUnique();

            entity.Property(e => e.CodeId).HasColumnName("CodeID");
            entity.Property(e => e.CodeValue).HasMaxLength(100);
            entity.Property(e => e.IsUsed).HasDefaultValue(false);
            entity.Property(e => e.LectureId).HasColumnName("LectureID");
            entity.Property(e => e.PurchaseDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Lecture).WithMany(p => p.AccessCodes)
                .HasForeignKey(d => d.LectureId)
                .HasConstraintName("FK_AccessCodes_Lecture");



            //entity.HasOne(d => d.Student).WithMany(p => p.AccessCodes)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_AccessCodes_Student");
        });

        //modelBuilder.Entity<AspNetRole>(entity =>
        //{
        //    entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
        //        .IsUnique()
        //        .HasFilter("([NormalizedName] IS NOT NULL)");

        //    entity.Property(e => e.Name).HasMaxLength(256);
        //    entity.Property(e => e.NormalizedName).HasMaxLength(256);
        //});

        //modelBuilder.Entity<AspNetRoleClaim>(entity =>
        //{
        //    entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

        //    entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        //});

        //modelBuilder.Entity<AspNetUser>(entity =>
        //{
        //    entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

        //    entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
        //        .IsUnique()
        //        .HasFilter("([NormalizedUserName] IS NOT NULL)");

        //    entity.Property(e => e.Email)
        //        .HasMaxLength(256)
        //        .HasDefaultValue("");
        //    entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
        //    entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
        //    entity.Property(e => e.UserName).HasMaxLength(256);

        //    entity.HasMany(d => d.Roles).WithMany(p => p.Users)
        //        .UsingEntity<Dictionary<string, object>>(
        //            "AspNetUserRole",
        //            r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
        //            l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
        //            j =>
        //            {
        //                j.HasKey("UserId", "RoleId");
        //                j.ToTable("AspNetUserRoles");
        //                j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
        //            });
        //});

        //modelBuilder.Entity<AspNetUserClaim>(entity =>
        //{
        //    entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

        //    entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        //});

        //modelBuilder.Entity<AspNetUserLogin>(entity =>
        //{
        //    entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

        //    entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

        //    entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        //});

        //modelBuilder.Entity<AspNetUserToken>(entity =>
        //{
        //    entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

        //    entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        //});

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Exams__297521A7576A8704");

            entity.ToTable("Exams", "Exams");

            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.ExamDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ExamTitle).HasMaxLength(200);

            entity.HasMany(d => d.Questions).WithMany(p => p.Exams)
                .UsingEntity<Dictionary<string, object>>(
                    "ExamQuestion",
                    r => r.HasOne<QuestionBank>().WithMany()
                        .HasForeignKey("QuestionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ExamQuestions_QuestionBank"),
                    l => l.HasOne<Exam>().WithMany()
                        .HasForeignKey("ExamId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ExamQuestions_Exams"),
                    j =>
                    {
                        j.HasKey("ExamId", "QuestionId").HasName("PK__ExamQues__F9A9275F0675D53A");
                        j.ToTable("ExamQuestions", "Exams");
                        j.IndexerProperty<int>("ExamId").HasColumnName("ExamID");
                        j.IndexerProperty<int>("QuestionId").HasColumnName("QuestionID");
                    });
        });

        modelBuilder.Entity<ExamResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__ExamResu__97690228A0FE866E");

            entity.ToTable("ExamResult", "Exams");

            entity.Property(e => e.ResultId).HasColumnName("ResultID");
            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Exam).WithMany(p => p.ExamResults)
                .HasForeignKey(d => d.ExamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExamResult_Exams");

            //entity.HasOne(d => d.Student).WithMany(p => p.ExamResults)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_ExamResult_Student");
        });

        modelBuilder.Entity<HomeworkSubmission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId).HasName("PK__Homework__449EE105B2988048");

            entity.ToTable("HomeworkSubmission", "Content");

            entity.Property(e => e.SubmissionId).HasColumnName("SubmissionID");
            entity.Property(e => e.FileUrl)
                .HasMaxLength(500)
                .HasColumnName("FileURL");
            entity.Property(e => e.LectureId).HasColumnName("LectureID");
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");
            entity.Property(e => e.SubmissionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Lecture).WithMany(p => p.HomeworkSubmissions)
                .HasForeignKey(d => d.LectureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HomeworkSubmission_Lecture");

            //entity.HasOne(d => d.Student).WithMany(p => p.HomeworkSubmissions)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_HomeworkSubmission_Student");
        });

        modelBuilder.Entity<Lecture>(entity =>
        {
            entity.HasKey(e => e.LectureId).HasName("PK__Lecture__B739F69F1A486789");

            entity.ToTable("Lecture", "Content");

            entity.Property(e => e.LectureId).HasColumnName("LectureID");
            entity.Property(e => e.HomeworkUrl)
                .HasMaxLength(500)
                .HasColumnName("HomeworkURL");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UploadedBy).HasMaxLength(450);
            entity.Property(e => e.VideoUrl)
                .HasMaxLength(500)
                .HasColumnName("VideoURL");

            //entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Lectures)
            //    .HasForeignKey(d => d.UploadedBy)
            //    .HasConstraintName("FK_Lecture_Admin");
        });

        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentId).HasName("PK__Parent__D339510FD5DC73B7");

            entity.ToTable("Parent", "Students");

            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.ParentFirstName).HasMaxLength(100);
            entity.Property(e => e.ParentLastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Profession).HasMaxLength(100);
            entity.Property(e => e.StudentId).HasMaxLength(450);

            //entity.HasOne(d => d.Student).WithMany(p => p.Parents)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_Student_Parent");
        });

        modelBuilder.Entity<QuestionBank>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__0DC06F8C8CA70901");

            entity.ToTable("QuestionBank", "Content");

            entity.Property(e => e.QuestionId).HasColumnName("QuestionID");
            entity.Property(e => e.AddedBy)
                .HasMaxLength(450)
                .HasColumnName("addedBy");
            entity.Property(e => e.Chapter).HasMaxLength(100);
            entity.Property(e => e.CorrectAnswer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DifficultyLevel).HasMaxLength(20);
            entity.Property(e => e.LectureId).HasColumnName("LectureID");
            entity.Property(e => e.OptionA).HasMaxLength(255);
            entity.Property(e => e.OptionB).HasMaxLength(255);
            entity.Property(e => e.OptionC).HasMaxLength(255);
            entity.Property(e => e.OptionD).HasMaxLength(255);

            //entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.QuestionBanks)
            //    .HasForeignKey(d => d.AddedBy)
            //    .HasConstraintName("FK_QuestionBank_Admin");

            entity.HasOne(d => d.Lecture).WithMany(p => p.QuestionBanks)
                .HasForeignKey(d => d.LectureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionBank_Lecture");
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.QuizId).HasName("PK__Quizzes__8B42AE6E3F9D1208");

            entity.ToTable("Quizzes", "Exams");

            entity.Property(e => e.QuizId).HasColumnName("QuizID");
            entity.Property(e => e.LectureId).HasColumnName("LectureID");

            entity.HasOne(d => d.Lecture).WithMany(p => p.Quizzes)
                .HasForeignKey(d => d.LectureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quizzes_Lecture");

            entity.HasMany(d => d.Questions).WithMany(p => p.Quizzes)
                .UsingEntity<Dictionary<string, object>>(
                    "QuizQuestion",
                    r => r.HasOne<QuestionBank>().WithMany()
                        .HasForeignKey("QuestionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_QuizQuestions_QuestionBank"),
                    l => l.HasOne<Quiz>().WithMany()
                        .HasForeignKey("QuizId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_QuizQuestions_Quizzes"),
                    j =>
                    {
                        j.HasKey("QuizId", "QuestionId").HasName("PK__QuizQues__5B9EA896DC2F46C6");
                        j.ToTable("QuizQuestions", "Exams");
                        j.IndexerProperty<int>("QuizId").HasColumnName("QuizID");
                        j.IndexerProperty<int>("QuestionId").HasColumnName("QuestionID");
                    });
        });

        modelBuilder.Entity<QuizResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__QuizResu__976902284622BE16");

            entity.ToTable("QuizResult", "Exams");

            entity.Property(e => e.ResultId).HasColumnName("ResultID");
            entity.Property(e => e.QuizId).HasColumnName("QuizID");
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Quiz).WithMany(p => p.QuizResults)
                .HasForeignKey(d => d.QuizId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizResult_Quizzes");

            //entity.HasOne(d => d.Student).WithMany(p => p.QuizResults)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_QuizResult_Student");
        });

        modelBuilder.Entity<StudentExamAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PK__StudentE__D4825024BCBD6874");

            entity.ToTable("StudentExamAnswers", "Exams");

            entity.Property(e => e.AnswerId).HasColumnName("AnswerID");
            entity.Property(e => e.AnswerDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ExamId).HasColumnName("ExamID");
            entity.Property(e => e.QuestionId).HasColumnName("QuestionID");
            entity.Property(e => e.StudentAnswer).HasMaxLength(200);
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Exam).WithMany(p => p.StudentExamAnswers)
                .HasForeignKey(d => d.ExamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExamAnswers_Exams");

            entity.HasOne(d => d.Question).WithMany(p => p.StudentExamAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExamAnswers_QuestionBank");

            //entity.HasOne(d => d.Student).WithMany(p => p.StudentExamAnswers)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_StudentExamAnswers_Student");
        });

        modelBuilder.Entity<StudentLectureProgress>(entity =>
        {
            entity.HasKey(e => e.ProgressId).HasName("PK__StudentL__BAE29C858219533C");

            entity.ToTable("StudentLectureProgress", "Content");

            entity.Property(e => e.ProgressId).HasColumnName("ProgressID");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LectureId).HasColumnName("LectureID");
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Lecture).WithMany(p => p.StudentLectureProgresses)
                .HasForeignKey(d => d.LectureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Progress_Lecture");

            //entity.HasOne(d => d.Student).WithMany(p => p.StudentLectureProgresses)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_StudentLectureProgress_Student");
        });

        modelBuilder.Entity<StudentQuizAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PK__StudentQ__D4825024E826BA7E");

            entity.ToTable("StudentQuizAnswers", "Exams");

            entity.Property(e => e.AnswerId).HasColumnName("AnswerID");
            entity.Property(e => e.AnswerDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.QuestionId).HasColumnName("QuestionID");
            entity.Property(e => e.QuizId).HasColumnName("QuizID");
            entity.Property(e => e.StudentAnswer).HasMaxLength(200);
            entity.Property(e => e.StudentId)
                .HasMaxLength(450)
                .HasColumnName("StudentID");

            entity.HasOne(d => d.Question).WithMany(p => p.StudentQuizAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQuizAnswers_QuestionBank");

            entity.HasOne(d => d.Quiz).WithMany(p => p.StudentQuizAnswers)
                .HasForeignKey(d => d.QuizId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQuizAnswers_Quizzes");

            //entity.HasOne(d => d.Student).WithMany(p => p.StudentQuizAnswers)
            //    .HasForeignKey(d => d.StudentId)
            //    .HasConstraintName("FK_StudentQuizAnswers_Student");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
