using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261129_AddAdminUserRole")]
public partial class AddAdminUserRole : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Existing accounts were created exclusively through the administrator
        // bootstrap flow, so preserve their privileges during the additive migration.
        migrationBuilder.AddColumn<bool>(
            name: "IsAdmin",
            table: "admin_users",
            type: "boolean",
            nullable: false,
            defaultValue: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsAdmin", table: "admin_users");
    }
}
