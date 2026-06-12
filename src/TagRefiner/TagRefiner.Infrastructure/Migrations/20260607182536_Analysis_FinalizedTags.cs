using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TagRefiner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Analysis_FinalizedTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FinalizedTags",
                table: "ResumeAnalyses",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinalizedTags",
                table: "ResumeAnalyses");
        }
    }
}
