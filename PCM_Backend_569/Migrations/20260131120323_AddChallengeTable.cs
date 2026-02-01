using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCM_Backend_569.Migrations
{
    /// <inheritdoc />
    public partial class AddChallengeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartTime",
                table: "569_Bookings",
                type: "time(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                table: "569_Bookings",
                type: "time(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AddColumn<DateTime>(
                name: "BookingDate",
                table: "569_Bookings",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CourtName",
                table: "569_Bookings",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "569_Bookings",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "569_Challenges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Rating = table.Column<double>(type: "double", nullable: false),
                    CreatorId = table.Column<int>(type: "int", nullable: false),
                    AcceptorId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_569_Challenges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_569_Challenges_569_Members_AcceptorId",
                        column: x => x.AcceptorId,
                        principalTable: "569_Members",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_569_Challenges_569_Members_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "569_Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_569_Bookings_MemberId",
                table: "569_Bookings",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_569_Challenges_AcceptorId",
                table: "569_Challenges",
                column: "AcceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_569_Challenges_CreatorId",
                table: "569_Challenges",
                column: "CreatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_569_Bookings_569_Members_MemberId",
                table: "569_Bookings",
                column: "MemberId",
                principalTable: "569_Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_569_Bookings_569_Members_MemberId",
                table: "569_Bookings");

            migrationBuilder.DropTable(
                name: "569_Challenges");

            migrationBuilder.DropIndex(
                name: "IX_569_Bookings_MemberId",
                table: "569_Bookings");

            migrationBuilder.DropColumn(
                name: "BookingDate",
                table: "569_Bookings");

            migrationBuilder.DropColumn(
                name: "CourtName",
                table: "569_Bookings");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "569_Bookings");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "569_Bookings",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time(6)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "569_Bookings",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time(6)");
        }
    }
}
