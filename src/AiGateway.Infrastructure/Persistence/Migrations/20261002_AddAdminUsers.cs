using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261002_AddAdminUsers")]
public partial class AddAdminUsers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "admin_users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ExternalProvider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                ExternalSubject = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastLoginAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_admin_users", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_admin_users_Email",
            table: "admin_users",
            column: "Email");

        migrationBuilder.CreateIndex(
            name: "IX_admin_users_ExternalProvider_ExternalSubject",
            table: "admin_users",
            columns: new[] { "ExternalProvider", "ExternalSubject" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "admin_users");
    }
}
