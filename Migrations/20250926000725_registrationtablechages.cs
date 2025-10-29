using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace registrationApp.Migrations
{
    /// <inheritdoc />
    public partial class registrationtablechages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RegTypeId",
                table: "Registrations",
                newName: "SelectedRegistrationTypeId");

            migrationBuilder.AddColumn<int>(
                name: "RegistrationRregistratonIds1",
                table: "RegistrationsListItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationsListItem_RegistrationRregistratonIds1",
                table: "RegistrationsListItem",
                column: "RegistrationRregistratonIds1");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationsListItem_Registrations_RegistrationRregistratonIds1",
                table: "RegistrationsListItem",
                column: "RegistrationRregistratonIds1",
                principalTable: "Registrations",
                principalColumn: "RregistratonIds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationsListItem_Registrations_RegistrationRregistratonIds1",
                table: "RegistrationsListItem");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationsListItem_RegistrationRregistratonIds1",
                table: "RegistrationsListItem");

            migrationBuilder.DropColumn(
                name: "RegistrationRregistratonIds1",
                table: "RegistrationsListItem");

            migrationBuilder.RenameColumn(
                name: "SelectedRegistrationTypeId",
                table: "Registrations",
                newName: "RegTypeId");
        }
    }
}
