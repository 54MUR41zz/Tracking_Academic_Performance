using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("deaneries")]
public sealed class Deanery
{
    private Deanery()
    {
        Name = string.Empty;
    }

    private Deanery(int id, string name)
    {
        Id = id;
        Name = name;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; private set; }

    public static Deanery Create(int id, string? name)
    {
        return new Deanery(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.NotBlank(name, "Наименование деканата"));
    }
}
