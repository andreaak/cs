using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Realty_Db.Migrations
{
    /// <inheritdoc />
    public partial class AddTableToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Newbuildings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameHouse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeHouse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearOfDelivery = table.Column<int>(type: "int", nullable: true),
                    NumOfApart = table.Column<int>(type: "int", nullable: true),
                    NumOfStoreys = table.Column<int>(type: "int", nullable: true),
                    IsParking = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Newbuildings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nm = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GIBDD = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Houses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Lot = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsExclusive = table.Column<bool>(type: "bit", nullable: false),
                    IsMortagege = table.Column<bool>(type: "bit", nullable: false),
                    Squeare = table.Column<double>(type: "float", nullable: false),
                    NumOfRoms = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Houses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Houses_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTitul = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TypeTitul = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumTitul = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EndTitul = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HouseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Owners_Houses_HouseId",
                        column: x => x.HouseId,
                        principalTable: "Houses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Newbuildings",
                columns: new[] { "Id", "Address", "IsParking", "NameHouse", "NumOfApart", "NumOfStoreys", "TypeHouse", "YearOfDelivery" },
                values: new object[,]
                {
                    { 1, "Москва, ул. Зеленая, 12", true, "ЖК «Гринсайд»", 420, 24, "Монолитно-кирпичный", 2026 },
                    { 2, "Санкт-Петербург, Приморский пр., 7", false, "ЖК «Северный»", 310, 18, "Монолитный", 2027 },
                    { 3, "Московская область, Химки, наб. 3", true, "ЖК «Речной»", 150, 9, "Панельный", 2025 }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "GIBDD", "Nm" },
                values: new object[,]
                {
                    { 1, "77", "Москва" },
                    { 2, "50", "Московская область" },
                    { 3, "78", "Санкт-Петербург" }
                });

            migrationBuilder.InsertData(
                table: "Houses",
                columns: new[] { "Id", "Address", "ImageUrl", "IsExclusive", "IsMortagege", "Lot", "Notes", "NumOfRoms", "Price", "RegionId", "Squeare" },
                values: new object[,]
                {
                    { 1, "Москва, Загорьевская ул., 10", "images/default.png", true, true, "111", null, 2, 8900000.0, 1, 121.7 },
                    { 2, "Московская область, Химки, ул. Московская, 5", "images/default.png", false, true, "222", null, 5, 7400000.0, 2, 135.0 }
                });

            migrationBuilder.InsertData(
                table: "Owners",
                columns: new[] { "Id", "EndTitul", "Fio", "HouseId", "NumTitul", "StartTitul", "TypeTitul" },
                values: new object[,]
                {
                    { 1, null, "Иванов И.М.", 1, "123-222.2", new DateTime(1988, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Долевая собственность. 1/3 доли" },
                    { 2, null, "Петрова А.С.", 1, "123-222.4", new DateTime(2000, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Долевая собственность. 1/3 доли" },
                    { 3, null, "Петров К.П.", 1, "123-222.6", new DateTime(2002, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Долевая собственность. 1/3 доли" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Houses_Lot",
                table: "Houses",
                column: "Lot",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Houses_RegionId",
                table: "Houses",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_HouseId",
                table: "Owners",
                column: "HouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_NumTitul",
                table: "Owners",
                column: "NumTitul",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_GIBDD",
                table: "Regions",
                column: "GIBDD",
                unique: true,
                filter: "[GIBDD] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Newbuildings");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropTable(
                name: "Houses");

            migrationBuilder.DropTable(
                name: "Regions");
        }
    }
}
