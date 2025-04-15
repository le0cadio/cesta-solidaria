using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class Update00TableOferta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataAgendamento_OfertaDoacao_IdOferta",
                table: "DataAgendamento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataAgendamento",
                table: "DataAgendamento");

            migrationBuilder.RenameTable(
                name: "DataAgendamento",
                newName: "DataAgendamentoOferta");

            migrationBuilder.RenameIndex(
                name: "IX_DataAgendamento_IdOferta",
                table: "DataAgendamentoOferta",
                newName: "IX_DataAgendamentoOferta_IdOferta");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataAgendamentoOferta",
                table: "DataAgendamentoOferta",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataAgendamentoOferta_OfertaDoacao_IdOferta",
                table: "DataAgendamentoOferta",
                column: "IdOferta",
                principalTable: "OfertaDoacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataAgendamentoOferta_OfertaDoacao_IdOferta",
                table: "DataAgendamentoOferta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataAgendamentoOferta",
                table: "DataAgendamentoOferta");

            migrationBuilder.RenameTable(
                name: "DataAgendamentoOferta",
                newName: "DataAgendamento");

            migrationBuilder.RenameIndex(
                name: "IX_DataAgendamentoOferta_IdOferta",
                table: "DataAgendamento",
                newName: "IX_DataAgendamento_IdOferta");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataAgendamento",
                table: "DataAgendamento",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataAgendamento_OfertaDoacao_IdOferta",
                table: "DataAgendamento",
                column: "IdOferta",
                principalTable: "OfertaDoacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
