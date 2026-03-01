using Invoices.Application.DTOs;
using Invoices.Application.DTOs.InvoiceDTOs;
using Invoices.Application.InterfaceServices;
using Microsoft.AspNetCore.Mvc;

namespace Invoices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceServices _invoiceServices;

        public InvoicesController(IInvoiceServices invoiceServices)
        {
            _invoiceServices = invoiceServices;
        }

        // GET /api/invoices?page=1&pageSize=10&search=ahmed
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and pageSize must be greater than 0.");

            var result = await _invoiceServices.GetAllAsync(page, pageSize, search);
            return Ok(result);
        }

        // GET /api/invoices/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var invoice = await _invoiceServices.GetByIdAsync(id);

            if (invoice is null)
                return NotFound($"Invoice with id {id} not found.");

            return Ok(invoice);
        }

        // POST /api/invoices
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _invoiceServices.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }   

        // PUT /api/invoices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateInvoiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _invoiceServices.UpdateAsync(id, dto);

            if (updated is null)
                return NotFound($"Invoice with id {id} not found.");

            return Ok(updated);
        }

        // DELETE /api/invoices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _invoiceServices.DeleteAsync(id);

            if (!deleted)
                return NotFound($"Invoice with id {id} not found.");

            return NoContent();
        }
    }
}