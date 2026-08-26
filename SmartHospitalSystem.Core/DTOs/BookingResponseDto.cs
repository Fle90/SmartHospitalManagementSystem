using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class BookingResponseDto
    {
        public AppointmentDto Appointment { get; set; }
        public InvoiceDto Invoice { get; set; }
    }
}
