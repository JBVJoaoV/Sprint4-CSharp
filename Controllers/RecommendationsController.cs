using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XpSmartAdvisor.Data;
using XpSmartAdvisor.Models;
using XpSmartAdvisor.Services;
using System.Text.Json;

namespace XpSmartAdvisor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ExternalApiService _external;

        public RecommendationsController(AppDbContext db, ExternalApiService external)
        {
            _db = db;
            _external = external;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Generate(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found");
            if (user.Profile == null) return BadRequest("User profile not set. Run quiz to determine profile first.");

            var allocation = user.Profile switch
            {
                RiskProfile.Conservative => new Dictionary<string, int> {
                    {"Renda Fixa", 70}, {"Fundos Imobiliários", 20}, {"Ações", 10}
                },
                RiskProfile.Moderate => new Dictionary<string, int> {
                    {"Renda Fixa", 50}, {"Fundos Imobiliários", 20}, {"Ações", 30}
                },
                RiskProfile.Aggressive => new Dictionary<string, int> {
                    {"Renda Fixa", 20}, {"Fundos Imobiliários", 20}, {"Ações", 60}
                },
                _ => new Dictionary<string, int> {{"Renda Fixa",50},{"Ações",50}}
            };

            decimal? usdbrl = null;
            try { usdbrl = await _external.GetUsdToBrlRateAsync(); } catch { usdbrl = null; }

            var explanation = new
            {
                user = user.Name,
                profile = user.Profile.ToString(),
                allocation,
                usdbrl,
                rationale = user.Profile switch
                {
                    RiskProfile.Conservative => "Perfil conservador: priorizamos segurança e liquidez, com maior parcela em renda fixa.",
                    RiskProfile.Moderate => "Perfil moderado: equilibramos segurança e crescimento.",
                    RiskProfile.Aggressive => "Perfil arrojado: maior alocação em ações para potencial de crescimento.",
                    _ => "Alocação padrão."
                }
            };

            var json = JsonSerializer.Serialize(explanation);

            var rec = new Recommendation
            {
                UserId = userId,
                Content = json
            };

            _db.Recommendations.Add(rec);
            await _db.SaveChangesAsync();

            return Ok(new { recommendationId = rec.Id, explanation });
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Recommendation>>> GetForUser(int userId)
        {
            return await _db.Recommendations.Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAt).ToListAsync();
        }
    }
}
