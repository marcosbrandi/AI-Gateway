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
        // The legacy key schema cannot preserve per-user ownership. Refuse
        // to turn account-owned keys back into instance-wide credentials.
        migrationBuilder.Sql(
            """
            DO $$
            DECLARE master_user_id uuid;
            BEGIN
                SELECT "Id" INTO master_user_id
                FROM admin_users
                WHERE "IsAdmin" = TRUE
                ORDER BY "CreatedAt", "Id"
                LIMIT 1;

                IF master_user_id IS NULL AND EXISTS (
                    SELECT 1 FROM gateway_api_keys
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade Gateway API key ownership: keys exist but no legacy master administrator account is available to own them.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM gateway_api_keys
                    WHERE "UserId" IS DISTINCT FROM master_user_id
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade Gateway API key ownership: keys exist outside the legacy master administrator account.';
                END IF;
            END $$;
            """);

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
