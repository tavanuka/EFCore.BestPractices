using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCore.BestPractices.Entities;

public class Person
{
    public Guid Id { get; set; }

    [MaxLength(128)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string LastName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}