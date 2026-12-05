using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("study_streams")]
public sealed class StudyStream
{
    private const int MinAdmissionYear = 1950;
    private const int MaxAdmissionYear = 2100;

    private StudyStream()
    {
    }

    private StudyStream(int id, int departmentId, int admissionYear)
    {
        Id = id;
        DepartmentId = departmentId;
        AdmissionYear = admissionYear;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("department_id")]
    public int DepartmentId { get; private set; }

    [Column("admission_year")]
    public int AdmissionYear { get; private set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; private set; }

    public static StudyStream Create(int id, int departmentId, int admissionYear)
    {
        return new StudyStream(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.RequiredReference(departmentId, "Кафедра"),
            Guard.InRange(admissionYear, MinAdmissionYear, MaxAdmissionYear, "Год набора"));
    }
}
