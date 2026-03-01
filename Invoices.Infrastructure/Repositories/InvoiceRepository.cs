using Invoices.Core.Entities;
using Invoices.Core.InterfaceRepositories;
using Microsoft.EntityFrameworkCore;

namespace Invoices.Infrastructure.Repositories
{
    public class InvoiceRepository : BaseRepository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(InvoicesDbContext dbContext) : base(dbContext) { }

        public async Task<(IEnumerable<Invoice> Data, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search)
        {
            var query = _dbContext.Invoices
                .Include(x => x.LineItems)
                .AsNoTracking()
                .AsQueryable();

            // Search على InvoiceNumber أو CustomerName
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x =>
                    x.InvoiceNumber.ToLower().Contains(term) ||
                    x.CustomerName.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.InvoiceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Invoice?> GetWithLineItemsAsync(int id)
        {
            return await _dbContext.Invoices
                .Include(x => x.LineItems)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> InvoiceNumberExistsAsync(string invoiceNumber, int? excludeId = null)
        {
            var query = _dbContext.Invoices
                .AsNoTracking()
                .Where(x => x.InvoiceNumber == invoiceNumber);

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}