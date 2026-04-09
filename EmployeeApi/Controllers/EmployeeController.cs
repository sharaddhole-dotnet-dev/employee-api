using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _context.Employees.ToListAsync();
            return Ok(data);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            return Ok(emp);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Post(Employee emp)
        {
            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return Ok(emp);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Employee emp)
        {
            var data = await _context.Employees.FindAsync(id);

            if (data == null) return NotFound();

            data.FirstName = emp.FirstName;
            data.LastName = emp.LastName;
            data.Gender = emp.Gender;
            data.DepartmentID = emp.DepartmentID;
            data.DesignationID = emp.DesignationID;
            data.IsActive = emp.IsActive;

            await _context.SaveChangesAsync();
            return Ok(data);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Employees.FindAsync(id);

            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
