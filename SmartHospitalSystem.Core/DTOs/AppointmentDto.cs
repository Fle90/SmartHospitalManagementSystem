using SmartHospitalSystem.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{

    public class AppointmentDto
    {

        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string doctorSpecialization { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public AppoinmentStatus Status { get; set; }


    }
}
