using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Telefonia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReferenciasCierreE41 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sd",
                table: "Movimiento",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OperacionRecuperacionId",
                table: "IncidenteDispositivo",
                type: "char(36)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sd",
                table: "Movimiento");

            migrationBuilder.DropColumn(
                name: "OperacionRecuperacionId",
                table: "IncidenteDispositivo");
        }
    }
}
