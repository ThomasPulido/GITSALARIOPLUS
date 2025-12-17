using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalarioPlus.Migrations
{
    /// <inheritdoc />
    public partial class AddFechaEnvioToDesprendible : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEnvio",
                table: "Desprendible",
                type: "datetime",   // o "datetime2" según estés usando
                nullable: false,
                defaultValueSql: "GETDATE()");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaEnvio",
                table: "Desprendible");
        }

    }
}
