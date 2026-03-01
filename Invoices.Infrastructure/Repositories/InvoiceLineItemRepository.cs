using Invoices.Core.Entities;
using Invoices.Core.InterfaceRepositories;
using Microsoft.EntityFrameworkCore;

namespace Invoices.Infrastructure.Repositories
{
    public class InvoiceLineItemRepository : BaseRepository<InvoiceLineItem>, IInvoiceLineItemRepository
    {
        public InvoiceLineItemRepository(InvoicesDbContext dbContext) : base(dbContext) { }

        public async Task<IEnumerable<InvoiceLineItem>> GetByInvoiceIdAsync(int invoiceId)
        {
            return await _dbContext.InvoiceLineItems
                .AsNoTracking()
                .Where(x => x.InvoiceId == invoiceId)
                .OrderBy(x => x.Id)
                .ToListAsync();
        }
    }
}