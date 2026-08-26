using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO describing a doctor's weekly availability slot.
    /// </summary>
    public class DoctorScheduleDto
    {
        /// <summary>
        /// Schedule entry identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Day of week this schedule applies to.
        /// </summary>
        public DayOfWeek DayOfWeek { get; set; }

        /// <summary>
        /// Slot start time of day.
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// Slot end time of day.
        /// </summary>
        public TimeSpan EndTime { get; set; }
    }

}
