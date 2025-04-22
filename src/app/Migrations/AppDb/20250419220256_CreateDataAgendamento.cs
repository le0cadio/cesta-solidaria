using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class CreateDataAgendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataAgendada",
                table: "SolicitacaoDoacao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataConclusao",
                table: "SolicitacaoDoacao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCestaCompleta",
                table: "SolicitacaoDoacao",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "QtdeCestas",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TipoTransporte",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "DatasAgendamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFim = table.Column<TimeSpan>(type: "time", nullable: false),
                    SolicitacaoDoacaoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatasAgendamento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DatasAgendamento_SolicitacaoDoacao_SolicitacaoDoacaoId",
                        column: x => x.SolicitacaoDoacaoId,
                        principalTable: "SolicitacaoDoacao",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DatasAgendamento_SolicitacaoDoacaoId",
                table: "DatasAgendamento",
                column: "SolicitacaoDoacaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatasAgendamento");

            migrationBuilder.DropColumn(
                name: "DataAgendada",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "DataConclusao",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "IsCestaCompleta",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "QtdeCestas",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "TipoTransporte",
                table: "SolicitacaoDoacao");
        }
    }
}
