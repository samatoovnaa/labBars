using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueUsername : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents",
                sql: "\"Status\" IN ('New','InProgress','Closed','Cancelled')");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Username",
                table: "Employees",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Username",
                table: "Employees");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents",
                sql: "\"Status\" IN ('New','InProgress','Resolved','Closed')");
        }
    }
}
