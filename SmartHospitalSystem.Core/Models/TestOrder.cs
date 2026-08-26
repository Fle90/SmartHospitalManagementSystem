using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class TestOrder
    {
        public int Id { get; set; }
        public int TestCatalogId { get; set; }
        public TestCatalog TestCatalog { get; set; }
        public TestOrderStatus Status { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public TestResult TestResult { get; set; }
        public DateTime OrderedOn { get; set; }

        public InvoiceItem invoiceItems { get; set; }
    }
}
