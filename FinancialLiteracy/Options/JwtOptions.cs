namespace FinancialLiteracy.Options
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int LifetimeMinutes { get; set; }
        public string Key { get; set; } = string.Empty;

    }
}
