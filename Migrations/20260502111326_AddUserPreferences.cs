using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eventhandler.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    EmailNotifications = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    PushNotifications = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    EventReminders = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    NewEventAlerts = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FavoriteEventUpdates = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    PreferredCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PreferredCities = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MaxPriceRange = table.Column<decimal>(type: "numeric", nullable: true),
                    MinPriceRange = table.Column<decimal>(type: "numeric", nullable: true),
                    Language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "fr"),
                    Theme = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ProfileVisible = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    AllowComments = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_UserId",
                table: "UserPreferences",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserPreferences");
        }
    }
}
