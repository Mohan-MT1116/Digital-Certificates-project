using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalCertificates.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToCertificateTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CertificateTemplates",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CertificateTemplates");
        }
    }
}
