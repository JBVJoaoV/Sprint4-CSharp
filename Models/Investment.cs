using System.ComponentModel.DataAnnotations;

namespace XpSmartAdvisor.Models
{
    public enum RiskLevel
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public class Investment
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string Type { get; set; } // e.g. "Renda Fixa", "Ações", "FII"

        public RiskLevel Risk { get; set; }

        public decimal ExpectedReturnPercent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
