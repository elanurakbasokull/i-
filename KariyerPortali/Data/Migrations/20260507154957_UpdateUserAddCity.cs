using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KariyerPortali.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserAddCity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfilePicture",
                table: "AspNetUsers",
                newName: "City");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "City",
                table: "AspNetUsers",
                newName: "ProfilePicture");
        }
    }
}
