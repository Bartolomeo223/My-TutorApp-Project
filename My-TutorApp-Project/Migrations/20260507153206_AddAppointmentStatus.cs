using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace My_TutorApp_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PrivateTutorNote",
                table: "Appointments",
                newName: "TutorNotes");

            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "Appointments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Appointments");

            migrationBuilder.RenameColumn(
                name: "TutorNotes",
                table: "Appointments",
                newName: "PrivateTutorNote");

            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "Appointments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
