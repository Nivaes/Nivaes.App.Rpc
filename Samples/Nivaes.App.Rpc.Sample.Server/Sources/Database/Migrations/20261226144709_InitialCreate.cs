using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nivaes.App.Rpc.Sample.Server.Sources.Database.Migrations;

/// <inheritdoc />
public partial class _20261226144709_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                IdCategory = table.Column<Guid>(type: "uuid", nullable: false),
                IdParentCategory = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.IdCategory);
                table.ForeignKey(
                    name: "FK_Categories_Categories_IdParentCategory",
                    column: x => x.IdParentCategory,
                    principalTable: "Categories",
                    principalColumn: "IdCategory",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                Identification = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                GivenName = table.Column<string>(type: "text", nullable: false),
                FamilyName = table.Column<string>(type: "text", nullable: false),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.IdUser);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                IdCategory = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.IdProduct);
                table.ForeignKey(
                    name: "FK_Products_Categories_IdCategory",
                    column: x => x.IdCategory,
                    principalTable: "Categories",
                    principalColumn: "IdCategory",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Addresses",
            columns: table => new
            {
                IdAddress = table.Column<Guid>(type: "uuid", nullable: false),
                IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                Street = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                PostalCode = table.Column<string>(type: "text", nullable: true),
                Country = table.Column<string>(type: "text", nullable: true),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Addresses", x => x.IdAddress);
                table.ForeignKey(
                    name: "FK_Addresses_Users_IdUser",
                    column: x => x.IdUser,
                    principalTable: "Users",
                    principalColumn: "IdUser",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Inventories",
            columns: table => new
            {
                IdInventory = table.Column<Guid>(type: "uuid", nullable: false),
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                Location = table.Column<string>(type: "text", nullable: true),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Inventories", x => x.IdInventory);
                table.ForeignKey(
                    name: "FK_Inventories_Products_IdProduct",
                    column: x => x.IdProduct,
                    principalTable: "Products",
                    principalColumn: "IdProduct",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                IdOrder = table.Column<Guid>(type: "uuid", nullable: false),
                IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                IdAddress = table.Column<Guid>(type: "uuid", nullable: false),
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                OrderNumber = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                Total = table.Column<decimal>(type: "numeric", nullable: false),
                IdTenant = table.Column<Guid>(type: "uuid", nullable: false),
                DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.IdOrder);
                table.ForeignKey(
                    name: "FK_Orders_Addresses_IdAddress",
                    column: x => x.IdAddress,
                    principalTable: "Addresses",
                    principalColumn: "IdAddress",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Products_IdProduct",
                    column: x => x.IdProduct,
                    principalTable: "Products",
                    principalColumn: "IdProduct",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Users_IdUser",
                    column: x => x.IdUser,
                    principalTable: "Users",
                    principalColumn: "IdUser",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_DateTimeStampTicks",
            table: "Addresses",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_DeleteDateTimeStampTicks",
            table: "Addresses",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_IdTenant",
            table: "Addresses",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_IdUser",
            table: "Addresses",
            column: "IdUser");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_DateTimeStampTicks",
            table: "Categories",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_DeleteDateTimeStampTicks",
            table: "Categories",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_IdParentCategory",
            table: "Categories",
            column: "IdParentCategory");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_IdTenant",
            table: "Categories",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_DateTimeStampTicks",
            table: "Inventories",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_DeleteDateTimeStampTicks",
            table: "Inventories",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_IdProduct",
            table: "Inventories",
            column: "IdProduct");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_IdTenant",
            table: "Inventories",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_DateTimeStampTicks",
            table: "Orders",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_DeleteDateTimeStampTicks",
            table: "Orders",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdAddress",
            table: "Orders",
            column: "IdAddress");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdProduct",
            table: "Orders",
            column: "IdProduct");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdTenant",
            table: "Orders",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdUser",
            table: "Orders",
            column: "IdUser");

        migrationBuilder.CreateIndex(
            name: "IX_Products_DateTimeStampTicks",
            table: "Products",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Products_DeleteDateTimeStampTicks",
            table: "Products",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Products_IdCategory",
            table: "Products",
            column: "IdCategory");

        migrationBuilder.CreateIndex(
            name: "IX_Products_IdTenant",
            table: "Products",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Users_DateTimeStampTicks",
            table: "Users",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Users_DeleteDateTimeStampTicks",
            table: "Users",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Users_FamilyName",
            table: "Users",
            column: "FamilyName");

        migrationBuilder.CreateIndex(
            name: "IX_Users_GivenName",
            table: "Users",
            column: "GivenName");

        migrationBuilder.CreateIndex(
            name: "IX_Users_IdTenant",
            table: "Users",
            column: "IdTenant");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Name",
            table: "Users",
            column: "Name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Inventories");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "Addresses");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
