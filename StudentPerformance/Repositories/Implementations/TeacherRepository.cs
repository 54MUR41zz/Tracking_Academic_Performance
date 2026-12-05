using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class TeacherRepository : ITeacherRepository
{
    private readonly DataContext context;
    private readonly ILogger<TeacherRepository> logger;

    public TeacherRepository(DataContext context, ILogger<TeacherRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Teacher> GetAll()
    {
        List<Teacher> items = context.Teachers.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: преподаватели, получено записей: {Count}", items.Count);
        return items;
    }

    public Teacher? GetById(int id)
    {
        logger.LogInformation("Преподаватель: поиск по идентификатору {Id}", id);
        Teacher? item = context.Teachers.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Преподаватель: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }

    public void Add(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        logger.LogInformation("Преподаватель: добавление, FullName={FullName}, Position={Position}", teacher.FullName, teacher.Position);

        try
        {
            context.Teachers.Add(teacher);
            context.SaveChanges();
            logger.LogInformation("Преподаватель: добавлено, идентификатор {Id}", teacher.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Преподаватель: не удалось добавить");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Update(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        logger.LogInformation("Преподаватель: изменение {Id}, FullName={FullName}, Position={Position}", teacher.Id, teacher.FullName, teacher.Position);

        try
        {
            if (!context.Teachers.AsNoTracking().Any(entry => entry.Id == teacher.Id))
            {
                throw new InvalidOperationException($"Преподаватель с идентификатором {teacher.Id} не найден.");
            }

            context.Teachers.Update(teacher);
            context.SaveChanges();
            logger.LogInformation("Преподаватель: изменено {Id}", teacher.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Преподаватель: не удалось изменить {Id}", teacher.Id);
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Delete(int id)
    {
        logger.LogInformation("Преподаватель: удаление {Id}", id);

        try
        {
            Teacher? item = context.Teachers.FirstOrDefault(entry => entry.Id == id);
            if (item is null)
            {
                logger.LogInformation("Преподаватель: удаление {Id}, запись не найдена", id);
                return;
            }

            context.Teachers.Remove(item);
            context.SaveChanges();
            logger.LogInformation("Преподаватель: удалено {Id}", id);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Преподаватель: не удалось удалить {Id}", id);
            throw new InvalidOperationException("Преподавателя нельзя удалить: на него ссылаются другие записи.", exception);
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
