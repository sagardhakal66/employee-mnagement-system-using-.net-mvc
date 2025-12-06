using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeesManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeIdToPerformanceReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add EmployeeId column with default value 1
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "PerformanceReviews",
                type: "int",
                nullable: false,
                defaultValue: 1); // 👈 Default set to 1

            // Create an index for better query performance
            migrationBuilder.CreateIndex(
                name: "IX_PerformanceReviews_EmployeeId",
                table: "PerformanceReviews",
                column: "EmployeeId");

            // Add the foreign key constraint
            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceReviews_Employees_EmployeeId",
                table: "PerformanceReviews",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade); // or Restrict if needed
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the foreign key
            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceReviews_Employees_EmployeeId",
                table: "PerformanceReviews");

            // Drop the index
            migrationBuilder.DropIndex(
                name: "IX_PerformanceReviews_EmployeeId",
                table: "PerformanceReviews");

            // Drop the column
            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "PerformanceReviews");
        }
    }
}
