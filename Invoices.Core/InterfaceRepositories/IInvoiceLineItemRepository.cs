using Invoices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Core.InterfaceRepositories
{
    public interface IInvoiceLineItemRepository : IBaseRepository<InvoiceLineItem>
    {
        Task<IEnumerable<InvoiceLineItem>> GetByInvoiceIdAsync(int invoiceId);
    }
}
