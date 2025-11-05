using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logisticstask.Migrations
{
    /// <inheritdoc />
    public partial class isdelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isdeleted",
                table: "VendorContactPerson",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isdeleted",
                table: "VendorContactPerson");
        }
    }
}
