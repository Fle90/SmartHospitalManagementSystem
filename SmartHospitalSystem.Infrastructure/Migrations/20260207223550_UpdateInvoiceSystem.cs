using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHospitalSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInvoiceSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_Appointments_AppointmentId",
                table: "TestOrders");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_AppointmentId",
                table: "Invoices");

            migrationBuilder.AlterColumn<int>(
                name: "AppointmentId",
                table: "TestOrders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrescriptionId",
                table: "InvoiceItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestOrderId",
                table: "InvoiceItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_AppointmentId",
                table: "Invoices",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_PrescriptionId",
                table: "InvoiceItems",
                column: "PrescriptionId",
                unique: true,
                filter: "[PrescriptionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_TestOrderId",
                table: "InvoiceItems",
                column: "TestOrderId",
                unique: true,
                filter: "[TestOrderId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItems_Prescriptions_PrescriptionId",
                table: "InvoiceItems",
                column: "PrescriptionId",
                principalTable: "Prescriptions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItems_TestOrders_TestOrderId",
                table: "InvoiceItems",
                column: "TestOrderId",
                principalTable: "TestOrders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_Appointments_AppointmentId",
                table: "TestOrders",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItems_Prescriptions_PrescriptionId",
                table: "InvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItems_TestOrders_TestOrderId",
                table: "InvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TestOrders_Appointments_AppointmentId",
                table: "TestOrders");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_AppointmentId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceItems_PrescriptionId",
                table: "InvoiceItems");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceItems_TestOrderId",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "PrescriptionId",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "TestOrderId",
                table: "InvoiceItems");

            migrationBuilder.AlterColumn<int>(
                name: "AppointmentId",
                table: "TestOrders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_AppointmentId",
                table: "Invoices",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TestOrders_Appointments_AppointmentId",
                table: "TestOrders",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id");
        }
    }
}
