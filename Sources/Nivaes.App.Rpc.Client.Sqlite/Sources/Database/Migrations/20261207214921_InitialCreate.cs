using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nivaes.App.Rpc.Client.Sqlite.Sources.Database.Migrations;

/// <inheritdoc />
public partial class _20261207214921_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SyncData",
            columns: table => new
            {
                Id = table.Column<string>(type: "TEXT", nullable: false),
                EntityType = table.Column<uint>(type: "INTEGER", nullable: false),
                Data = table.Column<byte[]>(type: "BLOB", nullable: false),
                TimeStampTicks = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SyncData", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SyncSetting",
            columns: table => new
            {
                Key = table.Column<string>(type: "TEXT", nullable: false),
                Value = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SyncSetting", x => x.Key);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SyncData_TimeStampTicks",
            table: "SyncData",
            column: "TimeStampTicks");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SyncData");

        migrationBuilder.DropTable(
            name: "SyncSetting");
    }
}
