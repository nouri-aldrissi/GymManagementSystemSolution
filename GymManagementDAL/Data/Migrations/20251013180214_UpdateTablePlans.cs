using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTablePlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationInDaysCheck",
                table: "Plans");

            migrationBuilder.RenameColumn(
                name: "DurationInDays",
                table: "Plans",
                newName: "DurationDays");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationDaysCheck",
                table: "Plans",
                sql: "DurationDays BETWEEN 1 AND 365");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "PlanDurationDaysCheck",
                table: "Plans");

            migrationBuilder.RenameColumn(
                name: "DurationDays",
                table: "Plans",
                newName: "DurationInDays");

            migrationBuilder.AddCheckConstraint(
                name: "PlanDurationInDaysCheck",
                table: "Plans",
                sql: "DurationInDays BETWEEN 1 AND 365");
        }
    }
}
