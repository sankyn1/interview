using Interview.Application.Ai.Dto;
using System.Text;

namespace Interview.Infrastructure.Ai;

public static class PromptUtils
{
    public static string BuildUnifiedPrompt(AiGenerateRequest req)
    {
        var tech = string.IsNullOrWhiteSpace(req.Technology) ? ".NET" : req.Technology.Trim();
        var diff = string.IsNullOrWhiteSpace(req.Difficulty) ? "medium" : req.Difficulty.Trim().ToLowerInvariant();
        var exp = req.ExperienceYears <= 0 ? 1 : req.ExperienceYears;
        var lang = string.IsNullOrWhiteSpace(req.Language) ? "en" : req.Language.Trim();

        // Token safety: cap context length to ~1500 chars (adjust as needed)
        var ctx = (req.Context ?? string.Empty);
        if (ctx.Length > 1500) ctx = ctx.Substring(0, 1500);

        // Keep concise instructions. Gemini will be asked for strict JSON and not to add prose.
        var sb = new StringBuilder();
        sb.AppendLine($"You are an interview question generator. Language: {lang}.");
        sb.AppendLine($"Generate exactly 3 interview questions for technology '{tech}', difficulty '{diff}', suitable for {exp} years experience.");
        sb.AppendLine("Include one technical, one coding, and one behavioral question (type field).");
        sb.AppendLine("Return STRICT JSON ONLY with this shape (no extra text):");
        sb.AppendLine(@"{""questions"":[{""text"":"""",""difficulty"":""Easy|Medium|Hard"",""type"":""technical|coding|behavioral"",""referenceAnswer"":""""},{""text"":"""",""difficulty"":""Easy|Medium|Hard"",""type"":""technical|coding|behavioral"",""referenceAnswer"":""""},{""text"":"""",""difficulty"":""Easy|Medium|Hard"",""type"":""technical|coding|behavioral"",""referenceAnswer"":""""}]}");
        if (!string.IsNullOrWhiteSpace(ctx))
        {
            sb.AppendLine("Context (optional, use only if relevant):");
            sb.AppendLine(ctx);
        }
        return sb.ToString();
    }

    public static (IList<AiQuestion> Items, int Tokens) ParseJsonResult(string json, int tokensFallback = 300)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("questions", out var arr) || arr.ValueKind != System.Text.Json.JsonValueKind.Array)
                return ([], tokensFallback);

            var list = new List<AiQuestion>();
            foreach (var q in arr.EnumerateArray())
            {
                var text = q.TryGetProperty("text", out var t) ? t.GetString() ?? "" : "";
                var difficulty = q.TryGetProperty("difficulty", out var d) ? d.GetString() ?? "Medium" : "Medium";
                var type = q.TryGetProperty("type", out var ty) ? ty.GetString() ?? "technical" : "technical";
                var ans = q.TryGetProperty("referenceAnswer", out var a) ? a.GetString() ?? "" : "";
                if (!string.IsNullOrWhiteSpace(text))
                    list.Add(new AiQuestion(text, difficulty, type, ans));
            }
            return (list, tokensFallback);
        }
        catch
        {
            return ([], tokensFallback);
        }
    }
}
