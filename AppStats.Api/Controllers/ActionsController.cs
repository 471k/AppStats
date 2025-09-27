using AppStats.Api.Data;
using AppStats.Api.DTOs;
using AppStats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppStats.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class ActionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ActionsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/actions
        [HttpPost]
        public async Task<IActionResult> CreateAction([FromBody] ActionStatDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var action = new ActionStat
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(userId),
                LlojiPajisjes = dto.LlojiPajisjes,
                Rajoni = dto.Rajoni,
                Aplikacioni = dto.Aplikacioni,
                DataOra = dto.DataOra
            };

            _context.ActionStats.Add(action);
            await _context.SaveChangesAsync();

            return Ok(action);
        }

        // GET: api/actions
        [HttpGet]
        public async Task<IActionResult> GetMyActions()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var actions = await _context.ActionStats
                .Where(a => a.UserId == Guid.Parse(userId))
                .ToListAsync();

            return Ok(actions);
        }

    }
}
