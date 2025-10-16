using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddressUpdet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "State",
                table: "Trainers",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Members",
                newName: "Street");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Trainers",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Members",
                newName: "State");
        }
    }
}
