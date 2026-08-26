using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO that represents an invoice with line items and payment state.
    /// </summary>
    public class InvoiceDto
    {
        /// <summary>
        /// Invoice identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Associated patient identifier.
        /// </summary>
        public int PatientId { get; set; }

        /// <summary>
        /// Total amount before insurance adjustments.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Amount covered by insurance.
        /// </summary>
        public decimal InsuranceCoveredAmount { get; set; }

        /// <summary>
        /// Net amount to be paid by the patient after insurance.
        /// </summary>
        public decimal AmountToPay { get; set; }

        /// <summary>
        /// Current invoice status.
        /// </summary>
        public InvoiceStatus InvoiceStatus { get; set; }

        /// <summary>
        /// Collection of invoice line items.
        /// </summary>
        public List<InvoiceItemDto> Items { get; set; }


    }
}
