using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261129_UserOwnedProviderCredentials")]
public partial class UserOwnedProviderCredentials : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "UserId", table: "provider_credentials", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "ValidationStatus", table: "provider_credentials",
            type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Unknown");
        migrationBuilder.AddColumn<string>(
            name: "ValidationMessage", table: "provider_credentials",
            type: "character varying(500)", maxLength: 500, nullable: true);
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "LastValidatedAt", table: "provider_credentials",
            type: "timestamp with time zone", nullable: true);

        migrationBuilder.CreateTable(
            name: "user_provider_configurations",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                ProviderId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_provider_configurations", x => new { x.UserId, x.ProviderId });
                table.ForeignKey(
                    name: "FK_user_provider_configurations_admin_users_UserId",
                    column: x => x.UserId,
                    principalTable: "admin_users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_user_provider_configurations_providers_ProviderId",
                    column: x => x.ProviderId,
                    principalTable: "providers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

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

                IF EXISTS (SELECT 1 FROM provider_credentials) AND master_user_id IS NULL THEN
                    RAISE EXCEPTION 'Cannot migrate provider credentials: no administrator account exists to own the legacy credentials.';
                END IF;

                UPDATE provider_credentials
                SET "UserId" = master_user_id
                WHERE "UserId" IS NULL;

                INSERT INTO user_provider_configurations
                    ("UserId", "ProviderId", "IsEnabled", "CreatedAt", "UpdatedAt")
                SELECT master_user_id, p."Id", p."Enabled", clock_timestamp(), clock_timestamp()
                FROM providers p
                WHERE master_user_id IS NOT NULL
                ON CONFLICT ("UserId", "ProviderId") DO NOTHING;
            END $$;
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "UserId", table: "provider_credentials",
            type: "uuid", nullable: false,
            oldClrType: typeof(Guid), oldType: "uuid", oldNullable: true);

        migrationBuilder.DropPrimaryKey(name: "PK_provider_credentials", table: "provider_credentials");
        migrationBuilder.AddPrimaryKey(
            name: "PK_provider_credentials",
            table: "provider_credentials",
            columns: new[] { "UserId", "ProviderId" });

        migrationBuilder.CreateIndex(
            name: "IX_provider_credentials_ProviderId",
            table: "provider_credentials",
            column: "ProviderId");

        migrationBuilder.AddForeignKey(
            name: "FK_provider_credentials_admin_users_UserId",
            table: "provider_credentials",
            column: "UserId",
            principalTable: "admin_users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // The pre-multi-user schema cannot represent credentials owned by
        // different users or per-user enablement. Refuse the downgrade before
        // any DDL rather than collapsing account boundaries or losing settings.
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

                IF EXISTS (
                    SELECT 1
                    FROM provider_credentials
                    WHERE "UserId" IS DISTINCT FROM master_user_id
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade user-owned provider credentials: credentials exist outside the legacy master administrator account.';
                END IF;

                IF EXISTS (
                    SELECT 1
                    FROM user_provider_configurations configuration
                    LEFT JOIN providers provider ON provider."Id" = configuration."ProviderId"
                    WHERE configuration."UserId" IS DISTINCT FROM master_user_id
                       OR provider."Id" IS NULL
                       OR configuration."IsEnabled" IS DISTINCT FROM provider."Enabled"
                ) THEN
                    RAISE EXCEPTION 'Cannot downgrade user-owned provider credentials: per-user provider settings differ from the legacy global provider settings.';
                END IF;

                -- A provider may have been created after this migration. The
                -- Admin create endpoint persists the provider but does not
                -- create a user_provider_configurations row. Missing rows are
                -- effectively disabled for users; if the global platform gate
                -- is enabled, dropping user settings would restore an enabled
                -- legacy provider and silently change effective access.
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
                    RAISE EXCEPTION 'Cannot downgrade user-owned provider credentials: an enabled provider has no legacy master-user setting, so its effective per-user state cannot be preserved.';
                END IF;
            END $$;
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_provider_credentials_admin_users_UserId",
            table: "provider_credentials");
        migrationBuilder.DropIndex(
            name: "IX_provider_credentials_ProviderId",
            table: "provider_credentials");
        migrationBuilder.DropPrimaryKey(
            name: "PK_provider_credentials",
            table: "provider_credentials");
        migrationBuilder.AddPrimaryKey(
            name: "PK_provider_credentials",
            table: "provider_credentials",
            column: "ProviderId");
        migrationBuilder.DropTable(name: "user_provider_configurations");
        migrationBuilder.DropColumn(name: "UserId", table: "provider_credentials");
        migrationBuilder.DropColumn(name: "ValidationStatus", table: "provider_credentials");
        migrationBuilder.DropColumn(name: "ValidationMessage", table: "provider_credentials");
        migrationBuilder.DropColumn(name: "LastValidatedAt", table: "provider_credentials");
    }
}
