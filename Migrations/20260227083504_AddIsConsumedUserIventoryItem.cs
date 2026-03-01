using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace onigiri.Migrations
{
    /// <inheritdoc />
    public partial class AddIsConsumedUserIventoryItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsConsumed",
                table: "UserInventoryItems",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsConsumed",
                table: "UserInventoryItems");
        }
    }
}
