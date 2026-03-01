using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceLineItemDTOs;
using Invoices.Application.InterfaceServices;
using Microsoft.AspNetCore.Mvc;

namespace Invoices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceLineItemsController : ControllerBase
    {
        private readonly IInvoiceLineItemServices _lineItemServices;

        public InvoiceLineItemsController(IInvoiceLineItemServices lineItemServices)
        {
            _lineItemServices = lineItemServices;
        }

        // GET /api/invoicelineitems/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _lineItemServices.GetByIdAsync(id);

            if (item is null)
                return NotFound($"Line item with id {id} not found.");

            return Ok(item);
        }

        // POST /api/invoicelineitems/invoice/3
        [HttpPost("invoice/{invoiceId}")]
        public async Task<IActionResult> AddToInvoice(int invoiceId, [FromBody] CreateInvoiceLineItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _lineItemServices.AddToInvoiceAsync(invoiceId, dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/invoicelineitems/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateInvoiceLineItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _lineItemServices.UpdateAsync(id, dto);

            if (updated is null)
                return NotFound($"Line item with id {id} not found.");

            return Ok(updated);
        }

        // DELETE /api/invoicelineitems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _lineItemServices.DeleteAsync(id);

            if (!deleted)
                return NotFound($"Line item with id {id} not found.");

            return NoContent();
        }
    }
}