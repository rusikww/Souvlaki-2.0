using Microsoft.EntityFrameworkCore.Migrations;

namespace Souvlaki.Migrations;

public partial class AddUsers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Login = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Salt = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(44)", maxLength: 44, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Login);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Users");
    }
}
