using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261226050912_UpdateLeaveUserAndAuditColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "requesting_employee_id",
            table: "leave_allocations",
            newName: "user_id");

        migrationBuilder.AddColumn<Guid>(
            name: "created_by",
            table: "leave_types",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "updated_by",
            table: "leave_types",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "created_by",
            table: "leave_requests",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "updated_by",
            table: "leave_requests",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "user_id",
            table: "leave_requests",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "created_by",
            table: "leave_allocations",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "updated_by",
            table: "leave_allocations",
            type: "uniqueidentifier",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "created_by",
            table: "leave_types");

        migrationBuilder.DropColumn(
            name: "updated_by",
            table: "leave_types");

        migrationBuilder.DropColumn(
            name: "created_by",
            table: "leave_requests");

        migrationBuilder.DropColumn(
            name: "updated_by",
            table: "leave_requests");

        migrationBuilder.DropColumn(
            name: "user_id",
            table: "leave_requests");

        migrationBuilder.DropColumn(
            name: "created_by",
            table: "leave_allocations");

        migrationBuilder.DropColumn(
            name: "updated_by",
            table: "leave_allocations");

        migrationBuilder.RenameColumn(
            name: "user_id",
            table: "leave_allocations",
            newName: "requesting_employee_id");
    }
}
