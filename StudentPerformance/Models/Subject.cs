using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("subjects")]
public sealed class Subject
{
    private const int MinHours = 1;
    private const int MaxHours = 1000;

    private Subject()
    {
        Name = string.Empty;
    }

    private Subject(int id, string name, int hours)
    {
        Id = id;
        Name = name;
        Hours = hours;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; private set; }

    [Column("hours")]
    public int Hours { get; private set; }

    public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();

    public static Subject Create(int id, string? name, int hours)
    {
        return new Subject(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.NotBlank(name, "Наименование дисциплины"),
            Guard.InRange(hours, MinHours, MaxHours, "Количество часов"));
    }
}
