using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("teachers")]
public sealed class Teacher
{
    private Teacher()
    {
        FullName = string.Empty;
        Position = string.Empty;
    }

    private Teacher(int id, string fullName, string position)
    {
        Id = id;
        FullName = fullName;
        Position = position;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(200)]
    [Column("full_name")]
    public string FullName { get; private set; }

    [Required]
    [MaxLength(100)]
    [Column("position")]
    public string Position { get; private set; }

    public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();

    public static Teacher Create(int id, string? fullName, string? position)
    {
        return new Teacher(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.NotBlank(fullName, "ФИО преподавателя"),
            Guard.NotBlank(position, "Должность"));
    }
}
