using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationOne.Data;

namespace WebApplicationOne.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("check-username")]
        public async Task<IActionResult> CheckUsername(
            [FromQuery] string username,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(new { message = "Username is required." });
            }

            bool exists = await _context.Customers
                .AnyAsync(c => c.UserName != null
                    && c.UserName.ToLower() == username.Trim().ToLower(),
                    cancellationToken);

            return Ok(new
            {
                username = username.Trim(),
                available = !exists
            });
        }
    }
}
