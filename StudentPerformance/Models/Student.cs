using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("students")]
public sealed class Student
{
    private static readonly DateTime MinBirthDate = new(1900, 1, 1);

    private Student()
    {
        FullName = string.Empty;
    }

    private Student(int id, int groupId, string fullName, DateTime birthDate)
    {
        Id = id;
        GroupId = groupId;
        FullName = fullName;
        BirthDate = birthDate;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("group_id")]
    public int GroupId { get; private set; }

    [Required]
    [MaxLength(200)]
    [Column("full_name")]
    public string FullName { get; private set; }

    [Column("birth_date", TypeName = "date")]
    public DateTime BirthDate { get; private set; }

    [ForeignKey(nameof(GroupId))]
    public StudentGroup? Group { get; private set; }

    public static Student Create(int id, int groupId, string? fullName, DateTime birthDate)
    {
        return new Student(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.RequiredReference(groupId, "Группа"),
            Guard.NotBlank(fullName, "ФИО студента"),
            Guard.DateInRange(birthDate, MinBirthDate, DateTime.Today, "Дата рождения"));
    }
}
