using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261213_AddAccountApprovalStatus")]
public partial class AddAccountApprovalStatus : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Open registration with approval (owner decision, 2026-12-13).
        // Existing accounts are grandfathered as Approved; only accounts
        // created after this migration start Pending.
        migrationBuilder.AddColumn<string>(
            name: "ApprovalStatus",
            table: "admin_users",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Approved");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ApprovalStatus", table: "admin_users");
    }
}
