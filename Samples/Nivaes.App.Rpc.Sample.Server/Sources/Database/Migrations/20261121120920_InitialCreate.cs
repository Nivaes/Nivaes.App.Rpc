using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nivaes.App.Rpc.Sample.Server.Sources.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    DateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false),
                    DeleteDateTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteDateTimeStampTicks = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.IdUser);
                });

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
                name: "IX_Users_Name",
                table: "Users",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
