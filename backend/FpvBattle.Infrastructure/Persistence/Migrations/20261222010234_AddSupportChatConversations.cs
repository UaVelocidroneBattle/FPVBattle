using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FpvBattle.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupportChatConversations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupportChatConversations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true),
                    StartedOn = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportChatConversations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportChatConversations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SupportChatTurns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ConversationId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AskedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    Answer = table.Column<string>(type: "TEXT", nullable: true),
                    Model = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    InputTokens = table.Column<int>(type: "INTEGER", nullable: false),
                    OutputTokens = table.Column<int>(type: "INTEGER", nullable: false),
                    CacheReadTokens = table.Column<int>(type: "INTEGER", nullable: false),
                    CacheWriteTokens = table.Column<int>(type: "INTEGER", nullable: false),
                    CostUsd = table.Column<decimal>(type: "TEXT", precision: 10, scale: 6, nullable: false),
                    ToolCalls = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportChatTurns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportChatTurns_SupportChatConversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "SupportChatConversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "SupportChatSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxOutputTokens", "MaxToolCallsPerAnswer" },
                values: new object[] { 1500, 6 });

            migrationBuilder.CreateIndex(
                name: "IX_SupportChatConversations_UserId_StartedOn",
                table: "SupportChatConversations",
                columns: new[] { "UserId", "StartedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SupportChatTurns_AskedOn",
                table: "SupportChatTurns",
                column: "AskedOn");

            migrationBuilder.CreateIndex(
                name: "IX_SupportChatTurns_ConversationId",
                table: "SupportChatTurns",
                column: "ConversationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupportChatTurns");

            migrationBuilder.DropTable(
                name: "SupportChatConversations");

            migrationBuilder.UpdateData(
                table: "SupportChatSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxOutputTokens", "MaxToolCallsPerAnswer" },
                values: new object[] { 600, 3 });
        }
    }
}
