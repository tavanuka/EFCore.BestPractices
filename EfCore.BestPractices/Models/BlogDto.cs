namespace EfCore.BestPractices.Models;

public record BlogDto
{
    protected BlogDto(Guid blogId, string url, string title, string? content)
    {
        BlogId = blogId;
        Url = url;
        Title = title;
        Content = content;
    }

    public static BlogDto CreateInstance(Guid blogId, string url, string title, string? content)
    {
        return new BlogDto(blogId, url, title, content);
    }
    
    public Guid BlogId { get; private init; }
    public string Url { get; private init; }
    public string Title { get; private init; }
    public string? Content { get; private init; }
}

public record BlogWithAuthorDto : BlogDto
{
    private BlogWithAuthorDto(Guid blogId, string url, string title, string? content, Guid authorId, string? authorName) 
        : base(blogId, url, title, content)
    {
        AuthorId = authorId;
        AuthorName = authorName;
    }

    public static BlogWithAuthorDto CreateInstance(Guid blogId, string url, string title, string? content, Guid authorId, string? authorName)
    {
        return new BlogWithAuthorDto(blogId, url, title, content, authorId, authorName);
    }

    public Guid AuthorId { get; private init; }
    public string? AuthorName { get; private init; }
}