using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePerson_TINColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                    name: "TIN",
                    table: "Persons",
                    newName: "TaxIdentificationNumber");

            migrationBuilder.AlterColumn<string>(
                name: "TaxIdentificationNumber",
                table: "Persons",
                type: "varchar(10)",
                nullable: true,
                defaultValue: "ABCD123456",
                oldClrType: typeof(string),
                oldType: "varchar(8)",
                oldNullable: true,
                oldDefaultValue: "ABC123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("1739f67a-e490-449e-990a-66914560ea54"),
                column: "TaxIdentificationNumber",
                value: "ABCD123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("4e7c3b9a-72d1-4b7e-9f3a-225916f84812"),
                column: "TaxIdentificationNumber",
                value: "ABCD123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("82af5641-6924-4d8e-b12a-3309a471c56b"),
                column: "TaxIdentificationNumber",
                value: "ABCD123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("c20498db-4177-4a11-bc84-399081e64627"),
                column: "TaxIdentificationNumber",
                value: "ABCD123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("f29db42a-5a3d-4c3d-8e4a-8812739a4b8c"),
                column: "TaxIdentificationNumber",
                value: "ABCD123456");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TaxIdentificationNumber",
                table: "Persons",
                type: "varchar(8)",
                nullable: true,
                defaultValue: "ABC123456",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldNullable: true,
                oldDefaultValue: "ABCD123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("1739f67a-e490-449e-990a-66914560ea54"),
                column: "TaxIdentificationNumber",
                value: "ABC123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("4e7c3b9a-72d1-4b7e-9f3a-225916f84812"),
                column: "TaxIdentificationNumber",
                value: "ABC123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("82af5641-6924-4d8e-b12a-3309a471c56b"),
                column: "TaxIdentificationNumber",
                value: "ABC123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("c20498db-4177-4a11-bc84-399081e64627"),
                column: "TaxIdentificationNumber",
                value: "ABC123456");

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonID",
                keyValue: new Guid("f29db42a-5a3d-4c3d-8e4a-8812739a4b8c"),
                column: "TaxIdentificationNumber",
                value: "ABC123456");
        }
    }
}
