using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    public class TestOrderResponseDto
    {
        public TestOrderDto TestOrder { get; set; }
        public InvoiceItemDto Invoice { get; set; }
    }
}
