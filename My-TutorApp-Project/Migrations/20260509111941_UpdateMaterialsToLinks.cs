using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace My_TutorApp_Project.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMaterialsToLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Materials");

            migrationBuilder.RenameColumn(
                name: "UploadedAt",
                table: "Materials",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "Materials",
                newName: "Url");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TutorId",
                table: "Materials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Materials_TutorId",
                table: "Materials",
                column: "TutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Materials_Users_TutorId",
                table: "Materials",
                column: "TutorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Materials_Users_TutorId",
                table: "Materials");

            migrationBuilder.DropIndex(
                name: "IX_Materials_TutorId",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "TutorId",
                table: "Materials");

            migrationBuilder.RenameColumn(
                name: "Url",
                table: "Materials",
                newName: "FilePath");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Materials",
                newName: "UploadedAt");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Materials",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }
    }
}
