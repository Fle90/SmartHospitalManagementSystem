using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmartHospitalSystem.Core.Models
{
    public class Appointment
    {

        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime AppointmentDateTime { get; set; }
        public AppoinmentStatus Status { get; set; }
        public decimal Price { get; set; } = 30_000.00m;
        public string ? Notes { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int DoctorId { get; set; }
        public Prescription Prescription { get; set; }
        public Doctor Doctor { get; set; }
        public Invoice Invoice { get; set; }
        public ICollection<TestOrder> TestOrders { get; set; } = new List<TestOrder>();
    }
}
