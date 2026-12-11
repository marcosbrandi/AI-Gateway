using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261129_UserScopedQuotaObservations")]
public partial class UserScopedQuotaObservations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "quota_observations",
            type: "uuid",
            nullable: true);

        // Before user-owned upstream credentials existed, observations came from
        // the instance-wide provider credential. Preserve that history under the
        // same legacy owner used by the credential migration. If no administrator
        // exists, keep the historical rows unowned and exclude them from routing.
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

                IF master_user_id IS NOT NULL THEN
                    UPDATE quota_observations
                    SET "UserId" = master_user_id
                    WHERE "UserId" IS NULL;
                END IF;
            END $$;
            """);

        migrationBuilder.CreateIndex(
            name: "IX_quota_observations_UserId_ProviderId_ModelId_ObservedAt",
            table: "quota_observations",
            columns: new[] { "UserId", "ProviderId", "ModelId", "ObservedAt" });

        migrationBuilder.AddForeignKey(
            name: "FK_quota_observations_admin_users_UserId",
            table: "quota_observations",
            column: "UserId",
            principalTable: "admin_users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // This is the newest ownership migration, so its preflight must cover
        // every later account-scoped table before any earlier migration can be
        // reverted. EF applies each migration transaction independently; checking
        // only quota rows here could otherwise leave a partially downgraded schema
        // if a later API-key or credential guard rejects the rollback.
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
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: Gateway API keys exist but no legacy master administrator account is available to own them.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM quota_observations
                    WHERE "UserId" IS DISTINCT FROM master_user_id
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: quota history exists outside the legacy master administrator account.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM provider_credentials
                    WHERE "UserId" IS DISTINCT FROM master_user_id
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: provider credentials exist outside the legacy master administrator account.';
                END IF;

                -- Match the preflight in UserOwnedProviderCredentials.Down.
                -- A provider can be created after that migration without a
                -- user_provider_configurations row. If it is globally enabled,
                -- reverting this migration first would otherwise succeed and the
                -- next migration's guard would reject the same downgrade later.
                IF EXISTS (
                    SELECT 1
                    FROM providers provider
                    WHERE provider."Enabled" IS TRUE
                      AND (
                          master_user_id IS NULL
                          OR NOT EXISTS (
                              SELECT 1
                              FROM user_provider_configurations configuration
                              WHERE configuration."UserId" = master_user_id
                                AND configuration."ProviderId" = provider."Id"
                          )
                      )
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: an enabled provider has no legacy master-user setting, so its effective per-user state cannot be preserved.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM user_provider_configurations configuration
                    LEFT JOIN providers provider ON provider."Id" = configuration."ProviderId"
                    WHERE configuration."UserId" IS DISTINCT FROM master_user_id
                       OR provider."Id" IS NULL
                       OR configuration."IsEnabled" IS DISTINCT FROM provider."Enabled"
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: per-user provider settings differ from the legacy global provider settings.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM gateway_api_keys
                    WHERE "UserId" IS DISTINCT FROM master_user_id
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade multi-user ownership: Gateway API keys exist outside the legacy master administrator account.';
                END IF;
            END $$;
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_quota_observations_admin_users_UserId",
            table: "quota_observations");
        migrationBuilder.DropIndex(
            name: "IX_quota_observations_UserId_ProviderId_ModelId_ObservedAt",
            table: "quota_observations");
        migrationBuilder.DropColumn(name: "UserId", table: "quota_observations");
    }
}
