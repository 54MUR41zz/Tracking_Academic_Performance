using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class GradeRepository : IGradeRepository
{
    private readonly DataContext context;
    private readonly ILogger<GradeRepository> logger;

    public GradeRepository(DataContext context, ILogger<GradeRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Grade> GetAll()
    {
        List<Grade> grades = context.Grades.AsNoTracking().OrderBy(grade => grade.Id).ToList();
        logger.LogInformation("Получен список оценок, записей: {Count}", grades.Count);
        return grades;
    }

    public bool Exists(int studentId, int subjectId, string semester)
    {
        string normalizedSemester = semester.ToLowerInvariant();

        bool exists = context.Grades.AsNoTracking().Any(grade =>
            grade.StudentId == studentId
            && grade.SubjectId == subjectId
            && grade.Semester.ToLower() == normalizedSemester);

        logger.LogInformation(
            "Проверка оценки: студент {StudentId}, дисциплина {SubjectId}, семестр {Semester}, существует={Exists}",
            studentId,
            subjectId,
            semester,
            exists);

        return exists;
    }

    public void Add(Grade grade)
    {
        ArgumentNullException.ThrowIfNull(grade);
        logger.LogInformation(
            "Добавление оценки: студент {StudentId}, дисциплина {SubjectId}, преподаватель {TeacherId}, семестр {Semester}, форма {AssessmentType}, балл {Mark}",
            grade.StudentId,
            grade.SubjectId,
            grade.TeacherId,
            grade.Semester,
            grade.AssessmentType,
            grade.Mark);

        try
        {
            context.Grades.Add(grade);
            context.SaveChanges();
            logger.LogInformation("Оценка добавлена, идентификатор {Id}", grade.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Не удалось добавить оценку");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
