using System.ComponentModel.DataAnnotations;

namespace Interview.Mvc.Models.Questions;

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

public class CreateQuestionRequest
{
    [Required, StringLength(100)]
    public string Technology { get; set; } = string.Empty;

    [Range(1, 3)]
    public int Difficulty { get; set; } = 2;

    [Required, StringLength(4000)]
    public string Text { get; set; } = string.Empty;

    [Required, StringLength(8000)]
    public string Answer { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class UpdateQuestionRequest
{
    [Required, StringLength(100)]
    public string Technology { get; set; } = string.Empty;

    [Range(1, 3)]
    public int Difficulty { get; set; } = 2;

    [Required, StringLength(4000)]
    public string Text { get; set; } = string.Empty;

    [Required, StringLength(8000)]
    public string Answer { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class PagedRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Technology { get; set; }
    public int? Difficulty { get; set; }
    public string? Search { get; set; }
    public string? SortBy { get; set; } = "createdUtc";
    public string? SortDir { get; set; } = "desc";
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public long TotalCount { get; set; }
    public int TotalPages { get; set; }
}
