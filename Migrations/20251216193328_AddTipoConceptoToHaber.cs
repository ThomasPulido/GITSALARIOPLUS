using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalarioPlus.Migrations
{
    /// <inheritdoc />
    public partial class AddTipoConceptoToHaber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ✅ SOLO lo que necesitas para tu nueva lógica
            migrationBuilder.AddColumn<int>(
                name: "TipoConcepto",
                table: "Haber",
                type: "int",
                nullable: false,
                defaultValue: 1); // ✅ recomendado: 1 = PagoEnDinero (según tu enum)
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoConcepto",
                table: "Haber");
        }
    }
}
