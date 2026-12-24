using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nivaes.App.Rpc.Sample.Server.Sources.Database.Migrations;

/// <inheritdoc />
public partial class _20261224160057_MakeDeleteDateTimeStampTicksNullable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "DeleteDateTimeStampTicks",
            table: "Users",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "DeleteDateTimeStampTicks",
            table: "Users",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);
    }
}
