using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Application.DTOs.InvoiceDTOs
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public List<InvoiceLineItemDto> LineItems { get; set; } = new();
    }
}
