using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalarioPlus.Migrations
{
    /// <inheritdoc />
    public partial class AddSalarioBaseToEmpleado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "SalarioBase",
                table: "Empleado",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalarioBase",
                table: "Empleado");
        }
    }
}
