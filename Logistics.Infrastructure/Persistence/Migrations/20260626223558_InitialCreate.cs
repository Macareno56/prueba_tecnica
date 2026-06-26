using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistics.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conductores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    VehiculoAsignadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conductores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Envios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoRastreo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    RemitenteNombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    RemitenteTelefono = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RemitenteDireccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DestinatarioNombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DestinatarioTelefono = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DestinatarioDireccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PesoKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LargoCm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AnchoCm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AltoCm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipoPaquete = table.Column<int>(type: "int", nullable: false),
                    TipoServicio = table.Column<int>(type: "int", nullable: false),
                    CiudadOrigen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CiudadDestino = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tarifa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConductorAsignadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VehiculoAsignadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaCompromiso = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Envios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehiculos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CapacidadPesoKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CapacidadVolumenM3 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CargaActualPesoKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CargaActualVolumenM3 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehiculos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnvioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstadoAnterior = table.Column<int>(type: "int", nullable: false),
                    EstadoNuevo = table.Column<int>(type: "int", nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioResponsable = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialEstados_Envios_EnvioId",
                        column: x => x.EnvioId,
                        principalTable: "Envios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Envios_CodigoRastreo",
                table: "Envios",
                column: "CodigoRastreo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstados_EnvioId",
                table: "HistorialEstados",
                column: "EnvioId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_Placa",
                table: "Vehiculos",
                column: "Placa",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Conductores");

            migrationBuilder.DropTable(
                name: "HistorialEstados");

            migrationBuilder.DropTable(
                name: "Vehiculos");

            migrationBuilder.DropTable(
                name: "Envios");
        }
    }
}
