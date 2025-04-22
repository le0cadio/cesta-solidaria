using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class RemoverCampoDescricao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatasAgendamento_SolicitacaoDoacao_SolicitacaoDoacaoId",
                table: "DatasAgendamento");

            migrationBuilder.DropColumn(
                name: "Atendida",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "DataAgendada",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "SolicitacaoDoacao");

            migrationBuilder.RenameColumn(
                name: "HoraInicio",
                table: "DatasAgendamento",
                newName: "HorarioInicio");

            migrationBuilder.RenameColumn(
                name: "HoraFim",
                table: "DatasAgendamento",
                newName: "HorarioFim");

            migrationBuilder.AlterColumn<string>(
                name: "NomeOng",
                table: "SolicitacaoDoacao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "SolicitacaoDoacaoId",
                table: "DatasAgendamento",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaSemana",
                table: "DatasAgendamento",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_DatasAgendamento_SolicitacaoDoacao_SolicitacaoDoacaoId",
                table: "DatasAgendamento",
                column: "SolicitacaoDoacaoId",
                principalTable: "SolicitacaoDoacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatasAgendamento_SolicitacaoDoacao_SolicitacaoDoacaoId",
                table: "DatasAgendamento");

            migrationBuilder.RenameColumn(
                name: "HorarioInicio",
                table: "DatasAgendamento",
                newName: "HoraInicio");

            migrationBuilder.RenameColumn(
                name: "HorarioFim",
                table: "DatasAgendamento",
                newName: "HoraFim");

            migrationBuilder.AlterColumn<string>(
                name: "NomeOng",
                table: "SolicitacaoDoacao",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Atendida",
                table: "SolicitacaoDoacao",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAgendada",
                table: "SolicitacaoDoacao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "SolicitacaoDoacao",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "SolicitacaoDoacaoId",
                table: "DatasAgendamento",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DiaSemana",
                table: "DatasAgendamento",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DatasAgendamento_SolicitacaoDoacao_SolicitacaoDoacaoId",
                table: "DatasAgendamento",
                column: "SolicitacaoDoacaoId",
                principalTable: "SolicitacaoDoacao",
                principalColumn: "Id");
        }
    }
}
