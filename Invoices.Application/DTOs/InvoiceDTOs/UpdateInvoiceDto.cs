using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Application.DTOs.InvoiceDTOs
{
    public class UpdateInvoiceDto
    {
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
    }
}
