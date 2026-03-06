using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalCertificates.Migrations
{
    /// <inheritdoc />
    public partial class AddCertificateHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CertificateHash",
                table: "CertificateRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificateHash",
                table: "CertificateRequests");
        }
    }
}
