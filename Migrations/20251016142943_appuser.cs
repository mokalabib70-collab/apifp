using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearningSystem.Migrations
{
    /// <inheritdoc />
    public partial class appuser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessCodes_Student",
                schema: "Content",
                table: "AccessCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_ExamResult_Student",
                schema: "Exams",
                table: "ExamResult");

            migrationBuilder.DropForeignKey(
                name: "FK_HomeworkSubmission_Student",
                schema: "Content",
                table: "HomeworkSubmission");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecture_Admin",
                schema: "Content",
                table: "Lecture");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_Parent",
                schema: "Students",
                table: "Parent");

            migrationBuilder.DropForeignKey(
                name: "FK_QuestionBank_Admin",
                schema: "Content",
                table: "QuestionBank");

            migrationBuilder.DropForeignKey(
                name: "FK_QuizResult_Student",
                schema: "Exams",
                table: "QuizResult");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentExamAnswers_Student",
                schema: "Exams",
                table: "StudentExamAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentLectureProgress_Student",
                schema: "Content",
                table: "StudentLectureProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentQuizAnswers_Student",
                schema: "Exams",
                table: "StudentQuizAnswers");

            //migrationBuilder.DropIndex(
            //    name: "IX_StudentQuizAnswers_StudentID",
            //    schema: "Exams",
            //    table: "StudentQuizAnswers");

            //migrationBuilder.DropIndex(
            //    name: "IX_StudentLectureProgress_StudentID",
            //    schema: "Content",
            //    table: "StudentLectureProgress");

            //migrationBuilder.DropIndex(
            //    name: "IX_StudentExamAnswers_StudentID",
            //    schema: "Exams",
            //    table: "StudentExamAnswers");

            //migrationBuilder.DropIndex(
            //    name: "IX_QuizResult_StudentID",
            //    schema: "Exams",
            //    table: "QuizResult");

            //migrationBuilder.DropIndex(
            //    name: "IX_QuestionBank_addedBy",
            //    schema: "Content",
            //    table: "QuestionBank");

            //migrationBuilder.DropIndex(
            //    name: "IX_Parent_StudentId",
            //    schema: "Students",
            //    table: "Parent");

            //migrationBuilder.DropIndex(
            //    name: "IX_Lecture_UploadedBy",
            //    schema: "Content",
            //    table: "Lecture");

            //migrationBuilder.DropIndex(
            //    name: "IX_HomeworkSubmission_StudentID",
            //    schema: "Content",
            //    table: "HomeworkSubmission");

            //migrationBuilder.DropIndex(
            //    name: "IX_ExamResult_StudentID",
            //    schema: "Exams",
            //    table: "ExamResult");

            //migrationBuilder.DropIndex(
            //    name: "UserNameIndex",
            //    table: "AspNetUsers");

            //migrationBuilder.DropIndex(
            //    name: "RoleNameIndex",
            //    table: "AspNetRoles");

            //migrationBuilder.DropIndex(
            //    name: "IX_AccessCodes_StudentID",
            //    schema: "Content",
            //    table: "AccessCodes");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldDefaultValue: "");

            //migrationBuilder.CreateIndex(
            //    name: "UserNameIndex",
            //    table: "AspNetUsers",
            //    column: "NormalizedUserName",
            //    unique: true,
            //    filter: "[NormalizedUserName] IS NOT NULL");

            //migrationBuilder.CreateIndex(
            //    name: "RoleNameIndex",
            //    table: "AspNetRoles",
            //    column: "NormalizedName",
            //    unique: true,
            //    filter: "[NormalizedName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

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
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "([NormalizedUserName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "([NormalizedName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_AccessCodes_StudentID",
                schema: "Content",
                table: "AccessCodes",
                column: "StudentID");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessCodes_Student",
                schema: "Content",
                table: "AccessCodes",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExamResult_Student",
                schema: "Exams",
                table: "ExamResult",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HomeworkSubmission_Student",
                schema: "Content",
                table: "HomeworkSubmission",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lecture_Admin",
                schema: "Content",
                table: "Lecture",
                column: "UploadedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Student_Parent",
                schema: "Students",
                table: "Parent",
                column: "StudentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionBank_Admin",
                schema: "Content",
                table: "QuestionBank",
                column: "addedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuizResult_Student",
                schema: "Exams",
                table: "QuizResult",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentExamAnswers_Student",
                schema: "Exams",
                table: "StudentExamAnswers",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentLectureProgress_Student",
                schema: "Content",
                table: "StudentLectureProgress",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentQuizAnswers_Student",
                schema: "Exams",
                table: "StudentQuizAnswers",
                column: "StudentID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
