using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RM550366.Data.Migrations
{
    /// <inheritdoc />
    public partial class migration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MECANICO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    NOME = table.Column<string>(type: "NVARCHAR2(80)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MECANICO", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ORDEM_SERVICO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    INICIO = table.Column<DateTime>(type: "TIMESTAMP(6)", nullable: false),
                    PREVISAO_ENTREGA = table.Column<DateTime>(type: "TIMESTAMP(6)", nullable: false),
                    MECANICO_ID = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    DESCRICAO = table.Column<string>(type: "NVARCHAR2(80)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ORDEM_SERVICO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ORDEM_SERVICO_MECANICO_MECANICO_ID",
                        column: x => x.MECANICO_ID,
                        principalTable: "MECANICO",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ORDEM_SERVICO_MECANICO_ID",
                table: "ORDEM_SERVICO",
                column: "MECANICO_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ORDEM_SERVICO");

            migrationBuilder.DropTable(
                name: "MECANICO");
        }
    }
}
