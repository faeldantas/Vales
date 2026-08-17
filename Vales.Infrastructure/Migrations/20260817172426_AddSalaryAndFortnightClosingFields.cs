using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vales.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalaryAndFortnightClosingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalAdvanceAmount",
                table: "monthly_closings",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalFinalPaymentAmount",
                table: "monthly_closings",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AdvanceAmount",
                table: "monthly_closing_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 810.00m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseSalary",
                table: "monthly_closing_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 1620.00m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPaymentAmount",
                table: "monthly_closing_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseSalary",
                table: "employees",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 1620.00m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalAdvanceAmount",
                table: "monthly_closings");

            migrationBuilder.DropColumn(
                name: "TotalFinalPaymentAmount",
                table: "monthly_closings");

            migrationBuilder.DropColumn(
                name: "AdvanceAmount",
                table: "monthly_closing_items");

            migrationBuilder.DropColumn(
                name: "BaseSalary",
                table: "monthly_closing_items");

            migrationBuilder.DropColumn(
                name: "FinalPaymentAmount",
                table: "monthly_closing_items");

            migrationBuilder.DropColumn(
                name: "BaseSalary",
                table: "employees");
        }
    }
}
