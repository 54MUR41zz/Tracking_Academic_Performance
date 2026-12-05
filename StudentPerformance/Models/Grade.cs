using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Enums;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("grades")]
public sealed class Grade
{
    private const int MinMark = 0;
    private const int MaxMark = 100;
    private static readonly DateTime MinExamDate = new(2000, 1, 1);

    private Grade()
    {
        Semester = string.Empty;
    }

    private Grade(
        int id,
        int studentId,
        int teacherId,
        int departmentId,
        int subjectId,
        string semester,
        AssessmentType assessmentType,
        DateTime examDate,
        int mark)
    {
        Id = id;
        StudentId = studentId;
        TeacherId = teacherId;
        DepartmentId = departmentId;
        SubjectId = subjectId;
        Semester = semester;
        AssessmentType = assessmentType;
        ExamDate = examDate;
        Mark = mark;
    }

    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("student_id")]
    public int StudentId { get; private set; }

    [Column("teacher_id")]
    public int TeacherId { get; private set; }

    [Column("department_id")]
    public int DepartmentId { get; private set; }

    [Column("subject_id")]
    public int SubjectId { get; private set; }

    [Required]
    [MaxLength(50)]
    [Column("semester")]
    public string Semester { get; private set; }

    [Column("assessment_type")]
    public AssessmentType AssessmentType { get; private set; }

    [Column("exam_date", TypeName = "date")]
    public DateTime ExamDate { get; private set; }

    [Column("mark")]
    public int Mark { get; private set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; private set; }

    [ForeignKey(nameof(TeacherId))]
    public Teacher? Teacher { get; private set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; private set; }

    [ForeignKey(nameof(SubjectId))]
    public Subject? Subject { get; private set; }

    public static Grade Create(
        int id,
        int studentId,
        int teacherId,
        int departmentId,
        int subjectId,
        string? semester,
        AssessmentType assessmentType,
        DateTime examDate,
        int mark)
    {
        return new Grade(
            Guard.NotNegative(id, "Идентификатор"),
            Guard.RequiredReference(studentId, "Студент"),
            Guard.RequiredReference(teacherId, "Преподаватель"),
            Guard.RequiredReference(departmentId, "Кафедра"),
            Guard.RequiredReference(subjectId, "Дисциплина"),
            Guard.NotBlank(semester, "Семестр"),
            Guard.Defined(assessmentType, "Форма контроля"),
            Guard.DateInRange(examDate, MinExamDate, DateTime.Today, "Дата сдачи"),
            Guard.InRange(mark, MinMark, MaxMark, "Балл"));
    }
}
