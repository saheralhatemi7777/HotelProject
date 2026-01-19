using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel.Infstructior.Migrations
{
    /// <inheritdoc />
    public partial class itemsandinvRelashonShep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Items_ItemType",
                table: "Items",
                column: "ItemType");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Inventory_ItemType",
                table: "Items",
                column: "ItemType",
                principalTable: "Inventory",
                principalColumn: "InventoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Inventory_ItemType",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_ItemType",
                table: "Items");
        }
    }
}
