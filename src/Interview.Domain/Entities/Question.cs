namespace Interview.Domain.Entities;

public enum Difficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}

public class Question
{
    public Guid Id { get; set; }
    public string Technology { get; set; } = string.Empty;   // e.g., ".NET", "SQL"
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public string Text { get; set; } = string.Empty;         // the question
    public string Answer { get; set; } = string.Empty;       // reference answer
    public bool IsActive { get; set; } = true;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
