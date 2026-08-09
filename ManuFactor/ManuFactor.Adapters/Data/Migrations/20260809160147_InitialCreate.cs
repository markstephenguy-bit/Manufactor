using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManuFactor.Adapters.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Extensions belong in the migration, not just docker/initdb/01-extensions.sql
            // (rev 115) - this is the mechanism prod actually depends on, works
            // identically regardless of how Postgres itself is hosted there.
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS ltree;");
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS vector;");

            migrationBuilder.CreateTable(
                name: "profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WindowsUsername = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Department = table.Column<string>(type: "text", nullable: true),
                    Role = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "data_port_proof",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByProfileId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_port_proof", x => x.Id);
                    table.ForeignKey(
                        name: "FK_data_port_proof_profiles_CreatedByProfileId",
                        column: x => x.CreatedByProfileId,
                        principalTable: "profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ContentType = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByProfileId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_profiles_CreatedByProfileId",
                        column: x => x.CreatedByProfileId,
                        principalTable: "profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_data_port_proof_CreatedByProfileId",
                table: "data_port_proof",
                column: "CreatedByProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_CreatedByProfileId",
                table: "documents",
                column: "CreatedByProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_profiles_WindowsUsername",
                table: "profiles",
                column: "WindowsUsername",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "data_port_proof");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "profiles");
        }
    }
}
