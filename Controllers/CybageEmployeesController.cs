using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoApi1_24thSep2025.Models;
using DemoApi1_24thSep2025.WorkshopContext;

namespace DemoApi1_24thSep2025.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CybageEmployeesController : ControllerBase
    {
        private readonly CybageDotNetCoreWorkshopContext _context;

        public CybageEmployeesController(CybageDotNetCoreWorkshopContext context)
        {
            _context = context;
        }

        // GET: api/CybageEmployees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CybageEmployee>>> GetCybageEmployees()
        {
            return await _context.CybageEmployees.ToListAsync();
        }

        // GET: api/CybageEmployees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CybageEmployee>> GetCybageEmployee(int id)
        {
            var cybageEmployee = await _context.CybageEmployees.FindAsync(id);

            if (cybageEmployee == null)
            {
                return NotFound();
            }

            return cybageEmployee;
        }

        // PUT: api/CybageEmployees/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCybageEmployee(int id, CybageEmployee cybageEmployee)
        {
            if (id != cybageEmployee.EmpId)
            {
                return BadRequest();
            }

            _context.Entry(cybageEmployee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CybageEmployeeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/CybageEmployees
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CybageEmployee>> PostCybageEmployee(CybageEmployee cybageEmployee)
        {
            _context.CybageEmployees.Add(cybageEmployee);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CybageEmployeeExists(cybageEmployee.EmpId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetCybageEmployee", new { id = cybageEmployee.EmpId }, cybageEmployee);
        }

        // DELETE: api/CybageEmployees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCybageEmployee(int id)
        {
            var cybageEmployee = await _context.CybageEmployees.FindAsync(id);
            if (cybageEmployee == null)
            {
                return NotFound();
            }

            _context.CybageEmployees.Remove(cybageEmployee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CybageEmployeeExists(int id)
        {
            return _context.CybageEmployees.Any(e => e.EmpId == id);
        }
    }
}
