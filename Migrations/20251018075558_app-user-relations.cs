using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearningSystem.Migrations
{
    /// <inheritdoc />
    public partial class appuserrelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StudentQuizAnswers_StudentID",
                schema: "Exams",
                table: "StudentQuizAnswers",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_StudentLectureProgress_StudentID",
                schema: "Content",
                table: "StudentLectureProgress",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamAnswers_StudentID",
                schema: "Exams",
                table: "StudentExamAnswers",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_QuizResult_StudentID",
                schema: "Exams",
                table: "QuizResult",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionBank_addedBy",
                schema: "Content",
                table: "QuestionBank",
                column: "addedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Parent_StudentId",
                schema: "Students",
                table: "Parent",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_UploadedBy",
                schema: "Content",
                table: "Lecture",
                column: "UploadedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkSubmission_StudentID",
                schema: "Content",
                table: "HomeworkSubmission",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResult_StudentID",
                schema: "Exams",
                table: "ExamResult",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_AccessCodes_StudentID",
                schema: "Content",
                table: "AccessCodes",
                column: "StudentID");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessCodes_AspNetUsers_StudentID",
                schema: "Content",
                table: "AccessCodes",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamResult_AspNetUsers_StudentID",
                schema: "Exams",
                table: "ExamResult",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HomeworkSubmission_AspNetUsers_StudentID",
                schema: "Content",
                table: "HomeworkSubmission",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecture_AspNetUsers_UploadedBy",
                schema: "Content",
                table: "Lecture",
                column: "UploadedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parent_AspNetUsers_StudentId",
                schema: "Students",
                table: "Parent",
                column: "StudentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionBank_AspNetUsers_addedBy",
                schema: "Content",
                table: "QuestionBank",
                column: "addedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuizResult_AspNetUsers_StudentID",
                schema: "Exams",
                table: "QuizResult",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentExamAnswers_AspNetUsers_StudentID",
                schema: "Exams",
                table: "StudentExamAnswers",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentLectureProgress_AspNetUsers_StudentID",
                schema: "Content",
                table: "StudentLectureProgress",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentQuizAnswers_AspNetUsers_StudentID",
                schema: "Exams",
                table: "StudentQuizAnswers",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessCodes_AspNetUsers_StudentID",
                schema: "Content",
                table: "AccessCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_ExamResult_AspNetUsers_StudentID",
                schema: "Exams",
                table: "ExamResult");

            migrationBuilder.DropForeignKey(
                name: "FK_HomeworkSubmission_AspNetUsers_StudentID",
                schema: "Content",
                table: "HomeworkSubmission");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecture_AspNetUsers_UploadedBy",
                schema: "Content",
                table: "Lecture");

            migrationBuilder.DropForeignKey(
                name: "FK_Parent_AspNetUsers_StudentId",
                schema: "Students",
                table: "Parent");

            migrationBuilder.DropForeignKey(
                name: "FK_QuestionBank_AspNetUsers_addedBy",
                schema: "Content",
                table: "QuestionBank");

            migrationBuilder.DropForeignKey(
                name: "FK_QuizResult_AspNetUsers_StudentID",
                schema: "Exams",
                table: "QuizResult");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentExamAnswers_AspNetUsers_StudentID",
                schema: "Exams",
                table: "StudentExamAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentLectureProgress_AspNetUsers_StudentID",
                schema: "Content",
                table: "StudentLectureProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentQuizAnswers_AspNetUsers_StudentID",
                schema: "Exams",
                table: "StudentQuizAnswers");

            migrationBuilder.DropIndex(
                name: "IX_StudentQuizAnswers_StudentID",
                schema: "Exams",
                table: "StudentQuizAnswers");

            migrationBuilder.DropIndex(
                name: "IX_StudentLectureProgress_StudentID",
                schema: "Content",
                table: "StudentLectureProgress");

            migrationBuilder.DropIndex(
                name: "IX_StudentExamAnswers_StudentID",
                schema: "Exams",
                table: "StudentExamAnswers");

            migrationBuilder.DropIndex(
                name: "IX_QuizResult_StudentID",
                schema: "Exams",
                table: "QuizResult");

            migrationBuilder.DropIndex(
                name: "IX_QuestionBank_addedBy",
                schema: "Content",
                table: "QuestionBank");

            migrationBuilder.DropIndex(
                name: "IX_Parent_StudentId",
                schema: "Students",
                table: "Parent");

            migrationBuilder.DropIndex(
                name: "IX_Lecture_UploadedBy",
                schema: "Content",
                table: "Lecture");

            migrationBuilder.DropIndex(
                name: "IX_HomeworkSubmission_StudentID",
                schema: "Content",
                table: "HomeworkSubmission");

            migrationBuilder.DropIndex(
                name: "IX_ExamResult_StudentID",
                schema: "Exams",
                table: "ExamResult");

            migrationBuilder.DropIndex(
                name: "IX_AccessCodes_StudentID",
                schema: "Content",
                table: "AccessCodes");
        }
    }
}
