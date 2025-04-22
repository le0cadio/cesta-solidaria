using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class AdicionarRelacionamentoUsuarioOng : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioOng",
                table: "SolicitacaoDoacao",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "UsuarioOng",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cnpj = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RazaoSocial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefone = table.Column<int>(type: "int", nullable: false),
                    Rua = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Complemento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Perfil = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioOng", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitacaoDoacao_UsuarioOng_IdUsuarioOng",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropTable(
                name: "UsuarioOng");

            migrationBuilder.DropIndex(
                name: "IX_SolicitacaoDoacao_IdUsuarioOng",
                table: "SolicitacaoDoacao");

            migrationBuilder.DropColumn(
                name: "IdUsuarioOng",
                table: "SolicitacaoDoacao");
        }
    }
}
