using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceDTOs;
using System.Threading.Tasks;

namespace Invoices.Application.InterfaceServices
{
    public interface IInvoiceServices
    {
        Task<PagedResult<InvoiceDto>> GetAllAsync(int page, int pageSize, string? search);
        Task<InvoiceDto?> GetByIdAsync(int id);
        Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto);
        Task<InvoiceDto?> UpdateAsync(int id, UpdateInvoiceDto dto);
        Task<bool> DeleteAsync(int id);
    }
}