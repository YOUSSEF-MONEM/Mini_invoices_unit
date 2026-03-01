using Invoices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Application.DTOs.InvoiceLineItemDTOs
{
    public class UpdateInvoiceLineItemDto
    {
        public int Id { get; set; }                 // محتاجه عشان نعرف هنعدل على إيه
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public UnitOfMeasurement UnitOfMeasure { get; set; }
        public decimal UnitPrice { get; set; }
    }

}
