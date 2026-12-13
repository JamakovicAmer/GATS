using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPipelineStages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PipelineStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    JobPostId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    StageType = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipelineStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PipelineStages_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PipelineStages_JobPosts_JobPostId",
                        column: x => x.JobPostId,
                        principalTable: "JobPosts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PipelineStages_CompanyId",
                table: "PipelineStages",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PipelineStages_JobPostId_SortOrder",
                table: "PipelineStages",
                columns: new[] { "JobPostId", "SortOrder" });

            // job posts created before this migration get the system stages
            // (same names and order as PipelineStageEntity.CreateSystemStages: Applied 2, Hired 3, Rejected 4)
            migrationBuilder.Sql(@"
INSERT INTO PipelineStages (CompanyId, JobPostId, Name, SortOrder, StageType, IsDeleted, CreatedAtUtc)
SELECT p.CompanyId, p.Id, s.Name, s.SortOrder, s.StageType, 0, SYSUTCDATETIME()
FROM JobPosts p
CROSS JOIN (VALUES ('Applied', 1, 2), ('Hired', 2, 3), ('Rejected', 3, 4)) AS s(Name, SortOrder, StageType)
WHERE NOT EXISTS (SELECT 1 FROM PipelineStages x WHERE x.JobPostId = p.Id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PipelineStages");
        }
    }
}
