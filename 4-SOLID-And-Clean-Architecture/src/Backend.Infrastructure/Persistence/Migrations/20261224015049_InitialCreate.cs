using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224015049_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "asp_net_roles",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                normalized_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "leave_types",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                default_days = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                email = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                date_of_birth = table.Column<DateTime>(type: "datetime2", nullable: true),
                gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                receive_news_letters = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_role_claims",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_role_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_asp_net_role_claims_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "asp_net_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "leave_allocations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                number_of_days = table.Column<int>(type: "int", nullable: false),
                period = table.Column<int>(type: "int", nullable: false),
                requesting_employee_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                leave_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_allocations", x => x.id);
                table.ForeignKey(
                    name: "fk_leave_allocations_leave_types_leave_type_id",
                    column: x => x.leave_type_id,
                    principalTable: "leave_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "leave_requests",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                end_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                date_requested = table.Column<DateTime>(type: "datetime2", nullable: false),
                request_comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                approved = table.Column<bool>(type: "bit", nullable: true),
                cancelled = table.Column<bool>(type: "bit", nullable: false),
                leave_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leave_requests", x => x.id);
                table.ForeignKey(
                    name: "fk_leave_requests_leave_types_leave_type_id",
                    column: x => x.leave_type_id,
                    principalTable: "leave_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                normalized_user_name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                email = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                normalized_email = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                email_confirmed = table.Column<bool>(type: "bit", nullable: false),
                password_hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                security_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                phone_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                phone_number_confirmed = table.Column<bool>(type: "bit", nullable: false),
                two_factor_enabled = table.Column<bool>(type: "bit", nullable: false),
                lockout_end = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                lockout_enabled = table.Column<bool>(type: "bit", nullable: false),
                access_failed_count = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_users", x => x.id);
                table.ForeignKey(
                    name: "fk_asp_net_users_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_user_claims",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_user_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_asp_net_user_claims_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalTable: "asp_net_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_user_logins",
            columns: table => new
            {
                login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                provider_key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                provider_display_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_user_logins", x => new { x.login_provider, x.provider_key });
                table.ForeignKey(
                    name: "fk_asp_net_user_logins_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalTable: "asp_net_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_user_roles",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_user_roles", x => new { x.user_id, x.role_id });
                table.ForeignKey(
                    name: "fk_asp_net_user_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "asp_net_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_asp_net_user_roles_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalTable: "asp_net_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "asp_net_user_tokens",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_asp_net_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                table.ForeignKey(
                    name: "fk_asp_net_user_tokens_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalTable: "asp_net_users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "asp_net_roles",
            columns: new[] { "id", "concurrency_stamp", "name", "normalized_name" },
            values: new object[] { new Guid("00000000-0000-0000-0002-000000000001"), "00000000-0000-0000-0002-000000000001", "Admin", "ADMIN" });

        migrationBuilder.InsertData(
            table: "users",
            columns: new[] { "id", "address", "date_of_birth", "email", "gender", "name", "receive_news_letters" },
            values: new object[,]
            {
                { new Guid("00000000-0000-0000-0001-000000000001"), "서울특별시", new DateTime(1989, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test1@mail.com", "Female", "김아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000002"), "경기도 안성시", new DateTime(1990, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test2@mail.com", "Female", "최아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000003"), "부산광역시", new DateTime(1995, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test3@mail.com", "Male", "박아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000004"), "경기도 수원시", new DateTime(1987, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test4@mail.com", "Male", "우아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000005"), "강원도 춘천시", new DateTime(1995, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test5@mail.com", "Female", "강아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000006"), "인천광역시", new DateTime(1988, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "test6@mail.com", "Male", "오아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000007"), "충청북도 청주시", new DateTime(1983, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "test7@mail.com", "Male", "연아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000008"), "대구광역시", new DateTime(1998, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "test8@mail.com", "Female", "유아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000009"), "전라북도 전주시", new DateTime(1990, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "test9@mail.com", "Male", "한아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000010"), "경상남도 창원시", new DateTime(1997, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "test10@mail.com", "Male", "이아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000011"), "광주광역시", new DateTime(1990, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "test11@mail.com", "Female", "차아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000012"), "제주특별자치도 제주시", new DateTime(1987, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "test12@mail.com", "Female", "초아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000013"), "제주특별자치도 서귀포시", new DateTime(2000, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test13@mail.com", "Male", "차아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000014"), "울산광역시", new DateTime(1997, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "test14@mail.com", "Male", "도아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000015"), "충청남도 천안시", new DateTime(1999, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "test15@mail.com", "Female", "배아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000016"), "제주특별자치도 제주시", new DateTime(1994, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test16@mail.com", "Female", "김아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000017"), "인천광역시", new DateTime(1988, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test17@mail.com", "Male", "채아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000018"), "인천광역시", new DateTime(1991, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test18@mail.com", "Female", "강아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000019"), "경기도 용인시", new DateTime(1992, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "test19@mail.com", "Female", "우아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000020"), "대구광역시", new DateTime(2002, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "test20@mail.com", "Male", "봉아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000021"), "대전광역시", new DateTime(1983, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test21@mail.com", "Female", "설아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000022"), "경상북도 포항시", new DateTime(1986, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test22@mail.com", "Female", "황아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000023"), "경상북도 포항시", new DateTime(1987, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "test23@mail.com", "Male", "현아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000024"), "경기도 고양시", new DateTime(1987, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test24@mail.com", "Male", "윤아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000025"), "경기도 안성시", new DateTime(1982, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "test25@mail.com", "Male", "진아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000026"), "충청남도 천안시", new DateTime(2000, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test26@mail.com", "Male", "곽아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000027"), "충청북도 청주시", new DateTime(1998, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "test27@mail.com", "Male", "염아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000028"), "경기도 파주시", new DateTime(1981, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test28@mail.com", "Male", "편아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000029"), "서울특별시", new DateTime(1992, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "test29@mail.com", "Female", "마아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000030"), "인천광역시", new DateTime(1983, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "test30@mail.com", "Female", "성아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000031"), "대전광역시", new DateTime(1985, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test31@mail.com", "Other", "곽아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000032"), "광주광역시", new DateTime(1983, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test32@mail.com", "Female", "용아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000033"), "경기도 고양시", new DateTime(1985, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "test33@mail.com", "Other", "왕아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000034"), "전라북도 전주시", new DateTime(1983, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "test34@mail.com", "Male", "민아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000035"), "광주광역시", new DateTime(1982, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "test35@mail.com", "Other", "장아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000036"), "경기도 파주시", new DateTime(1995, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "test36@mail.com", "Female", "곽아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000037"), "경상남도 창원시", new DateTime(1997, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "test37@mail.com", "Female", "배아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000038"), "경기도 고양시", new DateTime(1994, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "test38@mail.com", "Male", "황아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000039"), "경상북도 포항시", new DateTime(1997, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "test39@mail.com", "Male", "유아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000040"), "경기도 수원시", new DateTime(1982, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test40@mail.com", "Male", "엄아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000041"), "강원도 강릉시", new DateTime(1986, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test41@mail.com", "Female", "제아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000042"), "경기도 파주시", new DateTime(1986, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "test42@mail.com", "Male", "봉아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000043"), "제주특별자치도 서귀포시", new DateTime(1981, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "test43@mail.com", "Male", "예아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000044"), "경기도 파주시", new DateTime(1983, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test44@mail.com", "Female", "손아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000045"), "충청남도 천안시", new DateTime(1994, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test45@mail.com", "Male", "임아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000046"), "세종특별자치시", new DateTime(2000, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "test46@mail.com", "Other", "이아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000047"), "경기도 안성시", new DateTime(1995, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test47@mail.com", "Other", "염아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000048"), "제주특별자치도 서귀포시", new DateTime(1992, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "test48@mail.com", "Male", "설아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000049"), "울산광역시", new DateTime(1997, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "test49@mail.com", "Male", "위아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000050"), "부산광역시", new DateTime(1998, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "test50@mail.com", "Female", "윤아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000051"), "대전광역시", new DateTime(1996, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "test51@mail.com", "Other", "윤아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000052"), "전라북도 전주시", new DateTime(1982, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test52@mail.com", "Male", "심아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000053"), "전라북도 전주시", new DateTime(1999, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "test53@mail.com", "Male", "한아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000054"), "광주광역시", new DateTime(1988, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "test54@mail.com", "Male", "진아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000055"), "전라북도 전주시", new DateTime(1989, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test55@mail.com", "Male", "임아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000056"), "경기도 용인시", new DateTime(1982, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test56@mail.com", "Male", "명아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000057"), "제주특별자치도 제주시", new DateTime(1987, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test57@mail.com", "Male", "홍아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000058"), "경상남도 창원시", new DateTime(2000, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test58@mail.com", "Female", "사아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000059"), "경기도 수원시", new DateTime(1984, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "test59@mail.com", "Female", "신아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000060"), "경기도 수원시", new DateTime(1986, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test60@mail.com", "Female", "백아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000061"), "부산광역시", new DateTime(1988, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "test61@mail.com", "Male", "용아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000062"), "제주특별자치도 제주시", new DateTime(1984, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "test62@mail.com", "Female", "홍아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000063"), "부산광역시", new DateTime(1980, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "test63@mail.com", "Other", "보아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000064"), "경기도 용인시", new DateTime(1998, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test64@mail.com", "Male", "소아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000065"), "경기도 용인시", new DateTime(1981, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test65@mail.com", "Male", "황아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000066"), "대전광역시", new DateTime(1993, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "test66@mail.com", "Other", "전아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000067"), "경기도 파주시", new DateTime(1985, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test67@mail.com", "Female", "문아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000068"), "강원도 강릉시", new DateTime(1987, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "test68@mail.com", "Male", "신아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000069"), "울산광역시", new DateTime(1994, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test69@mail.com", "Male", "남아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000070"), "경기도 안성시", new DateTime(1988, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "test70@mail.com", "Male", "차아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000071"), "대전광역시", new DateTime(1997, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test71@mail.com", "Female", "권아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000072"), "경기도 고양시", new DateTime(1988, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "test72@mail.com", "Male", "탁아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000073"), "제주특별자치도 제주시", new DateTime(1996, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "test73@mail.com", "Male", "제아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000074"), "대구광역시", new DateTime(1996, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "test74@mail.com", "Male", "사아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000075"), "경기도 성남시", new DateTime(1990, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test75@mail.com", "Female", "봉아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000076"), "광주광역시", new DateTime(2001, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test76@mail.com", "Female", "염아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000077"), "경기도 안성시", new DateTime(2001, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "test77@mail.com", "Female", "문아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000078"), "전라남도 목포시", new DateTime(1980, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test78@mail.com", "Male", "백아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000079"), "제주특별자치도 서귀포시", new DateTime(1994, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "test79@mail.com", "Male", "부아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000080"), "대구광역시", new DateTime(1982, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "test80@mail.com", "Female", "봉아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000081"), "서울특별시", new DateTime(1987, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test81@mail.com", "Female", "유아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000082"), "경상북도 포항시", new DateTime(1995, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test82@mail.com", "Female", "임아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000083"), "경상북도 포항시", new DateTime(2002, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "test83@mail.com", "Male", "표아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000084"), "충청북도 청주시", new DateTime(1983, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "test84@mail.com", "Female", "문아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000085"), "강원도 춘천시", new DateTime(1997, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "test85@mail.com", "Female", "황아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000086"), "충청북도 청주시", new DateTime(1997, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test86@mail.com", "Female", "석아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000087"), "세종특별자치시", new DateTime(1997, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "test87@mail.com", "Female", "길아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000088"), "대구광역시", new DateTime(1988, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "test88@mail.com", "Male", "편아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000089"), "광주광역시", new DateTime(1987, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test89@mail.com", "Female", "진아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000090"), "경기도 고양시", new DateTime(1992, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test90@mail.com", "Male", "허아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000091"), "전라북도 전주시", new DateTime(1993, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "test91@mail.com", "Male", "추아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000092"), "경기도 성남시", new DateTime(1980, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "test92@mail.com", "Male", "연아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000093"), "세종특별자치시", new DateTime(1993, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "test93@mail.com", "Female", "옥아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000094"), "경상남도 창원시", new DateTime(1988, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "test94@mail.com", "Male", "최아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000095"), "경기도 안성시", new DateTime(1985, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "test95@mail.com", "Female", "은아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000096"), "강원도 춘천시", new DateTime(2001, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "test96@mail.com", "Male", "예아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000097"), "경기도 안성시", new DateTime(1988, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "test97@mail.com", "Female", "허아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000098"), "충청남도 천안시", new DateTime(1993, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "test98@mail.com", "Female", "한아무개", true },
                { new Guid("00000000-0000-0000-0001-000000000099"), "부산광역시", new DateTime(1991, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "test99@mail.com", "Female", "장아무개", false },
                { new Guid("00000000-0000-0000-0001-000000000100"), "광주광역시", new DateTime(1987, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "test100@mail.com", "Female", "박아무개", true }
            });

        migrationBuilder.InsertData(
            table: "asp_net_users",
            columns: new[] { "id", "access_failed_count", "concurrency_stamp", "email", "email_confirmed", "lockout_enabled", "lockout_end", "normalized_email", "normalized_user_name", "password_hash", "phone_number", "phone_number_confirmed", "security_stamp", "two_factor_enabled", "user_id", "user_name" },
            values: new object[,]
            {
                { new Guid("00000000-0000-0000-0001-000000000001"), 0, "00000000-0000-0000-0001-000000000001", "test1@mail.com", true, true, null, "TEST1@MAIL.COM", "TEST1@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0001", false, "00000000000000000001000000000001", false, new Guid("00000000-0000-0000-0001-000000000001"), "test1@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000002"), 0, "00000000-0000-0000-0001-000000000002", "test2@mail.com", true, true, null, "TEST2@MAIL.COM", "TEST2@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0002", false, "00000000000000000001000000000002", false, new Guid("00000000-0000-0000-0001-000000000002"), "test2@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000003"), 0, "00000000-0000-0000-0001-000000000003", "test3@mail.com", true, true, null, "TEST3@MAIL.COM", "TEST3@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0003", false, "00000000000000000001000000000003", false, new Guid("00000000-0000-0000-0001-000000000003"), "test3@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000004"), 0, "00000000-0000-0000-0001-000000000004", "test4@mail.com", true, true, null, "TEST4@MAIL.COM", "TEST4@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0004", false, "00000000000000000001000000000004", false, new Guid("00000000-0000-0000-0001-000000000004"), "test4@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000005"), 0, "00000000-0000-0000-0001-000000000005", "test5@mail.com", true, true, null, "TEST5@MAIL.COM", "TEST5@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0005", false, "00000000000000000001000000000005", false, new Guid("00000000-0000-0000-0001-000000000005"), "test5@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000006"), 0, "00000000-0000-0000-0001-000000000006", "test6@mail.com", true, true, null, "TEST6@MAIL.COM", "TEST6@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0006", false, "00000000000000000001000000000006", false, new Guid("00000000-0000-0000-0001-000000000006"), "test6@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000007"), 0, "00000000-0000-0000-0001-000000000007", "test7@mail.com", true, true, null, "TEST7@MAIL.COM", "TEST7@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0007", false, "00000000000000000001000000000007", false, new Guid("00000000-0000-0000-0001-000000000007"), "test7@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000008"), 0, "00000000-0000-0000-0001-000000000008", "test8@mail.com", true, true, null, "TEST8@MAIL.COM", "TEST8@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0008", false, "00000000000000000001000000000008", false, new Guid("00000000-0000-0000-0001-000000000008"), "test8@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000009"), 0, "00000000-0000-0000-0001-000000000009", "test9@mail.com", true, true, null, "TEST9@MAIL.COM", "TEST9@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0009", false, "00000000000000000001000000000009", false, new Guid("00000000-0000-0000-0001-000000000009"), "test9@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000010"), 0, "00000000-0000-0000-0001-000000000010", "test10@mail.com", true, true, null, "TEST10@MAIL.COM", "TEST10@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0010", false, "00000000000000000001000000000010", false, new Guid("00000000-0000-0000-0001-000000000010"), "test10@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000011"), 0, "00000000-0000-0000-0001-000000000011", "test11@mail.com", true, true, null, "TEST11@MAIL.COM", "TEST11@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0011", false, "00000000000000000001000000000011", false, new Guid("00000000-0000-0000-0001-000000000011"), "test11@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000012"), 0, "00000000-0000-0000-0001-000000000012", "test12@mail.com", true, true, null, "TEST12@MAIL.COM", "TEST12@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0012", false, "00000000000000000001000000000012", false, new Guid("00000000-0000-0000-0001-000000000012"), "test12@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000013"), 0, "00000000-0000-0000-0001-000000000013", "test13@mail.com", true, true, null, "TEST13@MAIL.COM", "TEST13@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0013", false, "00000000000000000001000000000013", false, new Guid("00000000-0000-0000-0001-000000000013"), "test13@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000014"), 0, "00000000-0000-0000-0001-000000000014", "test14@mail.com", true, true, null, "TEST14@MAIL.COM", "TEST14@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0014", false, "00000000000000000001000000000014", false, new Guid("00000000-0000-0000-0001-000000000014"), "test14@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000015"), 0, "00000000-0000-0000-0001-000000000015", "test15@mail.com", true, true, null, "TEST15@MAIL.COM", "TEST15@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0015", false, "00000000000000000001000000000015", false, new Guid("00000000-0000-0000-0001-000000000015"), "test15@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000016"), 0, "00000000-0000-0000-0001-000000000016", "test16@mail.com", true, true, null, "TEST16@MAIL.COM", "TEST16@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0016", false, "00000000000000000001000000000016", false, new Guid("00000000-0000-0000-0001-000000000016"), "test16@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000017"), 0, "00000000-0000-0000-0001-000000000017", "test17@mail.com", true, true, null, "TEST17@MAIL.COM", "TEST17@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0017", false, "00000000000000000001000000000017", false, new Guid("00000000-0000-0000-0001-000000000017"), "test17@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000018"), 0, "00000000-0000-0000-0001-000000000018", "test18@mail.com", true, true, null, "TEST18@MAIL.COM", "TEST18@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0018", false, "00000000000000000001000000000018", false, new Guid("00000000-0000-0000-0001-000000000018"), "test18@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000019"), 0, "00000000-0000-0000-0001-000000000019", "test19@mail.com", true, true, null, "TEST19@MAIL.COM", "TEST19@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0019", false, "00000000000000000001000000000019", false, new Guid("00000000-0000-0000-0001-000000000019"), "test19@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000020"), 0, "00000000-0000-0000-0001-000000000020", "test20@mail.com", true, true, null, "TEST20@MAIL.COM", "TEST20@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0020", false, "00000000000000000001000000000020", false, new Guid("00000000-0000-0000-0001-000000000020"), "test20@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000021"), 0, "00000000-0000-0000-0001-000000000021", "test21@mail.com", true, true, null, "TEST21@MAIL.COM", "TEST21@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0021", false, "00000000000000000001000000000021", false, new Guid("00000000-0000-0000-0001-000000000021"), "test21@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000022"), 0, "00000000-0000-0000-0001-000000000022", "test22@mail.com", true, true, null, "TEST22@MAIL.COM", "TEST22@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0022", false, "00000000000000000001000000000022", false, new Guid("00000000-0000-0000-0001-000000000022"), "test22@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000023"), 0, "00000000-0000-0000-0001-000000000023", "test23@mail.com", true, true, null, "TEST23@MAIL.COM", "TEST23@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0023", false, "00000000000000000001000000000023", false, new Guid("00000000-0000-0000-0001-000000000023"), "test23@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000024"), 0, "00000000-0000-0000-0001-000000000024", "test24@mail.com", true, true, null, "TEST24@MAIL.COM", "TEST24@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0024", false, "00000000000000000001000000000024", false, new Guid("00000000-0000-0000-0001-000000000024"), "test24@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000025"), 0, "00000000-0000-0000-0001-000000000025", "test25@mail.com", true, true, null, "TEST25@MAIL.COM", "TEST25@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0025", false, "00000000000000000001000000000025", false, new Guid("00000000-0000-0000-0001-000000000025"), "test25@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000026"), 0, "00000000-0000-0000-0001-000000000026", "test26@mail.com", true, true, null, "TEST26@MAIL.COM", "TEST26@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0026", false, "00000000000000000001000000000026", false, new Guid("00000000-0000-0000-0001-000000000026"), "test26@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000027"), 0, "00000000-0000-0000-0001-000000000027", "test27@mail.com", true, true, null, "TEST27@MAIL.COM", "TEST27@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0027", false, "00000000000000000001000000000027", false, new Guid("00000000-0000-0000-0001-000000000027"), "test27@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000028"), 0, "00000000-0000-0000-0001-000000000028", "test28@mail.com", true, true, null, "TEST28@MAIL.COM", "TEST28@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0028", false, "00000000000000000001000000000028", false, new Guid("00000000-0000-0000-0001-000000000028"), "test28@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000029"), 0, "00000000-0000-0000-0001-000000000029", "test29@mail.com", true, true, null, "TEST29@MAIL.COM", "TEST29@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0029", false, "00000000000000000001000000000029", false, new Guid("00000000-0000-0000-0001-000000000029"), "test29@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000030"), 0, "00000000-0000-0000-0001-000000000030", "test30@mail.com", true, true, null, "TEST30@MAIL.COM", "TEST30@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0030", false, "00000000000000000001000000000030", false, new Guid("00000000-0000-0000-0001-000000000030"), "test30@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000031"), 0, "00000000-0000-0000-0001-000000000031", "test31@mail.com", true, true, null, "TEST31@MAIL.COM", "TEST31@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0031", false, "00000000000000000001000000000031", false, new Guid("00000000-0000-0000-0001-000000000031"), "test31@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000032"), 0, "00000000-0000-0000-0001-000000000032", "test32@mail.com", true, true, null, "TEST32@MAIL.COM", "TEST32@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0032", false, "00000000000000000001000000000032", false, new Guid("00000000-0000-0000-0001-000000000032"), "test32@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000033"), 0, "00000000-0000-0000-0001-000000000033", "test33@mail.com", true, true, null, "TEST33@MAIL.COM", "TEST33@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0033", false, "00000000000000000001000000000033", false, new Guid("00000000-0000-0000-0001-000000000033"), "test33@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000034"), 0, "00000000-0000-0000-0001-000000000034", "test34@mail.com", true, true, null, "TEST34@MAIL.COM", "TEST34@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0034", false, "00000000000000000001000000000034", false, new Guid("00000000-0000-0000-0001-000000000034"), "test34@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000035"), 0, "00000000-0000-0000-0001-000000000035", "test35@mail.com", true, true, null, "TEST35@MAIL.COM", "TEST35@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0035", false, "00000000000000000001000000000035", false, new Guid("00000000-0000-0000-0001-000000000035"), "test35@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000036"), 0, "00000000-0000-0000-0001-000000000036", "test36@mail.com", true, true, null, "TEST36@MAIL.COM", "TEST36@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0036", false, "00000000000000000001000000000036", false, new Guid("00000000-0000-0000-0001-000000000036"), "test36@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000037"), 0, "00000000-0000-0000-0001-000000000037", "test37@mail.com", true, true, null, "TEST37@MAIL.COM", "TEST37@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0037", false, "00000000000000000001000000000037", false, new Guid("00000000-0000-0000-0001-000000000037"), "test37@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000038"), 0, "00000000-0000-0000-0001-000000000038", "test38@mail.com", true, true, null, "TEST38@MAIL.COM", "TEST38@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0038", false, "00000000000000000001000000000038", false, new Guid("00000000-0000-0000-0001-000000000038"), "test38@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000039"), 0, "00000000-0000-0000-0001-000000000039", "test39@mail.com", true, true, null, "TEST39@MAIL.COM", "TEST39@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0039", false, "00000000000000000001000000000039", false, new Guid("00000000-0000-0000-0001-000000000039"), "test39@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000040"), 0, "00000000-0000-0000-0001-000000000040", "test40@mail.com", true, true, null, "TEST40@MAIL.COM", "TEST40@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0040", false, "00000000000000000001000000000040", false, new Guid("00000000-0000-0000-0001-000000000040"), "test40@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000041"), 0, "00000000-0000-0000-0001-000000000041", "test41@mail.com", true, true, null, "TEST41@MAIL.COM", "TEST41@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0041", false, "00000000000000000001000000000041", false, new Guid("00000000-0000-0000-0001-000000000041"), "test41@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000042"), 0, "00000000-0000-0000-0001-000000000042", "test42@mail.com", true, true, null, "TEST42@MAIL.COM", "TEST42@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0042", false, "00000000000000000001000000000042", false, new Guid("00000000-0000-0000-0001-000000000042"), "test42@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000043"), 0, "00000000-0000-0000-0001-000000000043", "test43@mail.com", true, true, null, "TEST43@MAIL.COM", "TEST43@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0043", false, "00000000000000000001000000000043", false, new Guid("00000000-0000-0000-0001-000000000043"), "test43@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000044"), 0, "00000000-0000-0000-0001-000000000044", "test44@mail.com", true, true, null, "TEST44@MAIL.COM", "TEST44@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0044", false, "00000000000000000001000000000044", false, new Guid("00000000-0000-0000-0001-000000000044"), "test44@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000045"), 0, "00000000-0000-0000-0001-000000000045", "test45@mail.com", true, true, null, "TEST45@MAIL.COM", "TEST45@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0045", false, "00000000000000000001000000000045", false, new Guid("00000000-0000-0000-0001-000000000045"), "test45@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000046"), 0, "00000000-0000-0000-0001-000000000046", "test46@mail.com", true, true, null, "TEST46@MAIL.COM", "TEST46@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0046", false, "00000000000000000001000000000046", false, new Guid("00000000-0000-0000-0001-000000000046"), "test46@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000047"), 0, "00000000-0000-0000-0001-000000000047", "test47@mail.com", true, true, null, "TEST47@MAIL.COM", "TEST47@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0047", false, "00000000000000000001000000000047", false, new Guid("00000000-0000-0000-0001-000000000047"), "test47@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000048"), 0, "00000000-0000-0000-0001-000000000048", "test48@mail.com", true, true, null, "TEST48@MAIL.COM", "TEST48@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0048", false, "00000000000000000001000000000048", false, new Guid("00000000-0000-0000-0001-000000000048"), "test48@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000049"), 0, "00000000-0000-0000-0001-000000000049", "test49@mail.com", true, true, null, "TEST49@MAIL.COM", "TEST49@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0049", false, "00000000000000000001000000000049", false, new Guid("00000000-0000-0000-0001-000000000049"), "test49@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000050"), 0, "00000000-0000-0000-0001-000000000050", "test50@mail.com", true, true, null, "TEST50@MAIL.COM", "TEST50@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0050", false, "00000000000000000001000000000050", false, new Guid("00000000-0000-0000-0001-000000000050"), "test50@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000051"), 0, "00000000-0000-0000-0001-000000000051", "test51@mail.com", true, true, null, "TEST51@MAIL.COM", "TEST51@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0051", false, "00000000000000000001000000000051", false, new Guid("00000000-0000-0000-0001-000000000051"), "test51@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000052"), 0, "00000000-0000-0000-0001-000000000052", "test52@mail.com", true, true, null, "TEST52@MAIL.COM", "TEST52@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0052", false, "00000000000000000001000000000052", false, new Guid("00000000-0000-0000-0001-000000000052"), "test52@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000053"), 0, "00000000-0000-0000-0001-000000000053", "test53@mail.com", true, true, null, "TEST53@MAIL.COM", "TEST53@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0053", false, "00000000000000000001000000000053", false, new Guid("00000000-0000-0000-0001-000000000053"), "test53@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000054"), 0, "00000000-0000-0000-0001-000000000054", "test54@mail.com", true, true, null, "TEST54@MAIL.COM", "TEST54@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0054", false, "00000000000000000001000000000054", false, new Guid("00000000-0000-0000-0001-000000000054"), "test54@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000055"), 0, "00000000-0000-0000-0001-000000000055", "test55@mail.com", true, true, null, "TEST55@MAIL.COM", "TEST55@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0055", false, "00000000000000000001000000000055", false, new Guid("00000000-0000-0000-0001-000000000055"), "test55@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000056"), 0, "00000000-0000-0000-0001-000000000056", "test56@mail.com", true, true, null, "TEST56@MAIL.COM", "TEST56@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0056", false, "00000000000000000001000000000056", false, new Guid("00000000-0000-0000-0001-000000000056"), "test56@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000057"), 0, "00000000-0000-0000-0001-000000000057", "test57@mail.com", true, true, null, "TEST57@MAIL.COM", "TEST57@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0057", false, "00000000000000000001000000000057", false, new Guid("00000000-0000-0000-0001-000000000057"), "test57@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000058"), 0, "00000000-0000-0000-0001-000000000058", "test58@mail.com", true, true, null, "TEST58@MAIL.COM", "TEST58@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0058", false, "00000000000000000001000000000058", false, new Guid("00000000-0000-0000-0001-000000000058"), "test58@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000059"), 0, "00000000-0000-0000-0001-000000000059", "test59@mail.com", true, true, null, "TEST59@MAIL.COM", "TEST59@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0059", false, "00000000000000000001000000000059", false, new Guid("00000000-0000-0000-0001-000000000059"), "test59@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000060"), 0, "00000000-0000-0000-0001-000000000060", "test60@mail.com", true, true, null, "TEST60@MAIL.COM", "TEST60@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0060", false, "00000000000000000001000000000060", false, new Guid("00000000-0000-0000-0001-000000000060"), "test60@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000061"), 0, "00000000-0000-0000-0001-000000000061", "test61@mail.com", true, true, null, "TEST61@MAIL.COM", "TEST61@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0061", false, "00000000000000000001000000000061", false, new Guid("00000000-0000-0000-0001-000000000061"), "test61@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000062"), 0, "00000000-0000-0000-0001-000000000062", "test62@mail.com", true, true, null, "TEST62@MAIL.COM", "TEST62@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0062", false, "00000000000000000001000000000062", false, new Guid("00000000-0000-0000-0001-000000000062"), "test62@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000063"), 0, "00000000-0000-0000-0001-000000000063", "test63@mail.com", true, true, null, "TEST63@MAIL.COM", "TEST63@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0063", false, "00000000000000000001000000000063", false, new Guid("00000000-0000-0000-0001-000000000063"), "test63@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000064"), 0, "00000000-0000-0000-0001-000000000064", "test64@mail.com", true, true, null, "TEST64@MAIL.COM", "TEST64@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0064", false, "00000000000000000001000000000064", false, new Guid("00000000-0000-0000-0001-000000000064"), "test64@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000065"), 0, "00000000-0000-0000-0001-000000000065", "test65@mail.com", true, true, null, "TEST65@MAIL.COM", "TEST65@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0065", false, "00000000000000000001000000000065", false, new Guid("00000000-0000-0000-0001-000000000065"), "test65@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000066"), 0, "00000000-0000-0000-0001-000000000066", "test66@mail.com", true, true, null, "TEST66@MAIL.COM", "TEST66@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0066", false, "00000000000000000001000000000066", false, new Guid("00000000-0000-0000-0001-000000000066"), "test66@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000067"), 0, "00000000-0000-0000-0001-000000000067", "test67@mail.com", true, true, null, "TEST67@MAIL.COM", "TEST67@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0067", false, "00000000000000000001000000000067", false, new Guid("00000000-0000-0000-0001-000000000067"), "test67@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000068"), 0, "00000000-0000-0000-0001-000000000068", "test68@mail.com", true, true, null, "TEST68@MAIL.COM", "TEST68@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0068", false, "00000000000000000001000000000068", false, new Guid("00000000-0000-0000-0001-000000000068"), "test68@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000069"), 0, "00000000-0000-0000-0001-000000000069", "test69@mail.com", true, true, null, "TEST69@MAIL.COM", "TEST69@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0069", false, "00000000000000000001000000000069", false, new Guid("00000000-0000-0000-0001-000000000069"), "test69@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000070"), 0, "00000000-0000-0000-0001-000000000070", "test70@mail.com", true, true, null, "TEST70@MAIL.COM", "TEST70@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0070", false, "00000000000000000001000000000070", false, new Guid("00000000-0000-0000-0001-000000000070"), "test70@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000071"), 0, "00000000-0000-0000-0001-000000000071", "test71@mail.com", true, true, null, "TEST71@MAIL.COM", "TEST71@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0071", false, "00000000000000000001000000000071", false, new Guid("00000000-0000-0000-0001-000000000071"), "test71@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000072"), 0, "00000000-0000-0000-0001-000000000072", "test72@mail.com", true, true, null, "TEST72@MAIL.COM", "TEST72@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0072", false, "00000000000000000001000000000072", false, new Guid("00000000-0000-0000-0001-000000000072"), "test72@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000073"), 0, "00000000-0000-0000-0001-000000000073", "test73@mail.com", true, true, null, "TEST73@MAIL.COM", "TEST73@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0073", false, "00000000000000000001000000000073", false, new Guid("00000000-0000-0000-0001-000000000073"), "test73@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000074"), 0, "00000000-0000-0000-0001-000000000074", "test74@mail.com", true, true, null, "TEST74@MAIL.COM", "TEST74@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0074", false, "00000000000000000001000000000074", false, new Guid("00000000-0000-0000-0001-000000000074"), "test74@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000075"), 0, "00000000-0000-0000-0001-000000000075", "test75@mail.com", true, true, null, "TEST75@MAIL.COM", "TEST75@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0075", false, "00000000000000000001000000000075", false, new Guid("00000000-0000-0000-0001-000000000075"), "test75@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000076"), 0, "00000000-0000-0000-0001-000000000076", "test76@mail.com", true, true, null, "TEST76@MAIL.COM", "TEST76@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0076", false, "00000000000000000001000000000076", false, new Guid("00000000-0000-0000-0001-000000000076"), "test76@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000077"), 0, "00000000-0000-0000-0001-000000000077", "test77@mail.com", true, true, null, "TEST77@MAIL.COM", "TEST77@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0077", false, "00000000000000000001000000000077", false, new Guid("00000000-0000-0000-0001-000000000077"), "test77@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000078"), 0, "00000000-0000-0000-0001-000000000078", "test78@mail.com", true, true, null, "TEST78@MAIL.COM", "TEST78@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0078", false, "00000000000000000001000000000078", false, new Guid("00000000-0000-0000-0001-000000000078"), "test78@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000079"), 0, "00000000-0000-0000-0001-000000000079", "test79@mail.com", true, true, null, "TEST79@MAIL.COM", "TEST79@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0079", false, "00000000000000000001000000000079", false, new Guid("00000000-0000-0000-0001-000000000079"), "test79@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000080"), 0, "00000000-0000-0000-0001-000000000080", "test80@mail.com", true, true, null, "TEST80@MAIL.COM", "TEST80@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0080", false, "00000000000000000001000000000080", false, new Guid("00000000-0000-0000-0001-000000000080"), "test80@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000081"), 0, "00000000-0000-0000-0001-000000000081", "test81@mail.com", true, true, null, "TEST81@MAIL.COM", "TEST81@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0081", false, "00000000000000000001000000000081", false, new Guid("00000000-0000-0000-0001-000000000081"), "test81@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000082"), 0, "00000000-0000-0000-0001-000000000082", "test82@mail.com", true, true, null, "TEST82@MAIL.COM", "TEST82@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0082", false, "00000000000000000001000000000082", false, new Guid("00000000-0000-0000-0001-000000000082"), "test82@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000083"), 0, "00000000-0000-0000-0001-000000000083", "test83@mail.com", true, true, null, "TEST83@MAIL.COM", "TEST83@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0083", false, "00000000000000000001000000000083", false, new Guid("00000000-0000-0000-0001-000000000083"), "test83@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000084"), 0, "00000000-0000-0000-0001-000000000084", "test84@mail.com", true, true, null, "TEST84@MAIL.COM", "TEST84@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0084", false, "00000000000000000001000000000084", false, new Guid("00000000-0000-0000-0001-000000000084"), "test84@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000085"), 0, "00000000-0000-0000-0001-000000000085", "test85@mail.com", true, true, null, "TEST85@MAIL.COM", "TEST85@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0085", false, "00000000000000000001000000000085", false, new Guid("00000000-0000-0000-0001-000000000085"), "test85@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000086"), 0, "00000000-0000-0000-0001-000000000086", "test86@mail.com", true, true, null, "TEST86@MAIL.COM", "TEST86@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0086", false, "00000000000000000001000000000086", false, new Guid("00000000-0000-0000-0001-000000000086"), "test86@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000087"), 0, "00000000-0000-0000-0001-000000000087", "test87@mail.com", true, true, null, "TEST87@MAIL.COM", "TEST87@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0087", false, "00000000000000000001000000000087", false, new Guid("00000000-0000-0000-0001-000000000087"), "test87@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000088"), 0, "00000000-0000-0000-0001-000000000088", "test88@mail.com", true, true, null, "TEST88@MAIL.COM", "TEST88@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0088", false, "00000000000000000001000000000088", false, new Guid("00000000-0000-0000-0001-000000000088"), "test88@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000089"), 0, "00000000-0000-0000-0001-000000000089", "test89@mail.com", true, true, null, "TEST89@MAIL.COM", "TEST89@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0089", false, "00000000000000000001000000000089", false, new Guid("00000000-0000-0000-0001-000000000089"), "test89@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000090"), 0, "00000000-0000-0000-0001-000000000090", "test90@mail.com", true, true, null, "TEST90@MAIL.COM", "TEST90@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0090", false, "00000000000000000001000000000090", false, new Guid("00000000-0000-0000-0001-000000000090"), "test90@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000091"), 0, "00000000-0000-0000-0001-000000000091", "test91@mail.com", true, true, null, "TEST91@MAIL.COM", "TEST91@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0091", false, "00000000000000000001000000000091", false, new Guid("00000000-0000-0000-0001-000000000091"), "test91@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000092"), 0, "00000000-0000-0000-0001-000000000092", "test92@mail.com", true, true, null, "TEST92@MAIL.COM", "TEST92@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0092", false, "00000000000000000001000000000092", false, new Guid("00000000-0000-0000-0001-000000000092"), "test92@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000093"), 0, "00000000-0000-0000-0001-000000000093", "test93@mail.com", true, true, null, "TEST93@MAIL.COM", "TEST93@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0093", false, "00000000000000000001000000000093", false, new Guid("00000000-0000-0000-0001-000000000093"), "test93@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000094"), 0, "00000000-0000-0000-0001-000000000094", "test94@mail.com", true, true, null, "TEST94@MAIL.COM", "TEST94@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0094", false, "00000000000000000001000000000094", false, new Guid("00000000-0000-0000-0001-000000000094"), "test94@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000095"), 0, "00000000-0000-0000-0001-000000000095", "test95@mail.com", true, true, null, "TEST95@MAIL.COM", "TEST95@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0095", false, "00000000000000000001000000000095", false, new Guid("00000000-0000-0000-0001-000000000095"), "test95@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000096"), 0, "00000000-0000-0000-0001-000000000096", "test96@mail.com", true, true, null, "TEST96@MAIL.COM", "TEST96@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0096", false, "00000000000000000001000000000096", false, new Guid("00000000-0000-0000-0001-000000000096"), "test96@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000097"), 0, "00000000-0000-0000-0001-000000000097", "test97@mail.com", true, true, null, "TEST97@MAIL.COM", "TEST97@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0097", false, "00000000000000000001000000000097", false, new Guid("00000000-0000-0000-0001-000000000097"), "test97@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000098"), 0, "00000000-0000-0000-0001-000000000098", "test98@mail.com", true, true, null, "TEST98@MAIL.COM", "TEST98@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0098", false, "00000000000000000001000000000098", false, new Guid("00000000-0000-0000-0001-000000000098"), "test98@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000099"), 0, "00000000-0000-0000-0001-000000000099", "test99@mail.com", true, true, null, "TEST99@MAIL.COM", "TEST99@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0099", false, "00000000000000000001000000000099", false, new Guid("00000000-0000-0000-0001-000000000099"), "test99@mail.com" },
                { new Guid("00000000-0000-0000-0001-000000000100"), 0, "00000000-0000-0000-0001-000000000100", "test100@mail.com", true, true, null, "TEST100@MAIL.COM", "TEST100@MAIL.COM", "AQAAAAIAAYagAAAAEHLN25IOGQxSg30utfOL+yx+scVsWlNVECvJP5AYLCBY7hDZ8s9tXRrXtkJE5gDk1g==", "010-0000-0100", false, "00000000000000000001000000000100", false, new Guid("00000000-0000-0000-0001-000000000100"), "test100@mail.com" }
            });

        migrationBuilder.InsertData(
            table: "asp_net_user_roles",
            columns: new[] { "role_id", "user_id" },
            values: new object[] { new Guid("00000000-0000-0000-0002-000000000001"), new Guid("00000000-0000-0000-0001-000000000001") });

        migrationBuilder.CreateIndex(
            name: "ix_asp_net_role_claims_role_id",
            table: "asp_net_role_claims",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "asp_net_roles",
            column: "normalized_name",
            unique: true,
            filter: "[normalized_name] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_asp_net_user_claims_user_id",
            table: "asp_net_user_claims",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_asp_net_user_logins_user_id",
            table: "asp_net_user_logins",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_asp_net_user_roles_role_id",
            table: "asp_net_user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "asp_net_users",
            column: "normalized_email");

        migrationBuilder.CreateIndex(
            name: "ix_asp_net_users_user_id",
            table: "asp_net_users",
            column: "user_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "asp_net_users",
            column: "normalized_user_name",
            unique: true,
            filter: "[normalized_user_name] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_leave_allocations_leave_type_id",
            table: "leave_allocations",
            column: "leave_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_requests_leave_type_id",
            table: "leave_requests",
            column: "leave_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_leave_types_name",
            table: "leave_types",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_email",
            table: "users",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "asp_net_role_claims");

        migrationBuilder.DropTable(
            name: "asp_net_user_claims");

        migrationBuilder.DropTable(
            name: "asp_net_user_logins");

        migrationBuilder.DropTable(
            name: "asp_net_user_roles");

        migrationBuilder.DropTable(
            name: "asp_net_user_tokens");

        migrationBuilder.DropTable(
            name: "leave_allocations");

        migrationBuilder.DropTable(
            name: "leave_requests");

        migrationBuilder.DropTable(
            name: "asp_net_roles");

        migrationBuilder.DropTable(
            name: "asp_net_users");

        migrationBuilder.DropTable(
            name: "leave_types");

        migrationBuilder.DropTable(
            name: "users");
    }
}
