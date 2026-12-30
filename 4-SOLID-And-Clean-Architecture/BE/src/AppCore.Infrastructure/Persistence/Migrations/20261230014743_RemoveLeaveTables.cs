using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppCore.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261230014743_RemoveLeaveTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "leave_allocations");

        migrationBuilder.DropTable(
            name: "leave_requests");

        migrationBuilder.DropTable(
            name: "leave_types");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "leave_types",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                default_days = table.Column<int>(type: "int", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "leave_allocations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                leave_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                number_of_days = table.Column<int>(type: "int", nullable: false),
                period = table.Column<int>(type: "int", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_allocations", x => x.id);
                table.ForeignKey(
                    name: "fk_leave_allocations_leave_types_leave_type_id",
                    column: x => x.leave_type_id,
                    principalTable: "leave_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_leave_allocations_user_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "leave_requests",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                approved = table.Column<bool>(type: "bit", nullable: true),
                cancelled = table.Column<bool>(type: "bit", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                date_requested = table.Column<DateTime>(type: "datetime2", nullable: false),
                end_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                leave_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                request_comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_requests", x => x.id);
                table.ForeignKey(
                    name: "fk_leave_requests_leave_types_leave_type_id",
                    column: x => x.leave_type_id,
                    principalTable: "leave_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_leave_requests_user_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_leave_allocations_leave_type_id",
            table: "leave_allocations",
            column: "leave_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_allocations_user_id",
            table: "leave_allocations",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_requests_leave_type_id",
            table: "leave_requests",
            column: "leave_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_requests_user_id",
            table: "leave_requests",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_types_name",
            table: "leave_types",
            column: "name",
            unique: true);
    }
}
