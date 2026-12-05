using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class TeachingAssignmentRepository : ITeachingAssignmentRepository
{
    private readonly DataContext context;
    private readonly ILogger<TeachingAssignmentRepository> logger;

    public TeachingAssignmentRepository(DataContext context, ILogger<TeachingAssignmentRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<TeachingAssignment> GetAll()
    {
        List<TeachingAssignment> assignments = context.TeachingAssignments
            .AsNoTracking()
            .OrderBy(assignment => assignment.TeacherId)
            .ThenBy(assignment => assignment.DepartmentId)
            .ThenBy(assignment => assignment.SubjectId)
            .ToList();

        logger.LogInformation("Получен список допусков, записей: {Count}", assignments.Count);
        return assignments;
    }

    public bool Exists(int teacherId, int departmentId, int subjectId)
    {
        bool exists = context.TeachingAssignments.AsNoTracking().Any(assignment =>
            assignment.TeacherId == teacherId
            && assignment.DepartmentId == departmentId
            && assignment.SubjectId == subjectId);

        logger.LogInformation(
            "Проверка допуска: преподаватель {TeacherId}, кафедра {DepartmentId}, дисциплина {SubjectId}, существует={Exists}",
            teacherId,
            departmentId,
            subjectId,
            exists);

        return exists;
    }

    public void Add(TeachingAssignment assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        logger.LogInformation(
            "Добавление допуска: преподаватель {TeacherId}, кафедра {DepartmentId}, дисциплина {SubjectId}, виды занятий {LessonTypes}",
            assignment.TeacherId,
            assignment.DepartmentId,
            assignment.SubjectId,
            assignment.LessonTypes);

        using IDbContextTransaction transaction = context.Database.BeginTransaction();
        try
        {
            bool exists = context.TeachingAssignments.AsNoTracking().Any(item =>
                item.TeacherId == assignment.TeacherId
                && item.DepartmentId == assignment.DepartmentId
                && item.SubjectId == assignment.SubjectId);

            if (exists)
            {
                throw new InvalidOperationException("Такой допуск преподавателя уже существует.");
            }

            context.TeachingAssignments.Add(assignment);
            context.SaveChanges();
            transaction.Commit();
            logger.LogInformation("Допуск добавлен, транзакция зафиксирована");
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            logger.LogError(exception, "Не удалось добавить допуск, транзакция отменена");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
