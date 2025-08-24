namespace Interview.Mvc.Models.Interview;

public class AiGenerateVm
{
    public Guid? ProviderId { get; set; } // NEW
    public string Technology { get; set; } = ".NET";
    public int ExperienceYears { get; set; } = 3;
    public string Difficulty { get; set; } = "medium";
    public string Context { get; set; } = "";
    public string Language { get; set; } = "en";
}

public class AiQuestionVm
{
    public string Text { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public string Type { get; set; } = "";
    public string ReferenceAnswer { get; set; } = "";
}

public class AiGenerateResultVm
{
    public Guid ProviderId { get; set; }
    public string ProviderName { get; set; } = "";
    public string Model { get; set; } = "";
    public List<AiQuestionVm> Questions { get; set; } = new();
    public int EstimatedTokens { get; set; }
}
