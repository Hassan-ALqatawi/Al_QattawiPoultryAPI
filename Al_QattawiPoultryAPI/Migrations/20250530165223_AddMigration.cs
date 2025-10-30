using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Al_QattawiPoultryAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "P256Dh",
                table: "PushSubscriptions",
                newName: "P256DH");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "P256DH",
                table: "PushSubscriptions",
                newName: "P256Dh");
        }
    }
}
