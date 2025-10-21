using System.ComponentModel.DataAnnotations;

namespace XpSmartAdvisor.Models
{
    public enum RiskProfile
    {
        Conservative = 0,
        Moderate = 1,
        Aggressive = 2
    }

    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public RiskProfile? Profile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
