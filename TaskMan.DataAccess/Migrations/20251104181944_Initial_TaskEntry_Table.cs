using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskMan.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Initial_TaskEntry_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDone = table.Column<bool>(type: "bit", nullable: false),
                    TaskDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskEntries", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TaskEntries",
                columns: new[] { "Id", "Description", "IsDone", "TaskDate", "TaskName" },
                values: new object[,]
                {
                    { 1, "Finish frontend CRUD and connect to backend", false, new DateTime(2025, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Complete React Task Manager" },
                    { 2, "Prepare documentation and final report", false, new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Submit Internship Report" },
                    { 3, "Discuss project progress and improvements", true, new DateTime(2025, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Team Review Meeting" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskEntries");
        }
    }
}
