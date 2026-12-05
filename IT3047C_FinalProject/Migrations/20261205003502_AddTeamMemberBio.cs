using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IT3047C_FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamMemberBio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamMemberBios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamMemberId = table.Column<int>(type: "int", nullable: false),
                    CollegeMajor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMemberBios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamMemberBios_TeamMembers_TeamMemberId",
                        column: x => x.TeamMemberId,
                        principalTable: "TeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VideoGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    TeamMemberBioId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VideoGames_TeamMemberBios_TeamMemberBioId",
                        column: x => x.TeamMemberBioId,
                        principalTable: "TeamMemberBios",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "TeamMemberBios",
                columns: new[] { "Id", "Age", "CollegeMajor", "TeamMemberId", "Year" },
                values: new object[] { 1, 22, "IT Software Development", 1, 4 });

            migrationBuilder.CreateIndex(
                name: "IX_TeamMemberBios_TeamMemberId",
                table: "TeamMemberBios",
                column: "TeamMemberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VideoGames_TeamMemberBioId",
                table: "VideoGames",
                column: "TeamMemberBioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoGames");

            migrationBuilder.DropTable(
                name: "TeamMemberBios");
        }
    }
}
