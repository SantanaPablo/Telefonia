using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InicioE0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Legajo = table.Column<string>(type: "longtext", nullable: false),
                    LegajoNormalizado = table.Column<string>(type: "varchar(768)", maxLength: 768, nullable: false, collation: "utf8mb4_bin"),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Correo = table.Column<string>(type: "longtext", nullable: false),
                    CorreoNormalizado = table.Column<string>(type: "varchar(768)", maxLength: 768, nullable: false, collation: "utf8mb4_bin"),
                    RolId = table.Column<long>(type: "bigint", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CorreoVerificado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true),
                    Fallos = table.Column<int>(type: "int", nullable: false),
                    BloqueoHasta = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Activacion = table.Column<Guid>(type: "char(36)", nullable: true),
                    Recuperacion = table.Column<Guid>(type: "char(36)", nullable: true),
                    Verificacion = table.Column<Guid>(type: "char(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: true),
                    RegistradoUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Modulo = table.Column<string>(type: "longtext", nullable: false),
                    Accion = table.Column<string>(type: "longtext", nullable: false),
                    Referencia = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Auditoria_Usuario_Referencia",
                        column: x => x.Referencia,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Auditoria_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EventoAcceso",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: true),
                    RegistradoUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Evento = table.Column<string>(type: "longtext", nullable: false),
                    Resultado = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoAcceso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventoAcceso_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Sesion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    InicioUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ActividadUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Revocada = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sesion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sesion_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AuditoriaDetalle",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AuditoriaId = table.Column<long>(type: "bigint", nullable: false),
                    Campo = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    Antes = table.Column<string>(type: "longtext", nullable: true),
                    Despues = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditoriaDetalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditoriaDetalle_Auditoria_AuditoriaId",
                        column: x => x.AuditoriaId,
                        principalTable: "Auditoria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1L, "Administrador" },
                    { 2L, "Operador" },
                    { 3L, "Consulta" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_OperacionId",
                table: "Auditoria",
                column: "OperacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_Referencia",
                table: "Auditoria",
                column: "Referencia");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_RegistradoUtc",
                table: "Auditoria",
                column: "RegistradoUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_UsuarioId",
                table: "Auditoria",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriaDetalle_AuditoriaId",
                table: "AuditoriaDetalle",
                column: "AuditoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_EventoAcceso_RegistradoUtc",
                table: "EventoAcceso",
                column: "RegistradoUtc");

            migrationBuilder.CreateIndex(
                name: "IX_EventoAcceso_UsuarioId",
                table: "EventoAcceso",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Nombre",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sesion_UsuarioId_Revocada",
                table: "Sesion",
                columns: new[] { "UsuarioId", "Revocada" });

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_CorreoNormalizado",
                table: "Usuario",
                column: "CorreoNormalizado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_LegajoNormalizado",
                table: "Usuario",
                column: "LegajoNormalizado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_RolId",
                table: "Usuario",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditoriaDetalle");

            migrationBuilder.DropTable(
                name: "EventoAcceso");

            migrationBuilder.DropTable(
                name: "Sesion");

            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Rol");
        }
    }
}
