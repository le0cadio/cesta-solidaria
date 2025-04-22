using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class CriarTabelaSolicitacaoDoacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SolicitacoesDoacao",
                table: "SolicitacoesDoacao");

            migrationBuilder.RenameTable(
                name: "SolicitacoesDoacao",
                newName: "SolicitacaoDoacao");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SolicitacaoDoacao",
                table: "SolicitacaoDoacao",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SolicitacaoDoacao",
                table: "SolicitacaoDoacao");

            migrationBuilder.RenameTable(
                name: "SolicitacaoDoacao",
                newName: "SolicitacoesDoacao");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SolicitacoesDoacao",
                table: "SolicitacoesDoacao",
                column: "Id");
        }
    }
}
