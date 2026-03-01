using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using System.Threading.Tasks;

namespace Invoices.Application.InterfaceServices
{
    public interface IInvoiceLineItemServices
    {
        Task<InvoiceLineItemDto?> GetByIdAsync(int id);
        Task<InvoiceLineItemDto> AddToInvoiceAsync(int invoiceId, CreateInvoiceLineItemDto dto);
        Task<InvoiceLineItemDto?> UpdateAsync(int id, UpdateInvoiceLineItemDto dto);
        Task<bool> DeleteAsync(int id);
    }
}