namespace Interview.Application.Questions.Dto;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Technology { get; set; } = string.Empty;
    public int Difficulty { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedUtc { get; set; }
}
