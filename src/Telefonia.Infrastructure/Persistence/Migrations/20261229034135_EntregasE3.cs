using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EntregasE3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EntregaId",
                table: "Movimiento",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EntregaId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Entrega",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Fila = table.Column<int>(type: "int", nullable: false),
                    EmpleadoId = table.Column<long>(type: "bigint", nullable: false),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    AnteriorId = table.Column<long>(type: "bigint", nullable: true),
                    LineaId = table.Column<long>(type: "bigint", nullable: true),
                    UsoAnteriorId = table.Column<long>(type: "bigint", nullable: true),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    Sd = table.Column<string>(type: "longtext", nullable: true),
                    FechaSalida = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: false),
                    Medio = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Modalidad = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CondicionStock = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CondicionFisica = table.Column<string>(type: "longtext", nullable: true),
                    ReceptorId = table.Column<long>(type: "bigint", nullable: true),
                    ReceptorExterno = table.Column<string>(type: "longtext", nullable: true),
                    Guia = table.Column<string>(type: "longtext", nullable: true),
                    Notas = table.Column<string>(type: "longtext", nullable: true),
                    FechaRecepcion = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: true),
                    RecibidoPorId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entrega", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Entrega_Dispositivo_AnteriorId",
                        column: x => x.AnteriorId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Empleado_ReceptorId",
                        column: x => x.ReceptorId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Linea_LineaId",
                        column: x => x.LineaId,
                        principalTable: "Linea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_UsoLineaEquipo_UsoAnteriorId",
                        column: x => x.UsoAnteriorId,
                        principalTable: "UsoLineaEquipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Usuario_RecibidoPorId",
                        column: x => x.RecibidoPorId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AsignacionDispositivo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    EntregaId = table.Column<long>(type: "bigint", nullable: false),
                    EmpleadoId = table.Column<long>(type: "bigint", nullable: false),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    Modalidad = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Desde = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: false),
                    Hasta = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionDispositivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionDispositivo_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionDispositivo_Empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionDispositivo_Entrega_EntregaId",
                        column: x => x.EntregaId,
                        principalTable: "Entrega",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_EntregaId",
                table: "Movimiento",
                column: "EntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_EntregaId",
                table: "Auditoria",
                column: "EntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDispositivo_DispositivoId_Desde",
                table: "AsignacionDispositivo",
                columns: new[] { "DispositivoId", "Desde" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDispositivo_EmpleadoId",
                table: "AsignacionDispositivo",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDispositivo_EntregaId",
                table: "AsignacionDispositivo",
                column: "EntregaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_AnteriorId",
                table: "Entrega",
                column: "AnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_DispositivoId",
                table: "Entrega",
                column: "DispositivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_EmpleadoId",
                table: "Entrega",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_FechaSalida",
                table: "Entrega",
                column: "FechaSalida");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_LineaId",
                table: "Entrega",
                column: "LineaId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_OperacionId_Fila",
                table: "Entrega",
                columns: new[] { "OperacionId", "Fila" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_ReceptorId",
                table: "Entrega",
                column: "ReceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_RecibidoPorId",
                table: "Entrega",
                column: "RecibidoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_UsoAnteriorId",
                table: "Entrega",
                column: "UsoAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_UsuarioId",
                table: "Entrega",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Entrega_EntregaId",
                table: "Auditoria",
                column: "EntregaId",
                principalTable: "Entrega",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_Entrega_EntregaId",
                table: "Movimiento",
                column: "EntregaId",
                principalTable: "Entrega",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Entrega_EntregaId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_Entrega_EntregaId",
                table: "Movimiento");

            migrationBuilder.DropTable(
                name: "AsignacionDispositivo");

            migrationBuilder.DropTable(
                name: "Entrega");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_EntregaId",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_EntregaId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "EntregaId",
                table: "Movimiento");

            migrationBuilder.DropColumn(
                name: "EntregaId",
                table: "Auditoria");
        }
    }
}
