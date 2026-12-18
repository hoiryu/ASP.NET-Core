using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261218062529_AddConversations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "conversations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                direct_key = table.Column<string>(type: "varchar(73)", unicode: false, maxLength: 73, nullable: false),
                last_message_sequence = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                last_activity_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_conversations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "conversation_participants",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                last_read_sequence = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_conversation_participants", x => new { x.conversation_id, x.user_id });
                table.ForeignKey(
                    name: "fk_conversation_participants_conversations_conversation_id",
                    column: x => x.conversation_id,
                    principalTable: "conversations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_conversation_participants_user_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "messages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                conversation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                sender_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                sequence = table.Column<long>(type: "bigint", nullable: false),
                client_message_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                sent_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_messages", x => x.id)
                    .Annotation("SqlServer:Clustered", false);
                table.ForeignKey(
                    name: "fk_messages_conversations_conversation_id",
                    column: x => x.conversation_id,
                    principalTable: "conversations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_messages_user_sender_id",
                    column: x => x.sender_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "ix_conversation_participants_user_id",
            table: "conversation_participants",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_conversations_direct_key",
            table: "conversations",
            column: "direct_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_messages_conversation_id_sender_id_client_message_id",
            table: "messages",
            columns: new[] { "conversation_id", "sender_id", "client_message_id" },
            unique: true,
            filter: "[sender_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_messages_conversation_id_sequence",
            table: "messages",
            columns: new[] { "conversation_id", "sequence" },
            unique: true)
            .Annotation("SqlServer:Clustered", true);

        migrationBuilder.CreateIndex(
            name: "ix_messages_sender_id",
            table: "messages",
            column: "sender_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "conversation_participants");

        migrationBuilder.DropTable(
            name: "messages");

        migrationBuilder.DropTable(
            name: "conversations");
    }
}
