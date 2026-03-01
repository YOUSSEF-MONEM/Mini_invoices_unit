using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using Invoices.Application.InterfaceServices;
using Invoices.Core;
using Invoices.Core.Entities;
using Invoices.Core.Exceptions;
using System.Threading.Tasks;

namespace Invoices.Application.Services
{
    public class InvoiceLineItemServices : IInvoiceLineItemServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceLineItemServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InvoiceLineItemDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.InvoiceLineItems.GetByIdAsync(id);
            return item is null ? null : MapToDto(item);
        }

        public async Task<InvoiceLineItemDto> AddToInvoiceAsync(int invoiceId, CreateInvoiceLineItemDto dto)
        {
            // تأكد إن الـ Invoice موجودة
            var invoice = await _unitOfWork.Invoices.GetWithLineItemsAsync(invoiceId);
            if (invoice is null)
                throw new DomainException($"Invoice with id {invoiceId} not found.");

            var lineItem = InvoiceLineItem.Create(
                dto.ItemCode,
                dto.ItemName,
                dto.Quantity,
                dto.UnitOfMeasure,
                dto.UnitPrice);

            invoice.LineItems.Add(lineItem);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(lineItem);
        }

        public async Task<InvoiceLineItemDto?> UpdateAsync(int id, UpdateInvoiceLineItemDto dto)
        {
            var item = await _unitOfWork.InvoiceLineItems.GetByIdAsync(id);
            if (item is null) return null;

            item.Update(dto.ItemCode, dto.ItemName, dto.Quantity, dto.UnitOfMeasure, dto.UnitPrice);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(item);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _unitOfWork.InvoiceLineItems.GetByIdAsync(id);
            if (item is null) return false;

            await _unitOfWork.InvoiceLineItems.DeleteAsync(item);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // ─── Mapper ───────────────────────────────────────────
        private static InvoiceLineItemDto MapToDto(InvoiceLineItem item) => new()
        {
            Id = item.Id,
            ItemCode = item.ItemCode,
            ItemName = item.ItemName,
            Quantity = item.Quantity,
            UnitOfMeasure = item.UnitOfMeasure.ToString(),
            UnitPrice = item.UnitPrice,
            LineTotal = item.LineTotal
        };
    }
}