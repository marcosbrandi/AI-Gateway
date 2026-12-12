using System;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261128_AddExternalCatalogRunQueue")]
public partial class AddExternalCatalogRunQueue : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "QueuedAtUtc",
            table: "external_catalog_sync_runs",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE external_catalog_sync_runs
            SET "QueuedAtUtc" = "StartedAtUtc"
            WHERE "QueuedAtUtc" IS NULL;
            """);

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "QueuedAtUtc",
            table: "external_catalog_sync_runs",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateTimeOffset),
            oldType: "timestamp with time zone",
            oldNullable: true);

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "StartedAtUtc",
            table: "external_catalog_sync_runs",
            type: "timestamp with time zone",
            nullable: true,
            oldClrType: typeof(DateTimeOffset),
            oldType: "timestamp with time zone");

        migrationBuilder.DropIndex(
            name: "IX_external_catalog_sync_runs_SourceId_StartedAtUtc",
            table: "external_catalog_sync_runs");

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_SourceId_QueuedAtUtc",
            table: "external_catalog_sync_runs",
            columns: new[] { "SourceId", "QueuedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_Status_QueuedAtUtc",
            table: "external_catalog_sync_runs",
            columns: new[] { "Status", "QueuedAtUtc" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_external_catalog_sync_runs_Status_QueuedAtUtc",
            table: "external_catalog_sync_runs");
        migrationBuilder.DropIndex(
            name: "IX_external_catalog_sync_runs_SourceId_QueuedAtUtc",
            table: "external_catalog_sync_runs");

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "StartedAtUtc",
            table: "external_catalog_sync_runs",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: DateTimeOffset.MinValue,
            oldClrType: typeof(DateTimeOffset),
            oldType: "timestamp with time zone",
            oldNullable: true);

        migrationBuilder.DropColumn(
            name: "QueuedAtUtc",
            table: "external_catalog_sync_runs");

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_SourceId_StartedAtUtc",
            table: "external_catalog_sync_runs",
            columns: new[] { "SourceId", "StartedAtUtc" });
    }
}
