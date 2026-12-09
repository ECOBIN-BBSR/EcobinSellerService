using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcobinSellerService.Infrastructure.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOtpTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserOtps",
                table: "UserOtps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PendingRegistrations",
                table: "PendingRegistrations");

            migrationBuilder.RenameTable(
                name: "UserOtps",
                newName: "user_otps");

            migrationBuilder.RenameTable(
                name: "PendingRegistrations",
                newName: "pending_registrations");

            migrationBuilder.RenameIndex(
                name: "IX_UserOtps_ExpiresAt",
                table: "user_otps",
                newName: "IX_user_otps_ExpiresAt");

            migrationBuilder.RenameIndex(
                name: "IX_UserOtps_Email_Purpose_IsUsed",
                table: "user_otps",
                newName: "IX_user_otps_Email_Purpose_IsUsed");

            migrationBuilder.RenameIndex(
                name: "IX_UserOtps_ChallengeId",
                table: "user_otps",
                newName: "IX_user_otps_ChallengeId");

            migrationBuilder.RenameIndex(
                name: "IX_PendingRegistrations_Email",
                table: "pending_registrations",
                newName: "IX_pending_registrations_Email");

            migrationBuilder.RenameIndex(
                name: "IX_PendingRegistrations_ChallengeId",
                table: "pending_registrations",
                newName: "IX_pending_registrations_ChallengeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_otps",
                table: "user_otps",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_pending_registrations",
                table: "pending_registrations",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_user_otps",
                table: "user_otps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_pending_registrations",
                table: "pending_registrations");

            migrationBuilder.RenameTable(
                name: "user_otps",
                newName: "UserOtps");

            migrationBuilder.RenameTable(
                name: "pending_registrations",
                newName: "PendingRegistrations");

            migrationBuilder.RenameIndex(
                name: "IX_user_otps_ExpiresAt",
                table: "UserOtps",
                newName: "IX_UserOtps_ExpiresAt");

            migrationBuilder.RenameIndex(
                name: "IX_user_otps_Email_Purpose_IsUsed",
                table: "UserOtps",
                newName: "IX_UserOtps_Email_Purpose_IsUsed");

            migrationBuilder.RenameIndex(
                name: "IX_user_otps_ChallengeId",
                table: "UserOtps",
                newName: "IX_UserOtps_ChallengeId");

            migrationBuilder.RenameIndex(
                name: "IX_pending_registrations_Email",
                table: "PendingRegistrations",
                newName: "IX_PendingRegistrations_Email");

            migrationBuilder.RenameIndex(
                name: "IX_pending_registrations_ChallengeId",
                table: "PendingRegistrations",
                newName: "IX_PendingRegistrations_ChallengeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserOtps",
                table: "UserOtps",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PendingRegistrations",
                table: "PendingRegistrations",
                column: "Id");
        }
    }
}
