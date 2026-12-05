using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddDictionaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Incidents_Status",
                table: "Incidents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Employees_Role",
                table: "Employees");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Incidents",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Incidents",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Employees",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "Employees",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Code", "NameRu", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Dispatcher", "Диспетчер", 1 },
                    { 2, "Engineer", "Инженер", 2 }
                });

            migrationBuilder.InsertData(
                table: "Statuses",
                columns: new[] { "Id", "Code", "NameRu", "SortOrder" },
                values: new object[,]
                {
                    { 1, "New", "Новый", 1 },
                    { 2, "InProgress", "В работе", 2 },
                    { 3, "Closed", "Закрыт", 3 },
                    { 4, "Cancelled", "Отменен", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_StatusId",
                table: "Incidents",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_RoleId",
                table: "Employees",
                column: "RoleId");

            // ВСТАВЛЕН SQL ДЛЯ ПЕРЕНОСА ДАННЫХ ИЗ СТАРЫХ КОЛОНОК В НОВЫЕ
            migrationBuilder.Sql(@"
                UPDATE ""Incidents"" SET ""StatusId"" = 
                    CASE ""Status"" 
                        WHEN 'New' THEN 1 
                        WHEN 'InProgress' THEN 2 
                        WHEN 'Closed' THEN 3 
                        WHEN 'Cancelled' THEN 4 
                        ELSE 1 
                    END;

                UPDATE ""Employees"" SET ""RoleId"" = 
                    CASE ""Role"" 
                        WHEN 'Dispatcher' THEN 1 
                        WHEN 'Engineer' THEN 2 
                        ELSE 2 
                    END;
            ");

            // ИСПРАВЛЕНО: Cascade заменен на Restrict
            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Roles_RoleId",
                table: "Employees",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Statuses_StatusId",
                table: "Incidents",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Roles_RoleId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Statuses_StatusId",
                table: "Incidents");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_StatusId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Employees_RoleId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Employees");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Incidents",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Employees",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Status",
                table: "Incidents",
                column: "Status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Incidents_Status",
                table: "Incidents",
                sql: "\"Status\" IN ('New','InProgress','Closed','Cancelled')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Employees_Role",
                table: "Employees",
                sql: "\"Role\" IN ('Dispatcher','Engineer')");
        }
    }
}