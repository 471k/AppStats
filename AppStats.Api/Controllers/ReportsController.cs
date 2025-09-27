using AppStats.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppStats.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("filter")]
        public async Task<IActionResult> GetFilteredReports(
                                                            [FromQuery] string? Rajoni,
                                                            [FromQuery] string? LlojiPajisjes,
                                                            [FromQuery] string? Aplikacioni,
                                                            [FromQuery] DateTime StartDate,
                                                            [FromQuery] DateTime EndDate)
        {
            var startDateTime = StartDate.Date;
            var endDateTime = EndDate.Date.AddDays(1);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            bool isAdmin = User.IsInRole("Admin");

            var query = _context.ActionStats
                .Include(a => a.User) 
                .AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(a => a.UserId == Guid.Parse(userId));
            }

            if (!string.IsNullOrEmpty(Rajoni))
                query = query.Where(a => a.Rajoni == Rajoni);

            if (!string.IsNullOrEmpty(LlojiPajisjes))
                query = query.Where(a => a.LlojiPajisjes == LlojiPajisjes);

            if (!string.IsNullOrEmpty(Aplikacioni))
                query = query.Where(a => a.Aplikacioni.Contains(Aplikacioni));

            query = query.Where(a => a.DataOra >= startDateTime && a.DataOra < endDateTime);

            var results = await query
                .OrderBy(a => a.DataOra)
                .Select(a => new
                {
                    a.LlojiPajisjes,
                    a.Rajoni,
                    a.Aplikacioni,
                    a.DataOra,
                    UserName = isAdmin ? a.User.UserName : null
                })
                .ToListAsync();

            return Ok(results);
        }

    }
}
