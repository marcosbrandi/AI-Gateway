using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261205_AddAdminUserIdentities")]
public partial class AddAdminUserIdentities : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "admin_user_identities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AdminUserId = table.Column<Guid>(type: "uuid", nullable: false),
                Issuer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Subject = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin_user_identities", x => x.Id);
                table.ForeignKey(
                    name: "FK_admin_user_identities_admin_users_AdminUserId",
                    column: x => x.AdminUserId,
                    principalTable: "admin_users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_admin_user_identities_AdminUserId",
            table: "admin_user_identities",
            column: "AdminUserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_admin_user_identities_Issuer_Subject",
            table: "admin_user_identities",
            columns: new[] { "Issuer", "Subject" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM admin_user_identities) THEN
                    RAISE EXCEPTION 'Cannot downgrade while Auth-Gateway identity links exist; remove or preserve those links first.';
                END IF;
            END $$;
            """);

        migrationBuilder.DropTable(name: "admin_user_identities");
    }
}
