using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GCRACHAS.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriarUsuarioPadrao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO Usuario
(
    Id,
    Login,
    Foto,
    Email,
    Senha,
    DataCriacao,
    IdPessoa
)
SELECT
    'A4C4F3C4-0F76-4B56-94B6-0F39E2E5D001',
    'admin',
    '',
    'admin@empresa.com',
    'e10adc3949ba59abbe56e057f20f883e',
    '2026-07-01T00:00:00Z',
    NULL
WHERE NOT EXISTS
(
    SELECT 1
    FROM Usuario
    WHERE Login = 'admin'
);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM Usuario
WHERE Login = 'admin';
");
        }
    }
}
