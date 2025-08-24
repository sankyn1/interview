namespace Interview.Domain.Entities;

public class AiUsage
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ProviderId { get; set; }
    public DateOnly Day { get; set; }         // per-day bucket
    public int Requests { get; set; }         // number of generate calls
    public int TokensUsed { get; set; }       // provider-reported estimate (stubbed now)
    public DateTime UpdatedUtc { get; set; }
}
