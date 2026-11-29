using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261129_AddGatewayApiKeyOwners")]
public partial class AddGatewayApiKeyOwners : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "gateway_api_keys",
            type: "uuid",
            nullable: true);

        // Before public registration existed, persisted accounts were administrator
        // accounts. Assign legacy keys to the oldest existing administrator while
        // preserving their IDs, hashes, prefixes, active state and timestamps.
        migrationBuilder.Sql(
            """
            UPDATE gateway_api_keys
            SET "UserId" = (
                SELECT "Id"
                FROM admin_users
                WHERE "IsAdmin" = TRUE
                ORDER BY "CreatedAt", "Id"
                LIMIT 1)
            WHERE "UserId" IS NULL;
            """);

        migrationBuilder.CreateIndex(
            name: "IX_gateway_api_keys_UserId",
            table: "gateway_api_keys",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_gateway_api_keys_admin_users_UserId",
            table: "gateway_api_keys",
            column: "UserId",
            principalTable: "admin_users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_gateway_api_keys_admin_users_UserId",
            table: "gateway_api_keys");
        migrationBuilder.DropIndex(
            name: "IX_gateway_api_keys_UserId",
            table: "gateway_api_keys");
        migrationBuilder.DropColumn(
            name: "UserId",
            table: "gateway_api_keys");
    }
}
