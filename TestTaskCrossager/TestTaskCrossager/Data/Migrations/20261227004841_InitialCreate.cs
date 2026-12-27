using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestTaskCrossager.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RestaurantTables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestaurantTables", x => x.Id);
                    table.CheckConstraint("CK_RestaurantTable_Capacity", "[Capacity] BETWEEN 2 AND 6");
                });

            migrationBuilder.CreateTable(
                name: "GuestGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Size = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ArrivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TableId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuestGroups", x => x.Id);
                    table.CheckConstraint("CK_GuestGroup_Size", "[Size] BETWEEN 1 AND 6");
                    table.ForeignKey(
                        name: "FK_GuestGroups_RestaurantTables_TableId",
                        column: x => x.TableId,
                        principalTable: "RestaurantTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GuestGroups_Status_ArrivedAt_Id",
                table: "GuestGroups",
                columns: new[] { "Status", "ArrivedAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_GuestGroups_Status_Size",
                table: "GuestGroups",
                columns: new[] { "Status", "Size" });

            migrationBuilder.CreateIndex(
                name: "IX_GuestGroups_TableId",
                table: "GuestGroups",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantTables_Number",
                table: "RestaurantTables",
                column: "Number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GuestGroups");

            migrationBuilder.DropTable(
                name: "RestaurantTables");
        }
    }
}
