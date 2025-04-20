using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDataAgendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataDisponivel",
                table: "DataAgendamentoOferta");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Data",
                table: "DataAgendamentoOferta",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "Horario",
                table: "DataAgendamentoOferta",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Data",
                table: "DataAgendamentoOferta");

            migrationBuilder.DropColumn(
                name: "Horario",
                table: "DataAgendamentoOferta");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataDisponivel",
                table: "DataAgendamentoOferta",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
