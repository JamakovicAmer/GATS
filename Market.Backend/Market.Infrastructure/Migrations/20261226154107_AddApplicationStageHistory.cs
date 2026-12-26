using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationStageHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationStageHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    FromStageId = table.Column<int>(type: "int", nullable: true),
                    ToStageId = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: true),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationStageHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationStageHistory_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationStageHistory_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationStageHistory_PipelineStages_FromStageId",
                        column: x => x.FromStageId,
                        principalTable: "PipelineStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationStageHistory_PipelineStages_ToStageId",
                        column: x => x.ToStageId,
                        principalTable: "PipelineStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationStageHistory_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageHistory_ApplicationId_ChangedAtUtc",
                table: "ApplicationStageHistory",
                columns: new[] { "ApplicationId", "ChangedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageHistory_ChangedByUserId",
                table: "ApplicationStageHistory",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageHistory_CompanyId",
                table: "ApplicationStageHistory",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageHistory_FromStageId",
                table: "ApplicationStageHistory",
                column: "FromStageId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageHistory_ToStageId",
                table: "ApplicationStageHistory",
                column: "ToStageId");

            // existing applications get the first row of their history (the application itself), so no history is empty;
            // the row points to the stage the application is in today, because earlier moves were not recorded
            migrationBuilder.Sql(@"
INSERT INTO ApplicationStageHistory (CompanyId, ApplicationId, FromStageId, ToStageId, ChangedByUserId, ChangedAtUtc, IsDeleted, CreatedAtUtc)
SELECT a.CompanyId, a.Id, NULL, a.CurrentStageId, NULL, a.AppliedAtUtc, 0, a.AppliedAtUtc
FROM Applications a
WHERE a.CurrentStageId IS NOT NULL AND a.IsDeleted = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationStageHistory");
        }
    }
}
