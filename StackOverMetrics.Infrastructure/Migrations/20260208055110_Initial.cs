using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StackOverMetrics.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    AccountId = table.Column<long>(type: "bigint", nullable: false),
                    Reputation = table.Column<int>(type: "integer", nullable: true),
                    AcceptRate = table.Column<int>(type: "integer", nullable: true),
                    ProfileImage = table.Column<string>(type: "text", nullable: true),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    Link = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "QuestionMetrics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CalculatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionMetrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OwnerMetrics",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    Reputation = table.Column<double>(type: "double precision", nullable: false),
                    AcceptRate = table.Column<double>(type: "double precision", nullable: false),
                    MaxReputation = table.Column<int>(type: "integer", nullable: false),
                    MaxAcceptRate = table.Column<int>(type: "integer", nullable: false),
                    CalculatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    WeightedScore = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerMetrics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerMetrics_Owners_UserId",
                        column: x => x.UserId,
                        principalTable: "Owners",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    OwnerId = table.Column<long>(type: "bigint", nullable: false),
                    IsAnswered = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<long>(type: "bigint", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: true),
                    ClosedDate = table.Column<long>(type: "bigint", nullable: true),
                    AcceptedAnswerId = table.Column<int>(type: "integer", nullable: true),
                    AnswerCount = table.Column<int>(type: "integer", nullable: true),
                    LastActivityDate = table.Column<long>(type: "bigint", nullable: true),
                    Link = table.Column<string>(type: "text", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: true),
                    ClosedReason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.QuestionId);
                    table.ForeignKey(
                        name: "FK_Questions_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuestionMetricDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QuestionMetricId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    AnswerCount = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<double>(type: "double precision", nullable: false),
                    MaxScore = table.Column<double>(type: "double precision", nullable: false),
                    MaxViews = table.Column<double>(type: "double precision", nullable: false),
                    MaxAnswers = table.Column<double>(type: "double precision", nullable: false),
                    NormalizedScore = table.Column<double>(type: "double precision", nullable: false),
                    NormalizedViews = table.Column<double>(type: "double precision", nullable: false),
                    NormalizedAnswers = table.Column<double>(type: "double precision", nullable: false),
                    WeightedScore = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionMetricDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionMetricDetails_QuestionMetrics_QuestionMetricId",
                        column: x => x.QuestionMetricId,
                        principalTable: "QuestionMetrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionMetricDetails_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "QuestionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OwnerMetrics_UserId_CalculatedAt",
                table: "OwnerMetrics",
                columns: new[] { "UserId", "CalculatedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionMetricDetails_QuestionId",
                table: "QuestionMetricDetails",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionMetricDetails_QuestionMetricId_QuestionId",
                table: "QuestionMetricDetails",
                columns: new[] { "QuestionMetricId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionMetrics_CalculatedAt",
                table: "QuestionMetrics",
                column: "CalculatedAt",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Questions_OwnerId",
                table: "Questions",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OwnerMetrics");

            migrationBuilder.DropTable(
                name: "QuestionMetricDetails");

            migrationBuilder.DropTable(
                name: "QuestionMetrics");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Owners");
        }
    }
}
