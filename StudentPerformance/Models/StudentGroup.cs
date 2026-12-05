using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("student_groups")]
public sealed class StudentGroup
{
    private StudentGroup()
    {
        Number = string.Empty;
    }

    private StudentGroup(int id, int studyStreamId, string number)
    {
        Id = id;
        StudyStreamId = studyStreamId;
        Number = number;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("study_stream_id")]
    public int StudyStreamId { get; private set; }

    [Required]
    [MaxLength(50)]
    [Column("number")]
    public string Number { get; private set; }

    [ForeignKey(nameof(StudyStreamId))]
    public StudyStream? StudyStream { get; private set; }

    public static StudentGroup Create(int id, int studyStreamId, string? number)
    {
        return new StudentGroup(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.RequiredReference(studyStreamId, "Поток"),
            Guard.NotBlank(number, "Номер группы"));
    }
}
