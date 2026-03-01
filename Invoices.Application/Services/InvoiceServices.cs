using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceDTOs;
using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using Invoices.Application.InterfaceServices;
using Invoices.Core;
using Invoices.Core.Entities;
using Invoices.Core.Exceptions;
using System.Linq;
using System.Threading.Tasks;

namespace Invoices.Application.Services
{
    public class InvoiceServices : IInvoiceServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<InvoiceDto>> GetAllAsync(int page, int pageSize, string? search)
        {
            var (data, totalCount) = await _unitOfWork.Invoices.GetPagedAsync(page, pageSize, search);

            return new PagedResult<InvoiceDto>
            {
                Data = data.Select(MapToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<InvoiceDto?> GetByIdAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetWithLineItemsAsync(id);
            return invoice is null ? null : MapToDto(invoice);
        }

        public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto)
        {
            // تأكد إن الـ InvoiceNumber مش متكرر
            if (await _unitOfWork.Invoices.InvoiceNumberExistsAsync(dto.InvoiceNumber))
                throw new DomainException($"Invoice number '{dto.InvoiceNumber}' already exists.");

            var invoice = Invoice.Create(
                dto.InvoiceNumber,
                dto.InvoiceDate,
                dto.CustomerName,
                dto.CustomerAddress);

            foreach (var lineDto in dto.LineItems)
            {
                var lineItem = InvoiceLineItem.Create(
                    lineDto.ItemCode,
                    lineDto.ItemName,
                    lineDto.Quantity,
                    lineDto.UnitOfMeasure,
                    lineDto.UnitPrice);

                invoice.LineItems.Add(lineItem);
            }

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(invoice);
        }

        public async Task<InvoiceDto?> UpdateAsync(int id, UpdateInvoiceDto dto)
        {
            var invoice = await _unitOfWork.Invoices.GetWithLineItemsAsync(id);
            if (invoice is null) return null;

            // تأكد إن الـ InvoiceNumber مش موجود عند invoice تانية
            if (await _unitOfWork.Invoices.InvoiceNumberExistsAsync(dto.InvoiceNumber, excludeId: id))
                throw new DomainException($"Invoice number '{dto.InvoiceNumber}' already exists.");

            invoice.Update(dto.InvoiceNumber, dto.InvoiceDate, dto.CustomerName, dto.CustomerAddress);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(invoice);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            if (invoice is null) return false;

            await _unitOfWork.Invoices.DeleteAsync(invoice);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // ─── Mapper ───────────────────────────────────────────
        private static InvoiceDto MapToDto(Invoice invoice) => new()
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = invoice.InvoiceDate,
            CustomerName = invoice.CustomerName,
            CustomerAddress = invoice.CustomerAddress,
            TotalAmount = invoice.TotalAmount,
            LineItems = invoice.LineItems.Select(MapLineItemToDto).ToList()
        };

        private static InvoiceLineItemDto MapLineItemToDto(InvoiceLineItem item) => new()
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