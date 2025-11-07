using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCore.BestPractices.Entities;

public class Author : Person
{
    [MaxLength(128)]
    public string Pseudonym { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string? Biography { get; set; }
    
    public ICollection<Blog> Blogs { get; set; } = [];
}