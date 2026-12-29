using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nivaes.App.Rpc.Sample.Server.Sources.Database.Migrations;

/// <inheritdoc />
public partial class _20261229105309_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Relationals");

        migrationBuilder.CreateTable(
            name: "Categories",
            schema: "Relationals",
            columns: table => new
            {
                IdCategory = table.Column<Guid>(type: "uuid", nullable: false),
                IdParentCategory = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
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
                    principalSchema: "Relationals",
                    principalTable: "Categories",
                    principalColumn: "IdCategory",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            schema: "Relationals",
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
            schema: "Relationals",
            columns: table => new
            {
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                IdCategory = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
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
                    principalSchema: "Relationals",
                    principalTable: "Categories",
                    principalColumn: "IdCategory",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Addresses",
            schema: "Relationals",
            columns: table => new
            {
                IdAddress = table.Column<Guid>(type: "uuid", nullable: false),
                IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                Street = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                PostalCode = table.Column<string>(type: "text", nullable: true),
                Country = table.Column<string>(type: "text", nullable: true),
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
                    principalSchema: "Relationals",
                    principalTable: "Users",
                    principalColumn: "IdUser",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Inventories",
            schema: "Relationals",
            columns: table => new
            {
                IdInventory = table.Column<Guid>(type: "uuid", nullable: false),
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                Location = table.Column<string>(type: "text", nullable: true),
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
                    principalSchema: "Relationals",
                    principalTable: "Products",
                    principalColumn: "IdProduct",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            schema: "Relationals",
            columns: table => new
            {
                IdOrder = table.Column<Guid>(type: "uuid", nullable: false),
                IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                IdAddress = table.Column<Guid>(type: "uuid", nullable: false),
                IdProduct = table.Column<Guid>(type: "uuid", nullable: false),
                OrderNumber = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                Total = table.Column<decimal>(type: "numeric", nullable: false),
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
                    principalSchema: "Relationals",
                    principalTable: "Addresses",
                    principalColumn: "IdAddress",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Products_IdProduct",
                    column: x => x.IdProduct,
                    principalSchema: "Relationals",
                    principalTable: "Products",
                    principalColumn: "IdProduct",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Users_IdUser",
                    column: x => x.IdUser,
                    principalSchema: "Relationals",
                    principalTable: "Users",
                    principalColumn: "IdUser",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_DateTimeStampTicks",
            schema: "Relationals",
            table: "Addresses",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Addresses",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_IdUser",
            schema: "Relationals",
            table: "Addresses",
            column: "IdUser");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_DateTimeStampTicks",
            schema: "Relationals",
            table: "Categories",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Categories",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_IdParentCategory",
            schema: "Relationals",
            table: "Categories",
            column: "IdParentCategory");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_DateTimeStampTicks",
            schema: "Relationals",
            table: "Inventories",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Inventories",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Inventories_IdProduct",
            schema: "Relationals",
            table: "Inventories",
            column: "IdProduct");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_DateTimeStampTicks",
            schema: "Relationals",
            table: "Orders",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Orders",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdAddress",
            schema: "Relationals",
            table: "Orders",
            column: "IdAddress");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdProduct",
            schema: "Relationals",
            table: "Orders",
            column: "IdProduct");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_IdUser",
            schema: "Relationals",
            table: "Orders",
            column: "IdUser");

        migrationBuilder.CreateIndex(
            name: "IX_Products_DateTimeStampTicks",
            schema: "Relationals",
            table: "Products",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Products_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Products",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Products_IdCategory",
            schema: "Relationals",
            table: "Products",
            column: "IdCategory");

        migrationBuilder.CreateIndex(
            name: "IX_Users_DateTimeStampTicks",
            schema: "Relationals",
            table: "Users",
            column: "DateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Users_DeleteDateTimeStampTicks",
            schema: "Relationals",
            table: "Users",
            column: "DeleteDateTimeStampTicks");

        migrationBuilder.CreateIndex(
            name: "IX_Users_FamilyName",
            schema: "Relationals",
            table: "Users",
            column: "FamilyName");

        migrationBuilder.CreateIndex(
            name: "IX_Users_GivenName",
            schema: "Relationals",
            table: "Users",
            column: "GivenName");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Name",
            schema: "Relationals",
            table: "Users",
            column: "Name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Inventories",
            schema: "Relationals");

        migrationBuilder.DropTable(
            name: "Orders",
            schema: "Relationals");

        migrationBuilder.DropTable(
            name: "Addresses",
            schema: "Relationals");

        migrationBuilder.DropTable(
            name: "Products",
            schema: "Relationals");

        migrationBuilder.DropTable(
            name: "Users",
            schema: "Relationals");

        migrationBuilder.DropTable(
            name: "Categories",
            schema: "Relationals");
    }
}
