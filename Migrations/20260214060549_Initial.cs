using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebExer.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admins_tab",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admins_tab", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "parents_tab",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parents_tab", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "streams_tab",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_streams_tab", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "professors_tab",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StreamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_professors_tab", x => x.Id);
                    table.ForeignKey(
                        name: "FK_professors_tab_streams_tab_StreamId",
                        column: x => x.StreamId,
                        principalTable: "streams_tab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "students_tab",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StreamId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students_tab", x => x.Id);
                    table.ForeignKey(
                        name: "FK_students_tab_parents_tab_ParentId",
                        column: x => x.ParentId,
                        principalTable: "parents_tab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_students_tab_streams_tab_StreamId",
                        column: x => x.StreamId,
                        principalTable: "streams_tab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_professors_tab_StreamId",
                table: "professors_tab",
                column: "StreamId");

            migrationBuilder.CreateIndex(
                name: "IX_students_tab_ParentId",
                table: "students_tab",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_students_tab_StreamId",
                table: "students_tab",
                column: "StreamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admins_tab");

            migrationBuilder.DropTable(
                name: "professors_tab");

            migrationBuilder.DropTable(
                name: "students_tab");

            migrationBuilder.DropTable(
                name: "parents_tab");

            migrationBuilder.DropTable(
                name: "streams_tab");
        }
    }
}
