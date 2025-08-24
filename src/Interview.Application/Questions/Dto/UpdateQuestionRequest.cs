namespace Interview.Application.Questions.Dto;

public class UpdateQuestionRequest
{
    public string Technology { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 2;
    public string Text { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
