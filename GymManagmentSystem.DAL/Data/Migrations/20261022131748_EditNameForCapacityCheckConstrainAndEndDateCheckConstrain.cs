using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagmentSystem.DAL.Data
{
    /// <inheritdoc />
    public partial class EditNameForCapacityCheckConstrainAndEndDateCheckConstrain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CapacityChech",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "EndDateChech",
                table: "Sessions");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "Sessions",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "Sessions",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions",
                sql: "Capacity Between 1 And 25");

            migrationBuilder.AddCheckConstraint(
                name: "EndDateCheck",
                table: "Sessions",
                sql: "EndDate > StartDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions");

            migrationBuilder.DropCheckConstraint(
                name: "EndDateCheck",
                table: "Sessions");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Sessions",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Sessions",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddCheckConstraint(
                name: "CapacityChech",
                table: "Sessions",
                sql: "Capacity Between 1 And 25");

            migrationBuilder.AddCheckConstraint(
                name: "EndDateChech",
                table: "Sessions",
                sql: "EndDate > StartDate");
        }
    }
}
