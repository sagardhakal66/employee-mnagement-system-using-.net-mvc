using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeesManagement.Data.Migrations
{
    public partial class AddDiscriminatorColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Check if the Discriminator column already exists before adding it
            migrationBuilder.Sql("IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AspNetUsers' AND COLUMN_NAME = 'Discriminator') BEGIN ALTER TABLE AspNetUsers ADD Discriminator NVARCHAR(MAX) NULL END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback: Remove the Discriminator column if it exists
            migrationBuilder.Sql("IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AspNetUsers' AND COLUMN_NAME = 'Discriminator') BEGIN ALTER TABLE AspNetUsers DROP COLUMN Discriminator END");
        }
    }
}
