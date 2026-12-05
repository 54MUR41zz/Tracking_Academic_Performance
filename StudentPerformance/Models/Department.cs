using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("departments")]
public sealed class Department
{
    private Department()
    {
        Name = string.Empty;
    }

    private Department(int id, int deaneryId, string name)
    {
        Id = id;
        DeaneryId = deaneryId;
        Name = name;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("deanery_id")]
    public int DeaneryId { get; private set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; private set; }

    [ForeignKey(nameof(DeaneryId))]
    public Deanery? Deanery { get; private set; }

    public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();

    public static Department Create(int id, int deaneryId, string? name)
    {
        return new Department(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.RequiredReference(deaneryId, "Деканат"),
            Guard.NotBlank(name, "Наименование кафедры"));
    }
}
