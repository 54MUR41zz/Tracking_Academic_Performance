using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using StudentPerformance.Enums;
using StudentPerformance.Models;

namespace StudentPerformance.Data;

public sealed class DatabaseSeeder
{
    private readonly DataContext context;
    private readonly ILogger<DatabaseSeeder> logger;

    public DatabaseSeeder(DataContext context, ILogger<DatabaseSeeder> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public void Seed()
    {
        if (context.Deaneries.AsNoTracking().Any())
        {
            logger.LogInformation("Начальные данные уже загружены");
            return;
        }

        logger.LogInformation("Загрузка начальных данных");

        using IDbContextTransaction transaction = context.Database.BeginTransaction();
        try
        {
            context.Deaneries.AddRange(
                Deanery.Create(0, "Деканат факультета информационных технологий"),
                Deanery.Create(0, "Деканат физико-математического факультета"));
            context.SaveChanges();

            context.Departments.AddRange(
                Department.Create(0, 1, "Кафедра программной инженерии"),
                Department.Create(0, 1, "Кафедра информационных систем"),
                Department.Create(0, 2, "Кафедра высшей математики"));
            context.SaveChanges();

            context.StudyStreams.AddRange(
                StudyStream.Create(0, 1, 2024),
                StudyStream.Create(0, 3, 2025));
            context.SaveChanges();

            context.StudentGroups.AddRange(
                StudentGroup.Create(0, 1, "ПИ-241"),
                StudentGroup.Create(0, 1, "ПИ-242"),
                StudentGroup.Create(0, 2, "МА-251"));
            context.SaveChanges();

            context.Students.AddRange(
                Student.Create(0, 1, "Иванов Иван Иванович", new DateTime(2006, 3, 14)),
                Student.Create(0, 1, "Петрова Мария Сергеевна", new DateTime(2006, 7, 2)),
                Student.Create(0, 2, "Сидоров Алексей Петрович", new DateTime(2005, 11, 25)),
                Student.Create(0, 3, "Кузнецова Анна Дмитриевна", new DateTime(2007, 1, 9)));
            context.SaveChanges();

            context.Subjects.AddRange(
                Subject.Create(0, "Программирование", 144),
                Subject.Create(0, "Базы данных", 108),
                Subject.Create(0, "Математический анализ", 180));
            context.SaveChanges();

            context.Teachers.AddRange(
                Teacher.Create(0, "Смирнов Олег Викторович", "Доцент"),
                Teacher.Create(0, "Орлова Елена Андреевна", "Профессор"));
            context.SaveChanges();

            context.TeachingAssignments.AddRange(
                TeachingAssignment.Create(1, 1, 1, LessonTypes.Lecture | LessonTypes.Practice),
                TeachingAssignment.Create(1, 2, 2, LessonTypes.Lecture | LessonTypes.Laboratory),
                TeachingAssignment.Create(2, 3, 3, LessonTypes.Lecture | LessonTypes.Practice));
            context.SaveChanges();

            context.Grades.AddRange(
                Grade.Create(0, 1, 1, 1, 1, "2025/2026 осенний", AssessmentType.Exam, new DateTime(2026, 1, 20), 87),
                Grade.Create(0, 3, 1, 2, 2, "2025/2026 осенний", AssessmentType.Credit, new DateTime(2026, 1, 15), 74));
            context.SaveChanges();

            transaction.Commit();
            logger.LogInformation("Начальные данные загружены");
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            logger.LogError(exception, "Не удалось загрузить начальные данные");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
