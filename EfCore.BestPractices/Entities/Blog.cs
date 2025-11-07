namespace EfCore.BestPractices.Entities;

public class Blog
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public Guid AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    
    public bool Hidden { get; set; }
    // public Author Author { get; set; } = null!;
}