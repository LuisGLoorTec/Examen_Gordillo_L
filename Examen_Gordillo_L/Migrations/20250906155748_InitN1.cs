using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen_Gordillo_L.Migrations
{
    /// <inheritdoc />
    public partial class InitN1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NEGOCIOS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ruc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    FECHA_REGISTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    INGRESOS_MENSUALES = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NUM_EMPLEADOS = table.Column<int>(type: "int", nullable: false),
                    CIUDAD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SECTOR = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ES_ACTIVO = table.Column<bool>(type: "bit", nullable: false),
                    FECHA_ULTIMA_ACTUALIZACION = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NEGOCIOS", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NEGOCIOS");
        }
    }
}
