using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Example.Migrations;
[DbContext(typeof(CatalogDb))]
[Migration("202611260001_Initial")]
public class Initial : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.Sql("CREATE TABLE Products (Id INTEGER NOT NULL CONSTRAINT PK_Products PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Price TEXT NOT NULL, Version INTEGER NOT NULL, IsDeleted INTEGER NOT NULL);");
    }

    protected override void Down(MigrationBuilder m) => m.DropTable("Products");
}
