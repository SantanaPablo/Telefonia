using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AccesoDirecto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activacion",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "CorreoVerificado",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "Recuperacion",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "Verificacion",
                table: "Usuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Activacion",
                table: "Usuario",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CorreoVerificado",
                table: "Usuario",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "Recuperacion",
                table: "Usuario",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Verificacion",
                table: "Usuario",
                type: "char(36)",
                nullable: true);
        }
    }
}
