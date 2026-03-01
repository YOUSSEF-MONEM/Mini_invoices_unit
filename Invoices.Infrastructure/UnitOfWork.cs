using Invoices.Core;
using Invoices.Core.InterfaceRepositories;
using Invoices.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InvoicesDbContext _context;

        public UnitOfWork(InvoicesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        private IInvoiceRepository? _invoices;
        private IInvoiceLineItemRepository? _invoiceLineItems;


        public IInvoiceRepository Invoices => _invoices ??= new InvoiceRepository(_context);
        public IInvoiceLineItemRepository InvoiceLineItems => _invoiceLineItems ??= new InvoiceLineItemRepository(_context);


        public async Task<int> SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        public int SaveChanges() =>
            _context.SaveChanges();
    }
}
