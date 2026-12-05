using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IT3047C_FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamMemberData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "GitHubUsername", "MNumber", "Name" },
                values: new object[] { "agyemajl@mail.uc.edu", "agyemajl", "M16458788", "Joel Agyeman" });

            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "GitHubUsername", "MNumber", "Name" },
                values: new object[] { "blankju@mail.uc.edu", "youseejosh", "M16228800", "Josh Blank" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "GitHubUsername", "MNumber", "Name" },
                values: new object[] { "", "", "", "" });

            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "GitHubUsername", "MNumber", "Name" },
                values: new object[] { "", "", "", "" });
        }
    }
}
