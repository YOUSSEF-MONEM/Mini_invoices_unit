using Invoices.Core.InterfaceRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Core
{
    public interface IUnitOfWork
    {
        IInvoiceRepository Invoices { get; }
        IInvoiceLineItemRepository InvoiceLineItems { get; }


        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}
