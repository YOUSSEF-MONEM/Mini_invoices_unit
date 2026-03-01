using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Application.DTOs.InvoiceLineItemDTOs
{
    public class InvoiceLineItemDto
    {
        public int Id { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public string UnitOfMeasure { get; set; }   // string عشان الـ client يقرأها بسهولة
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
