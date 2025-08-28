using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoListProject.Migrations
{
    /// <inheritdoc />
    public partial class AddSelfReferenceToToDoList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubTask");

            migrationBuilder.AddColumn<int>(
                name: "ParentTaskId",
                table: "ToDoLists",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToDoLists_ParentTaskId",
                table: "ToDoLists",
                column: "ParentTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoLists_ToDoLists_ParentTaskId",
                table: "ToDoLists",
                column: "ParentTaskId",
                principalTable: "ToDoLists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDoLists_ToDoLists_ParentTaskId",
                table: "ToDoLists");

            migrationBuilder.DropIndex(
                name: "IX_ToDoLists_ParentTaskId",
                table: "ToDoLists");

            migrationBuilder.DropColumn(
                name: "ParentTaskId",
                table: "ToDoLists");

            migrationBuilder.CreateTable(
                name: "SubTask",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToDoListId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubTask", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubTask_ToDoLists_ToDoListId",
                        column: x => x.ToDoListId,
                        principalTable: "ToDoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubTask_ToDoListId",
                table: "SubTask",
                column: "ToDoListId");
        }
    }
}
