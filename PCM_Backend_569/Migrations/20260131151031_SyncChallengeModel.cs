using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCM_Backend_569.Migrations
{
    /// <inheritdoc />
    public partial class SyncChallengeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_569_Challenges_569_Members_AcceptorId",
                table: "569_Challenges");

            migrationBuilder.DropForeignKey(
                name: "FK_569_Challenges_569_Members_CreatorId",
                table: "569_Challenges");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "569_Challenges",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "CreatorId",
                table: "569_Challenges",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "AcceptorId",
                table: "569_Challenges",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "CurrentPlayers",
                table: "569_Challenges",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Level",
                table: "569_Challenges",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "569_Challenges",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MaxPlayers",
                table: "569_Challenges",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Time",
                table: "569_Challenges",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_569_Challenges_AspNetUsers_AcceptorId",
                table: "569_Challenges",
                column: "AcceptorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_569_Challenges_AspNetUsers_CreatorId",
                table: "569_Challenges",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_569_Challenges_AspNetUsers_AcceptorId",
                table: "569_Challenges");

            migrationBuilder.DropForeignKey(
                name: "FK_569_Challenges_AspNetUsers_CreatorId",
                table: "569_Challenges");

            migrationBuilder.DropColumn(
                name: "CurrentPlayers",
                table: "569_Challenges");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "569_Challenges");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "569_Challenges");

            migrationBuilder.DropColumn(
                name: "MaxPlayers",
                table: "569_Challenges");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "569_Challenges");

            migrationBuilder.UpdateData(
                table: "569_Challenges",
                keyColumn: "Description",
                keyValue: null,
                column: "Description",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "569_Challenges",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "CreatorId",
                table: "569_Challenges",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "AcceptorId",
                table: "569_Challenges",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_569_Challenges_569_Members_AcceptorId",
                table: "569_Challenges",
                column: "AcceptorId",
                principalTable: "569_Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_569_Challenges_569_Members_CreatorId",
                table: "569_Challenges",
                column: "CreatorId",
                principalTable: "569_Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
