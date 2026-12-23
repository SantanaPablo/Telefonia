using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InventarioE1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Auditoria_OperacionId",
                table: "Auditoria");

            migrationBuilder.AlterColumn<long>(
                name: "Referencia",
                table: "Auditoria",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "DispositivoId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MarcaId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ModeloId",
                table: "Auditoria",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Marca",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marca", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Modelo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    MarcaId = table.Column<long>(type: "bigint", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false),
                    Grupo = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modelo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modelo_Marca_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "Marca",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Dispositivo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ModeloId = table.Column<long>(type: "bigint", nullable: false),
                    ImeiPrincipal = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    ImeiSecundario = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Propietario = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    FechaClaro = table.Column<DateOnly>(type: "date", nullable: true),
                    CondicionStock = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CondicionFisica = table.Column<string>(type: "longtext", nullable: true),
                    EstadoOperativo = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    UsoPermitido = table.Column<byte>(type: "tinyint unsigned", nullable: true),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dispositivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dispositivo_Modelo_ModeloId",
                        column: x => x.ModeloId,
                        principalTable: "Modelo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Movimiento",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DispositivoId = table.Column<long>(type: "bigint", nullable: false),
                    OperacionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    FechaUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Tipo = table.Column<string>(type: "longtext", nullable: false),
                    Motivo = table.Column<string>(type: "longtext", nullable: true),
                    EstadoAnterior = table.Column<byte>(type: "tinyint unsigned", nullable: true),
                    EstadoNuevo = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Fila = table.Column<int>(type: "int", nullable: false),
                    ClaveReintento = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    Huella = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movimiento_Dispositivo_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimiento_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_DispositivoId",
                table: "Auditoria",
                column: "DispositivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_MarcaId",
                table: "Auditoria",
                column: "MarcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_ModeloId",
                table: "Auditoria",
                column: "ModeloId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_OperacionId",
                table: "Auditoria",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_EstadoOperativo_UsoPermitido",
                table: "Dispositivo",
                columns: new[] { "EstadoOperativo", "UsoPermitido" });

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_ImeiPrincipal",
                table: "Dispositivo",
                column: "ImeiPrincipal",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_ImeiSecundario",
                table: "Dispositivo",
                column: "ImeiSecundario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_ModeloId",
                table: "Dispositivo",
                column: "ModeloId");

            migrationBuilder.CreateIndex(
                name: "IX_Modelo_MarcaId",
                table: "Modelo",
                column: "MarcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_DispositivoId_FechaUtc",
                table: "Movimiento",
                columns: new[] { "DispositivoId", "FechaUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_OperacionId_Fila",
                table: "Movimiento",
                columns: new[] { "OperacionId", "Fila" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_UsuarioId_ClaveReintento",
                table: "Movimiento",
                columns: new[] { "UsuarioId", "ClaveReintento" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Dispositivo_DispositivoId",
                table: "Auditoria",
                column: "DispositivoId",
                principalTable: "Dispositivo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Marca_MarcaId",
                table: "Auditoria",
                column: "MarcaId",
                principalTable: "Marca",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoria_Modelo_ModeloId",
                table: "Auditoria",
                column: "ModeloId",
                principalTable: "Modelo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Dispositivo_DispositivoId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Marca_MarcaId",
                table: "Auditoria");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoria_Modelo_ModeloId",
                table: "Auditoria");

            migrationBuilder.DropTable(
                name: "Movimiento");

            migrationBuilder.DropTable(
                name: "Dispositivo");

            migrationBuilder.DropTable(
                name: "Modelo");

            migrationBuilder.DropTable(
                name: "Marca");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_DispositivoId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_MarcaId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_ModeloId",
                table: "Auditoria");

            migrationBuilder.DropIndex(
                name: "IX_Auditoria_OperacionId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "DispositivoId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "MarcaId",
                table: "Auditoria");

            migrationBuilder.DropColumn(
                name: "ModeloId",
                table: "Auditoria");

            migrationBuilder.AlterColumn<long>(
                name: "Referencia",
                table: "Auditoria",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_OperacionId",
                table: "Auditoria",
                column: "OperacionId",
                unique: true);
        }
    }
}
