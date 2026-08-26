using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.Models.Enums
{
    public enum PrescriptionStatus
    {
        PendingPayment,
        ReadyToDispense,
        Dispensed,
        Cancelled 
    }
}
