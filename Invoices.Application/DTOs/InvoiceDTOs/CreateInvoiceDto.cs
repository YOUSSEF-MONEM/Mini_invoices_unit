using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Application.DTOs.InvoiceDTOs
{
    public class CreateInvoiceDto
    {
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public List<CreateInvoiceLineItemDto> LineItems { get; set; } = new();
    }
}
