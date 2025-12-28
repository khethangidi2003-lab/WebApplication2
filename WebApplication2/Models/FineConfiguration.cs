// Models/FineConfiguration.cs
public class FineConfiguration
{
    public int Id { get; set; }

    // Fine rates
    public decimal DailyFineRate { get; set; } = 5.00m;
    public decimal MaxDailyFineRate { get; set; } = 10.00m;
    public int DaysBeforeMaxRate { get; set; } = 7;

    // Grace period
    public int GracePeriodDays { get; set; } = 1;

    // Maximum fine
    public decimal MaxFineAmount { get; set; } = 100.00m;

    // Book replacement cost multiplier
    public decimal BookReplacementMultiplier { get; set; } = 2.0m;

    public DateTime LastUpdated { get; set; } = DateTime.Now;
}