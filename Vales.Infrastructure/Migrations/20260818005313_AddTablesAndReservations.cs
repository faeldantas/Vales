using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vales.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTablesAndReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "restaurant_tables",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TableNumber = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Zone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsExclusiveZone = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Capacity = table.Column<int>(type: "integer", nullable: false, defaultValue: 4),
                    PositionX = table.Column<double>(type: "double precision", nullable: false, defaultValue: 0.0),
                    PositionY = table.Column<double>(type: "double precision", nullable: false, defaultValue: 0.0),
                    Shape = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "square"),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_restaurant_tables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "table_reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CustomerPhone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReservationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReservationTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    PartySize = table.Column<int>(type: "integer", nullable: false, defaultValue: 2),
                    Zone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RestaurantTableId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Confirmed"),
                    SpecialRequests = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_table_reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_table_reservations_restaurant_tables_RestaurantTableId",
                        column: x => x.RestaurantTableId,
                        principalTable: "restaurant_tables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_restaurant_tables_Code",
                table: "restaurant_tables",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_restaurant_tables_IsActive",
                table: "restaurant_tables",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_restaurant_tables_TableNumber",
                table: "restaurant_tables",
                column: "TableNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_restaurant_tables_Zone",
                table: "restaurant_tables",
                column: "Zone");

            migrationBuilder.CreateIndex(
                name: "IX_table_reservations_ReservationDate",
                table: "table_reservations",
                column: "ReservationDate");

            migrationBuilder.CreateIndex(
                name: "IX_table_reservations_RestaurantTableId",
                table: "table_reservations",
                column: "RestaurantTableId");

            migrationBuilder.CreateIndex(
                name: "IX_table_reservations_Status",
                table: "table_reservations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_table_reservations_Zone",
                table: "table_reservations",
                column: "Zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "table_reservations");

            migrationBuilder.DropTable(
                name: "restaurant_tables");
        }
    }
}
