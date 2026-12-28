using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227074734_AddLeaveUserForeignKeys : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "ix_leave_requests_user_id",
            table: "leave_requests",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_allocations_user_id",
            table: "leave_allocations",
            column: "user_id");

        migrationBuilder.AddForeignKey(
            name: "fk_leave_allocations_user_user_id",
            table: "leave_allocations",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_leave_requests_user_user_id",
            table: "leave_requests",
            column: "user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_leave_allocations_user_user_id",
            table: "leave_allocations");

        migrationBuilder.DropForeignKey(
            name: "fk_leave_requests_user_user_id",
            table: "leave_requests");

        migrationBuilder.DropIndex(
            name: "ix_leave_requests_user_id",
            table: "leave_requests");

        migrationBuilder.DropIndex(
            name: "ix_leave_allocations_user_id",
            table: "leave_allocations");
    }
}
