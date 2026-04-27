using GP_INFO_TASK2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GP_INFO_TASK2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DetailsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult>GetDetails()
        {
            var data = await _context.details.ToListAsync();
            return Ok(data);
        }
        [HttpPost]
        public async Task<IActionResult> CreateDetails([FromBody] DetailsModel data)
        {
            if (data == null)
            {
                return BadRequest("Details are Null");
            }
            _context.details.Add(data);
            await _context.SaveChangesAsync();
            return Ok("Data saved successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>EditDetails(int id, [FromBody] DetailsModel data)
        {
            var existingdetails = await _context.details.FindAsync(id);
            if (existingdetails == null)
                return NotFound();
            existingdetails.StudentName = data.StudentName;
            existingdetails.Gender = data.Gender;
            existingdetails.Country = data.Country;
            existingdetails.State = data.State;
            existingdetails.City = data.City;
            await _context.SaveChangesAsync();
            return Ok(existingdetails);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult>DeleteDetails(int id)
        {
            var details = await _context.details.FindAsync(id);
            if (details==null)
            {
                return NotFound();
            }
            _context.details.Remove(details);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
