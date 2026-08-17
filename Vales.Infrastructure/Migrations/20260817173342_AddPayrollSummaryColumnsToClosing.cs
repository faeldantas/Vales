using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vales.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollSummaryColumnsToClosing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalBaseSalary",
                table: "monthly_closings",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TotalEmployeesWithDeductionsCount",
                table: "monthly_closings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EmployeePhone",
                table: "monthly_closing_items",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalBaseSalary",
                table: "monthly_closings");

            migrationBuilder.DropColumn(
                name: "TotalEmployeesWithDeductionsCount",
                table: "monthly_closings");

            migrationBuilder.DropColumn(
                name: "EmployeePhone",
                table: "monthly_closing_items");
        }
    }
}
