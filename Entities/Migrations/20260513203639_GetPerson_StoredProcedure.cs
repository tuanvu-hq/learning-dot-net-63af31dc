using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class GetPerson_StoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string SP_GetAllPersons = @"
            CREATE PROCEDURE [dbo].[GetAllPersons]
            AS BEGIN
                SELECT PersonID, PersonName, Email, DateOfBirth, Gender, CountryID, Address, ReceiveNewsLetters 
                FROM [dbo].[Persons]
            END
            ";

            migrationBuilder.Sql(SP_GetAllPersons);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string SP_GetAllPersons = @"
            DROP PROCEDURE [dbo].[GetAllPersons]
            ";

            migrationBuilder.Sql(SP_GetAllPersons);
        }
    }
}
