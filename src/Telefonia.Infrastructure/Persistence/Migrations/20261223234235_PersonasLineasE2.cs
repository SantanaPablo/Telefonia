using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PersonasLineasE2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClaveReintento",
                table: "Auditoria",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EmpleadoId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Huella",
                table: "Auditoria",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LineaId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PlanId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PrestadorId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Empleado",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Legajo = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Apellido = table.Column<string>(type: "longtext", nullable: false),
                    Correo = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Cargo = table.Column<string>(type: "longtext", nullable: true),
                    Sector = table.Column<string>(type: "longtext", nullable: true),
                    Base = table.Column<string>(type: "longtext", nullable: true),
                    Gerencia = table.Column<string>(type: "longtext", nullable: true),
                    Cabecera = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleado", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Linea",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Numero = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    EstadoServicio = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Linea", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Prestador",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestador", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AsignacionLinea",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    LineaId = table.Column<long>(type: "bigint", nullable: false),
                    Desde = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: false),
                    Hasta = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: true),
                    EmpleadoId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionLinea", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionLinea_Empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionLinea_Linea_LineaId",
                        column: x => x.LineaId,
                        principalTable: "Linea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UsoLineaEquipo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    LineaId = table.Column<long>(type: "bigint", nullable: false),
                    Desde = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: false),
                    Hasta = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: true),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: true),
                    EsEquipoPropio = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DescripcionEquipoPropio = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsoLineaEquipo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsoLineaEquipo_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsoLineaEquipo_Linea_LineaId",
                        column: x => x.LineaId,
                        principalTable: "Linea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanServicio",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    PrestadorId = table.Column<long>(type: "bigint", nullable: false),
                    NombreServicio = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanServicio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanServicio_Prestador_PrestadorId",
                        column: x => x.PrestadorId,
                        principalTable: "Prestador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LineaPlan",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    LineaId = table.Column<long>(type: "bigint", nullable: false),
                    Desde = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: false),
                    Hasta = table.Column<DateTime>(type: "datetime(6)", precision: 6, nullable: true),
                    PlanId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineaPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineaPlan_Linea_LineaId",
                        column: x => x.LineaId,
                        principalTable: "Linea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LineaPlan_PlanServicio_PlanId",
                        column: x => x.PlanId,
                        principalTable: "PlanServicio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_EmpleadoId",
                table: "Auditoria",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_LineaId",
                table: "Auditoria",
                column: "LineaId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_PlanId",
                table: "Auditoria",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_PrestadorId",
                table: "Auditoria",
                column: "PrestadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_UsuarioId_ClaveReintento",
                table: "Auditoria",
                columns: new[] { "UsuarioId", "ClaveReintento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionLinea_EmpleadoId",
                table: "AsignacionLinea",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionLinea_LineaId_Desde",
                table: "AsignacionLinea",
                columns: new[] { "LineaId", "Desde" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleado_Legajo",
                table: "Empleado",
                column: "Legajo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Linea_Numero",
                table: "Linea",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LineaPlan_LineaId_Desde",
                table: "LineaPlan",
                columns: new[] { "LineaId", "Desde" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LineaPlan_PlanId",
                table: "LineaPlan",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanServicio_PrestadorId",
                table: "PlanServicio",
                column: "PrestadorId");

            migrationBuilder.CreateIndex(
                name: "IX_UsoLineaEquipo_DispositivoId",
                table: "UsoLineaEquipo",
                column: "DispositivoId");

            migrationBuilder.CreateIndex(
                name: "IX_UsoLineaEquipo_LineaId_Desde",
                table: "UsoLineaEquipo",
                columns: new[] { "LineaId", "Desde" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Empleado_EmpleadoId",
                table: "Auditoria",
                column: "EmpleadoId",
                principalTable: "Empleado",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Linea_LineaId",
                table: "Auditoria",
                column: "LineaId",
                principalTable: "Linea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_PlanServicio_PlanId",
                table: "Auditoria",
                column: "PlanId",
                principalTable: "PlanServicio",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Prestador_PrestadorId",
                table: "Auditoria",
                column: "PrestadorId",
                principalTable: "Prestador",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Empleado_EmpleadoId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Linea_LineaId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_PlanServicio_PlanId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Prestador_PrestadorId",
                table: "Auditoria");

            migrationBuilder.DropTable(
                name: "AsignacionLinea");

            migrationBuilder.DropTable(
                name: "LineaPlan");

            migrationBuilder.DropTable(
                name: "UsoLineaEquipo");

            migrationBuilder.DropTable(
                name: "Empleado");

            migrationBuilder.DropTable(
                name: "PlanServicio");

            migrationBuilder.DropTable(
                name: "Linea");

            migrationBuilder.DropTable(
                name: "Prestador");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_EmpleadoId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_LineaId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_PlanId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_PrestadorId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_UsuarioId_ClaveReintento",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "ClaveReintento",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "Huella",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "LineaId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "PrestadorId",
                table: "Auditoria");
        }
    }
}
