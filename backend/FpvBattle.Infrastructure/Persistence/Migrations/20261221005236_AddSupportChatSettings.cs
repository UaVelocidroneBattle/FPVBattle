using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FpvBattle.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSupportChatSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupportChatSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false),
                    Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    MessagesPerUserPerDay = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxMessageLength = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxTurnsPerConversation = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxToolCallsPerAnswer = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxOutputTokens = table.Column<int>(type: "INTEGER", nullable: false),
                    MonthlyBudgetUsd = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportChatSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportChatSettings_AspNetUsers_UpdatedByUserId",
                        column: x => x.UpdatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "SupportChatSettings",
                columns: new[] { "Id", "Enabled", "MaxMessageLength", "MaxOutputTokens", "MaxToolCallsPerAnswer", "MaxTurnsPerConversation", "MessagesPerUserPerDay", "Model", "MonthlyBudgetUsd", "UpdatedByUserId", "UpdatedOn" },
                values: new object[] { 1, false, 500, 600, 3, 10, 30, "claude-haiku-5-5", 10m, null, new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_SupportChatSettings_UpdatedByUserId",
                table: "SupportChatSettings",
                column: "UpdatedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupportChatSettings");
        }
    }
}
