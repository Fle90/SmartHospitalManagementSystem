using SmartHospitalSystem.Core.Models.Enums;

namespace SmartHospitalSystem.Core.DTOs
{
    public class AppointmentMedicalViewDto
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public AppoinmentStatus Status { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;
        public string ? Notes { get; set; }
        public List<TestOrderMedicalViewDto> TestOrders { get; set; } = new();
        public List<PrescriptionMedicalViewDto> Prescriptions { get; set; } = new();

    }
}
