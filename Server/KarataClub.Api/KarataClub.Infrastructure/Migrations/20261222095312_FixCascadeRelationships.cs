using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KarataClub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BeltRankFiles_BeltRanks_BeltRankId",
                table: "BeltRankFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_BeltTests_Payments_PaymentId",
                table: "BeltTests");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Courses_CourseId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Members_MemberId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Payments_PaymentId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_People_PersonId",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_People_PersonId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Payments_PaymentId",
                table: "Subscriptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments");

            migrationBuilder.RenameTable(
                name: "Enrollments",
                newName: "CourseEnrollments");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_PaymentId",
                table: "CourseEnrollments",
                newName: "IX_CourseEnrollments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_MemberId",
                table: "CourseEnrollments",
                newName: "IX_CourseEnrollments_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_CourseId",
                table: "CourseEnrollments",
                newName: "IX_CourseEnrollments_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseEnrollments",
                table: "CourseEnrollments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BeltRankFiles_BeltRanks_BeltRankId",
                table: "BeltRankFiles",
                column: "BeltRankId",
                principalTable: "BeltRanks",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BeltTests_Payments_PaymentId",
                table: "BeltTests",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollments_Courses_CourseId",
                table: "CourseEnrollments",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollments_Members_MemberId",
                table: "CourseEnrollments",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollments_Payments_PaymentId",
                table: "CourseEnrollments",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_People_PersonId",
                table: "Instructors",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_People_PersonId",
                table: "Members",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Payments_PaymentId",
                table: "Subscriptions",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BeltRankFiles_BeltRanks_BeltRankId",
                table: "BeltRankFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_BeltTests_Payments_PaymentId",
                table: "BeltTests");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollments_Courses_CourseId",
                table: "CourseEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollments_Members_MemberId",
                table: "CourseEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollments_Payments_PaymentId",
                table: "CourseEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_People_PersonId",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_People_PersonId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Payments_PaymentId",
                table: "Subscriptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseEnrollments",
                table: "CourseEnrollments");

            migrationBuilder.RenameTable(
                name: "CourseEnrollments",
                newName: "Enrollments");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollments_PaymentId",
                table: "Enrollments",
                newName: "IX_Enrollments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollments_MemberId",
                table: "Enrollments",
                newName: "IX_Enrollments_MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollments_CourseId",
                table: "Enrollments",
                newName: "IX_Enrollments_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BeltRankFiles_BeltRanks_BeltRankId",
                table: "BeltRankFiles",
                column: "BeltRankId",
                principalTable: "BeltRanks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BeltTests_Payments_PaymentId",
                table: "BeltTests",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Courses_CourseId",
                table: "Enrollments",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Members_MemberId",
                table: "Enrollments",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Payments_PaymentId",
                table: "Enrollments",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_People_PersonId",
                table: "Instructors",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_People_PersonId",
                table: "Members",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Payments_PaymentId",
                table: "Subscriptions",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
