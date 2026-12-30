using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppCore.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227075712_AddUserAuditColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "created_at",
            table: "users",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<Guid>(
            name: "created_by",
            table: "users",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "updated_at",
            table: "users",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<Guid>(
            name: "updated_by",
            table: "users",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000001"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000002"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000003"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000004"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000005"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000006"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000007"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000008"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000009"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000010"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000011"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000012"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000013"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000014"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000015"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000016"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000017"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000018"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000019"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000020"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000021"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000022"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000023"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000024"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000025"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000026"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000027"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000028"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000029"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000030"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000031"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000032"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000033"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000034"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000035"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000036"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000037"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000038"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000039"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000040"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000041"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000042"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000043"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000044"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000045"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000046"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000047"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000048"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000049"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000050"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000051"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000052"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000053"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000054"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000055"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000056"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000057"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000058"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000059"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000060"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000061"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000062"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000063"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000064"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000065"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000066"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000067"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000068"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000069"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000070"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000071"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000072"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000073"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000074"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000075"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000076"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000077"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000078"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000079"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000080"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000081"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000082"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000083"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000084"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000085"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000086"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000087"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000088"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000089"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000090"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000091"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000092"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000093"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000094"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000095"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000096"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000097"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000098"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000099"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

        migrationBuilder.UpdateData(
            table: "users",
            keyColumn: "id",
            keyValue: new Guid("00000000-0000-0000-0001-000000000100"),
            columns: new[] { "created_at", "created_by", "updated_at", "updated_by" },
            values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "created_at",
            table: "users");

        migrationBuilder.DropColumn(
            name: "created_by",
            table: "users");

        migrationBuilder.DropColumn(
            name: "updated_at",
            table: "users");

        migrationBuilder.DropColumn(
            name: "updated_by",
            table: "users");
    }
}
