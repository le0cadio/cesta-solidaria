using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class AddTableOferta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OfertaDoacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCestaCompleta = table.Column<bool>(type: "bit", nullable: false),
                    QtdeCestas = table.Column<int>(type: "int", nullable: false),
                    TipoTransporte = table.Column<int>(type: "int", nullable: false),
                    DataAgendada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataConclusao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfertaDoacao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataAgendamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOferta = table.Column<int>(type: "int", nullable: false),
                    DataDisponivel = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataAgendamento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataAgendamento_OfertaDoacao_IdOferta",
                        column: x => x.IdOferta,
                        principalTable: "OfertaDoacao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemOferta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOferta = table.Column<int>(type: "int", nullable: false),
                    Alimento = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemOferta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemOferta_OfertaDoacao_IdOferta",
                        column: x => x.IdOferta,
                        principalTable: "OfertaDoacao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataAgendamento_IdOferta",
                table: "DataAgendamento",
                column: "IdOferta");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOferta_IdOferta",
                table: "ItemOferta",
                column: "IdOferta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataAgendamento");

            migrationBuilder.DropTable(
                name: "ItemOferta");

            migrationBuilder.DropTable(
                name: "OfertaDoacao");
        }
    }
}
