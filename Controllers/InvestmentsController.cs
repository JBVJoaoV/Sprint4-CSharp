using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XpSmartAdvisor.Data;
using XpSmartAdvisor.Models;

namespace XpSmartAdvisor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvestmentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public InvestmentsController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Investment>>> GetAll()
        {
            return await _db.Investments.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Investment>> Get(int id)
        {
            var inv = await _db.Investments.FindAsync(id);
            if (inv == null) return NotFound();
            return inv;
        }

        [HttpPost]
        public async Task<ActionResult<Investment>> Create(Investment inv)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Investments.Add(inv);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = inv.Id }, inv);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Investment input)
        {
            if (id != input.Id) return BadRequest();
            var inv = await _db.Investments.FindAsync(id);
            if (inv == null) return NotFound();
            inv.Name = input.Name;
            inv.Type = input.Type;
            inv.Risk = input.Risk;
            inv.ExpectedReturnPercent = input.ExpectedReturnPercent;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var inv = await _db.Investments.FindAsync(id);
            if (inv == null) return NotFound();
            _db.Investments.Remove(inv);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("by-risk")]
        public async Task<ActionResult<IEnumerable<Investment>>> ByRisk([FromQuery] RiskLevel? risk)
        {
            var q = _db.Investments.AsQueryable();
            if (risk.HasValue) q = q.Where(i => i.Risk == risk.Value);
            return await q.ToListAsync();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Investment>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return BadRequest("Term is required");
            var t = term.ToLower();
            var res = await _db.Investments
                .Where(i => EF.Functions.Like(i.Name.ToLower(), $"%{t}%")
                         || EF.Functions.Like(i.Type.ToLower(), $"%{t}%"))
                .ToListAsync();
            return res;
        }

        [HttpGet("top")]
        public async Task<ActionResult<IEnumerable<Investment>>> TopByReturn([FromQuery] int n = 5)
        {
            return await _db.Investments.OrderByDescending(i => i.ExpectedReturnPercent).Take(n).ToListAsync();
        }
    }
}
