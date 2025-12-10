using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BitsEFClasses.Models;

namespace BitsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly BitsContext _db;

        public SuppliersController(BitsContext db)
        {
            _db = db;
        }

        // GET api/suppliers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _db.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();

            return Ok(suppliers);
        }

        // GET api/suppliers/3
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var supplier = await _db.Suppliers
                .Include(s => s.SupplierAddresses)
                    .ThenInclude(a => a.Address)
                .SingleOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
                return NotFound();

            return Ok(supplier);
        }

        // POST api/supplier
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Supplier supplier)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _db.Suppliers.Add(supplier);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = supplier.SupplierId }, supplier);
        }

        // PUT api/supplier/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Supplier supplier)
        {
            if (id != supplier.SupplierId)
                return BadRequest("ID in URL and body must match.");

            if (!await _db.Suppliers.AnyAsync(s => s.SupplierId == id))
                return NotFound();

            _db.Entry(supplier).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(StatusCodes.Status409Conflict, "Update conflict.");
            }

            return NoContent();
        }

        // DELETE api/supplier/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _db.Suppliers.FindAsync(id);
            if (supplier == null)
                return NotFound();

            // you may get FK errors if this supplier has related rows,
            // so it's safest to delete only suppliers you create for testing
            _db.Suppliers.Remove(supplier);
            await _db.SaveChangesAsync();

            return NoContent();
        }

    }
}
