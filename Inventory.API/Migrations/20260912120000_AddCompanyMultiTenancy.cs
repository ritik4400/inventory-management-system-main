using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.API.Migrations;

public partial class AddCompanyMultiTenancy : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Companies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Companies", x => x.Id));

        migrationBuilder.AddColumn<int>(name: "CompanyId", table: "Users", type: "int", nullable: true);
        migrationBuilder.AddColumn<int>(name: "CompanyId", table: "Categories", type: "int", nullable: true);
        migrationBuilder.AddColumn<int>(name: "CompanyId", table: "Products", type: "int", nullable: true);
        migrationBuilder.AddColumn<decimal>(name: "MRP", table: "Products", type: "decimal(18,2)", precision: 18, scale: 2, nullable: true);
        migrationBuilder.AddColumn<string>(name: "ImageUrl", table: "Products", type: "nvarchar(2000)", maxLength: 2000, nullable: true);

        migrationBuilder.Sql("INSERT INTO Companies (Name, CreatedDate) SELECT 'Default Company', SYSUTCDATETIME() WHERE NOT EXISTS (SELECT 1 FROM Companies WHERE Name = 'Default Company');");
        migrationBuilder.Sql("DECLARE @DefaultCompanyId int = (SELECT TOP 1 Id FROM Companies WHERE Name = 'Default Company'); DECLARE @UserId int; DECLARE @CompanyId int; DECLARE @FirstUser bit = 1; DECLARE UserCursor CURSOR LOCAL FAST_FORWARD FOR SELECT Id FROM Users WHERE CompanyId IS NULL ORDER BY Id; OPEN UserCursor; FETCH NEXT FROM UserCursor INTO @UserId; WHILE @@FETCH_STATUS = 0 BEGIN IF @FirstUser = 1 BEGIN SET @CompanyId = @DefaultCompanyId; SET @FirstUser = 0; END ELSE BEGIN INSERT INTO Companies (Name, CreatedDate) VALUES ('Legacy Company ' + CAST(@UserId AS nvarchar(20)), SYSUTCDATETIME()); SET @CompanyId = SCOPE_IDENTITY(); END UPDATE Users SET CompanyId = @CompanyId WHERE Id = @UserId; FETCH NEXT FROM UserCursor INTO @UserId; END CLOSE UserCursor; DEALLOCATE UserCursor;");
        migrationBuilder.Sql("UPDATE Categories SET CompanyId = (SELECT TOP 1 Id FROM Companies WHERE Name = 'Default Company') WHERE CompanyId IS NULL;");
        migrationBuilder.Sql("UPDATE Products SET CompanyId = (SELECT TOP 1 Id FROM Companies WHERE Name = 'Default Company') WHERE CompanyId IS NULL;");
        migrationBuilder.Sql("UPDATE Products SET MRP = Price WHERE MRP IS NULL;");

        migrationBuilder.AlterColumn<int>(name: "CompanyId", table: "Users", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
        migrationBuilder.AlterColumn<int>(name: "CompanyId", table: "Categories", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
        migrationBuilder.AlterColumn<int>(name: "CompanyId", table: "Products", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
        migrationBuilder.AlterColumn<decimal>(name: "MRP", table: "Products", type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, oldClrType: typeof(decimal), oldType: "decimal(18,2)", oldPrecision: 18, oldScale: 2, oldNullable: true);

        migrationBuilder.CreateIndex(name: "IX_Companies_Name", table: "Companies", column: "Name", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Users_CompanyId", table: "Users", column: "CompanyId", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Categories_CompanyId", table: "Categories", column: "CompanyId");
        migrationBuilder.CreateIndex(name: "IX_Products_CompanyId", table: "Products", column: "CompanyId");

        migrationBuilder.AddForeignKey(name: "FK_Users_Companies_CompanyId", table: "Users", column: "CompanyId", principalTable: "Companies", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(name: "FK_Categories_Companies_CompanyId", table: "Categories", column: "CompanyId", principalTable: "Companies", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(name: "FK_Products_Companies_CompanyId", table: "Products", column: "CompanyId", principalTable: "Companies", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Users_Companies_CompanyId", table: "Users");
        migrationBuilder.DropForeignKey(name: "FK_Categories_Companies_CompanyId", table: "Categories");
        migrationBuilder.DropForeignKey(name: "FK_Products_Companies_CompanyId", table: "Products");
        migrationBuilder.DropTable(name: "Companies");
        migrationBuilder.DropIndex(name: "IX_Users_CompanyId", table: "Users");
        migrationBuilder.DropIndex(name: "IX_Categories_CompanyId", table: "Categories");
        migrationBuilder.DropIndex(name: "IX_Products_CompanyId", table: "Products");
        migrationBuilder.DropColumn(name: "CompanyId", table: "Users");
        migrationBuilder.DropColumn(name: "CompanyId", table: "Categories");
        migrationBuilder.DropColumn(name: "CompanyId", table: "Products");
        migrationBuilder.DropColumn(name: "MRP", table: "Products");
        migrationBuilder.DropColumn(name: "ImageUrl", table: "Products");
    }
}
