using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciadorDeLivro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlterarCapaLivroParaUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "CapaLivro", table: "Livros");
            migrationBuilder.AddColumn<string>(name: "CapaLivro", table: "Livros",
                type: "nvarchar(2048)", maxLength: 2048, nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "CapaLivro", table: "Livros");
            migrationBuilder.AddColumn<byte[]>(name: "CapaLivro", table: "Livros",
                type: "varbinary(max)", nullable: true);
        }
    }
}
