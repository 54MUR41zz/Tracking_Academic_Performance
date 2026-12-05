using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentPerformance.Enums;
using StudentPerformance.Validation;

namespace StudentPerformance.Models;

[Table("teaching_assignments")]
public sealed class TeachingAssignment
{
    private const LessonTypes AllLessonTypes = LessonTypes.Lecture | LessonTypes.Practice | LessonTypes.Laboratory;

    private TeachingAssignment()
    {
    }

    private TeachingAssignment(int teacherId, int departmentId, int subjectId, LessonTypes lessonTypes)
    {
        TeacherId = teacherId;
        DepartmentId = departmentId;
        SubjectId = subjectId;
        LessonTypes = lessonTypes;
    }

    [Column("teacher_id")]
    public int TeacherId { get; private set; }

    [Column("department_id")]
    public int DepartmentId { get; private set; }

    [Column("subject_id")]
    public int SubjectId { get; private set; }

    [Column("lesson_types")]
    public LessonTypes LessonTypes { get; private set; }

    [ForeignKey(nameof(TeacherId))]
    public Teacher? Teacher { get; private set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; private set; }

    [ForeignKey(nameof(SubjectId))]
    public Subject? Subject { get; private set; }

    public static TeachingAssignment Create(int teacherId, int departmentId, int subjectId, LessonTypes lessonTypes)
    {
        if (lessonTypes == LessonTypes.None)
        {
            throw new ArgumentException("Не выбран ни один вид занятий.");
        }

        if ((lessonTypes & ~AllLessonTypes) != 0)
        {
            throw new ArgumentException("Указан недопустимый вид занятий.");
        }

        return new TeachingAssignment(
            Guard.RequiredReference(teacherId, "Преподаватель"),
            Guard.RequiredReference(departmentId, "Кафедра"),
            Guard.RequiredReference(subjectId, "Дисциплина"),
            lessonTypes);
    }
}
