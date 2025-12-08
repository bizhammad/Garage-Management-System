using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMS_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_AttendanceSession_SessionID",
                table: "Attendance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttendanceSession",
                table: "AttendanceSession");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "Attendance");

            migrationBuilder.RenameTable(
                name: "AttendanceSession",
                newName: "AttendanceSessions");

            migrationBuilder.AddColumn<int>(
                name: "AttendanceId",
                table: "Attendance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "AttendanceSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AttendanceSessions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttendanceSessions",
                table: "AttendanceSessions",
                column: "SessionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_AttendanceSessions_SessionID",
                table: "Attendance",
                column: "SessionID",
                principalTable: "AttendanceSessions",
                principalColumn: "SessionID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_AttendanceSessions_SessionID",
                table: "Attendance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttendanceSessions",
                table: "AttendanceSessions");

            migrationBuilder.DropColumn(
                name: "AttendanceId",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AttendanceSessions");

            migrationBuilder.RenameTable(
                name: "AttendanceSessions",
                newName: "AttendanceSession");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "Attendance",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "AttendanceSession",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttendanceSession",
                table: "AttendanceSession",
                column: "SessionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_AttendanceSession_SessionID",
                table: "Attendance",
                column: "SessionID",
                principalTable: "AttendanceSession",
                principalColumn: "SessionID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
