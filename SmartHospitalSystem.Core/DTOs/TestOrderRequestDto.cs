using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to create or query a laboratory test order.
    /// </summary>
    public class TestOrderRequestDto
    {
        /// <summary>
        /// Order identifier (when returning or updating an existing order).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identifier of the test catalog entry being ordered.
        /// </summary>
        public int TestCatalogId { get; set; }



        /// <summary>
        /// Optional associated appointment identifier.
        /// </summary>
        public int AppointmentId { get; set; }

    }
}
