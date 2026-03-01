using Invoices.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Core.InterfaceRepositories
{
    public interface IInvoiceRepository : IBaseRepository<Invoice>
    {
        Task<(IEnumerable<Invoice> Data, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search);
        Task<Invoice?> GetWithLineItemsAsync(int id);
        Task<bool> InvoiceNumberExistsAsync(string invoiceNumber, int? excludeId = null);
    }
}
