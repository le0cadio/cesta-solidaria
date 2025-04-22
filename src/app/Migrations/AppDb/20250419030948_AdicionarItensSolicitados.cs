using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class AdicionarItensSolicitados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitacaoDoacao_UsuarioOng_IdUsuarioOng",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropIndex(
                name: "IX_SolicitacaoDoacao_IdUsuarioOng",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "IdUsuarioOng",
                table: "SolicitacaoDoacao");

            migrationBuilder.AddColumn<string>(
                name: "ItensSolicitados",
                table: "SolicitacaoDoacao",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItensSolicitados",
                table: "SolicitacaoDoacao");

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioOng",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitacaoDoacao_IdUsuarioOng",
                table: "SolicitacaoDoacao",
                column: "IdUsuarioOng");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitacaoDoacao_UsuarioOng_IdUsuarioOng",
                table: "SolicitacaoDoacao",
                column: "IdUsuarioOng",
                principalTable: "UsuarioOng",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
