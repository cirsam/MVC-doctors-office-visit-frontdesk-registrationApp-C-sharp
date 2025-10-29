using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace registrationApp.Migrations
{
    /// <inheritdoc />
    public partial class fixthemigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "RegistrationsListItemsOptions",
                columns: table => new
                {
                    RegistrationsListItemsOptionsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    displayText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationRregistratonIds = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationsListItemsOptions", x => x.RegistrationsListItemsOptionsId);
                    table.ForeignKey(
                        name: "FK_RegistrationsListItemsOptions_Registrations_RegistrationRregistratonIds",
                        column: x => x.RegistrationRregistratonIds,
                        principalTable: "Registrations",
                        principalColumn: "RregistratonIds");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationsListItemsOptions_RegistrationRregistratonIds",
                table: "RegistrationsListItemsOptions",
                column: "RegistrationRregistratonIds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationsListItemsOptions");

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
    }
}
