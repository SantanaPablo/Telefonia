using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DevolucionesE41 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TransferidaUtc",
                table: "Linea",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AsignacionAnteriorId",
                table: "Entrega",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Propietario",
                table: "Dispositivo",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned");

            migrationBuilder.Sql("UPDATE Dispositivo SET Propietario = CASE Propietario WHEN '1' THEN 'ARSA' WHEN '2' THEN 'Claro' ELSE Propietario END;");
            // Las entregas de E3 apuntaban a la unidad, sin identificar la asignación.
            migrationBuilder.Sql("""
                UPDATE Entrega e
                JOIN AsignacionDispositivo a ON a.DispositivoId = e.AnteriorId
                    AND a.EmpleadoId = e.EmpleadoId AND a.Desde <= e.FechaSalida
                    AND (a.Hasta IS NULL OR e.FechaSalida < a.Hasta)
                LEFT JOIN AsignacionDispositivo otra ON otra.DispositivoId = a.DispositivoId
                    AND otra.Id <> a.Id AND otra.Desde <= e.FechaSalida
                    AND (otra.Hasta IS NULL OR e.FechaSalida < otra.Hasta)
                SET e.AsignacionAnteriorId = a.Id WHERE otra.Id IS NULL;
                """);

            migrationBuilder.AddColumn<string>(
                name: "TitularExterno",
                table: "Dispositivo",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TitularParticularId",
                table: "Dispositivo",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MotivoDevolucionId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IncidenteDispositivo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Sd = table.Column<string>(type: "longtext", nullable: true),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    AsignacionId = table.Column<long>(type: "bigint", nullable: false),
                    Tipo = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    FechaIncidente = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    FechaRecuperacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RecuperadoPorId = table.Column<long>(type: "bigint", nullable: true),
                    SdRecuperacion = table.Column<string>(type: "longtext", nullable: true),
                    ObservacionesRecuperacion = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidenteDispositivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidenteDispositivo_AsignacionDispositivo_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "AsignacionDispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidenteDispositivo_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidenteDispositivo_Usuario_RecuperadoPorId",
                        column: x => x.RecuperadoPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidenteDispositivo_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MotivoDevolucion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MotivoDevolucion", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TraspasoDispositivo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Sd = table.Column<string>(type: "longtext", nullable: true),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    AsignacionId = table.Column<long>(type: "bigint", nullable: false),
                    DestinatarioId = table.Column<long>(type: "bigint", nullable: true),
                    DestinatarioExterno = table.Column<string>(type: "longtext", nullable: true),
                    PropietarioAnterior = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraspasoDispositivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TraspasoDispositivo_AsignacionDispositivo_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "AsignacionDispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoDispositivo_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoDispositivo_Empleado_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoDispositivo_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TraspasoLinea",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Sd = table.Column<string>(type: "longtext", nullable: true),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true),
                    LineaId = table.Column<long>(type: "bigint", nullable: false),
                    AsignacionId = table.Column<long>(type: "bigint", nullable: false),
                    DestinatarioId = table.Column<long>(type: "bigint", nullable: true),
                    DestinatarioExterno = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraspasoLinea", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TraspasoLinea_AsignacionLinea_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "AsignacionLinea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoLinea_Empleado_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoLinea_Linea_LineaId",
                        column: x => x.LineaId,
                        principalTable: "Linea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TraspasoLinea_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Devolucion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Sd = table.Column<string>(type: "longtext", nullable: true),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    AsignacionId = table.Column<long>(type: "bigint", nullable: false),
                    MotivoId = table.Column<long>(type: "bigint", nullable: false),
                    Motivo = table.Column<string>(type: "longtext", nullable: false),
                    Destino = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CondicionStock = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CondicionFisica = table.Column<string>(type: "longtext", nullable: true),
                    UsoPermitido = table.Column<byte>(type: "tinyint unsigned", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devolucion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Devolucion_AsignacionDispositivo_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "AsignacionDispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devolucion_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devolucion_MotivoDevolucion_MotivoId",
                        column: x => x.MotivoId,
                        principalTable: "MotivoDevolucion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devolucion_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_AsignacionAnteriorId",
                table: "Entrega",
                column: "AsignacionAnteriorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_TitularParticularId",
                table: "Dispositivo",
                column: "TitularParticularId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_MotivoDevolucionId",
                table: "Auditoria",
                column: "MotivoDevolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_Devolucion_AsignacionId",
                table: "Devolucion",
                column: "AsignacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devolucion_DispositivoId",
                table: "Devolucion",
                column: "DispositivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Devolucion_MotivoId",
                table: "Devolucion",
                column: "MotivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Devolucion_OperacionId",
                table: "Devolucion",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Devolucion_UsuarioId",
                table: "Devolucion",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteDispositivo_AsignacionId",
                table: "IncidenteDispositivo",
                column: "AsignacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteDispositivo_DispositivoId",
                table: "IncidenteDispositivo",
                column: "DispositivoId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteDispositivo_OperacionId",
                table: "IncidenteDispositivo",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteDispositivo_RecuperadoPorId",
                table: "IncidenteDispositivo",
                column: "RecuperadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteDispositivo_UsuarioId",
                table: "IncidenteDispositivo",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoDispositivo_AsignacionId",
                table: "TraspasoDispositivo",
                column: "AsignacionId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoDispositivo_DestinatarioId",
                table: "TraspasoDispositivo",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoDispositivo_DispositivoId",
                table: "TraspasoDispositivo",
                column: "DispositivoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoDispositivo_OperacionId",
                table: "TraspasoDispositivo",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoDispositivo_UsuarioId",
                table: "TraspasoDispositivo",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoLinea_AsignacionId",
                table: "TraspasoLinea",
                column: "AsignacionId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoLinea_DestinatarioId",
                table: "TraspasoLinea",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoLinea_LineaId",
                table: "TraspasoLinea",
                column: "LineaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoLinea_OperacionId",
                table: "TraspasoLinea",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_TraspasoLinea_UsuarioId",
                table: "TraspasoLinea",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_MotivoDevolucion_MotivoDevolucionId",
                table: "Auditoria",
                column: "MotivoDevolucionId",
                principalTable: "MotivoDevolucion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dispositivo_Empleado_TitularParticularId",
                table: "Dispositivo",
                column: "TitularParticularId",
                principalTable: "Empleado",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Entrega_AsignacionDispositivo_AsignacionAnteriorId",
                table: "Entrega",
                column: "AsignacionAnteriorId",
                principalTable: "AsignacionDispositivo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // E3 solo puede representar estos dos propietarios. Fallar antes de eliminar tablas si hay otros.
            migrationBuilder.Sql("UPDATE Dispositivo SET Propietario = CASE Propietario WHEN 'ARSA' THEN '1' WHEN 'Claro' THEN '2' ELSE NULL END;");
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_MotivoDevolucion_MotivoDevolucionId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Dispositivo_Empleado_TitularParticularId",
                table: "Dispositivo");

            migrationBuilder.DropForeignKey(
                name: "FK_Entrega_AsignacionDispositivo_AsignacionAnteriorId",
                table: "Entrega");

            migrationBuilder.DropTable(
                name: "Devolucion");

            migrationBuilder.DropTable(
                name: "IncidenteDispositivo");

            migrationBuilder.DropTable(
                name: "TraspasoDispositivo");

            migrationBuilder.DropTable(
                name: "TraspasoLinea");

            migrationBuilder.DropTable(
                name: "MotivoDevolucion");

            migrationBuilder.DropIndex(
                name: "IX_Entrega_AsignacionAnteriorId",
                table: "Entrega");

            migrationBuilder.DropIndex(
                name: "IX_Dispositivo_TitularParticularId",
                table: "Dispositivo");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_MotivoDevolucionId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "TransferidaUtc",
                table: "Linea");

            migrationBuilder.DropColumn(
                name: "AsignacionAnteriorId",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "TitularExterno",
                table: "Dispositivo");

            migrationBuilder.DropColumn(
                name: "TitularParticularId",
                table: "Dispositivo");

            migrationBuilder.DropColumn(
                name: "MotivoDevolucionId",
                table: "Auditoria");

            migrationBuilder.AlterColumn<byte>(
                name: "Propietario",
                table: "Dispositivo",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");
        }
    }
}
