using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryEfCore.Migrations
{
    /// <inheritdoc />
    public partial class removeLoanCollectionFromLoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Loans_LoanId1",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_LoanId1",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "LoanId1",
                table: "Loans");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LoanId1",
                table: "Loans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_LoanId1",
                table: "Loans",
                column: "LoanId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Loans_LoanId1",
                table: "Loans",
                column: "LoanId1",
                principalTable: "Loans",
                principalColumn: "LoanId");
        }
    }
}
