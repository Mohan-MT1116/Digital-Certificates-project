using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalCertificates.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTemplatePositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "QrPositionX",
                table: "CertificateTemplates",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "QrPositionY",
                table: "CertificateTemplates",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "QrSize",
                table: "CertificateTemplates",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QrPositionX",
                table: "CertificateTemplates");

            migrationBuilder.DropColumn(
                name: "QrPositionY",
                table: "CertificateTemplates");

            migrationBuilder.DropColumn(
                name: "QrSize",
                table: "CertificateTemplates");
        }
    }
}
