namespace Interview.Application.Questions.Dto;

public class CreateQuestionRequest
{
    public string Technology { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 2; // 1=Easy,2=Medium,3=Hard
    public string Text { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
