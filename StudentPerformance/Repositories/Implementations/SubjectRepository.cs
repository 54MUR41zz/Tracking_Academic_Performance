using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class SubjectRepository : ISubjectRepository
{
    private readonly DataContext context;
    private readonly ILogger<SubjectRepository> logger;

    public SubjectRepository(DataContext context, ILogger<SubjectRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Subject> GetAll()
    {
        List<Subject> items = context.Subjects.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: дисциплины, получено записей: {Count}", items.Count);
        return items;
    }

    public Subject? GetById(int id)
    {
        logger.LogInformation("Дисциплина: поиск по идентификатору {Id}", id);
        Subject? item = context.Subjects.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Дисциплина: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }

    public void Add(Subject subject)
    {
        ArgumentNullException.ThrowIfNull(subject);
        logger.LogInformation("Дисциплина: добавление, Name={Name}, Hours={Hours}", subject.Name, subject.Hours);

        try
        {
            context.Subjects.Add(subject);
            context.SaveChanges();
            logger.LogInformation("Дисциплина: добавлено, идентификатор {Id}", subject.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Дисциплина: не удалось добавить");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Update(Subject subject)
    {
        ArgumentNullException.ThrowIfNull(subject);
        logger.LogInformation("Дисциплина: изменение {Id}, Name={Name}, Hours={Hours}", subject.Id, subject.Name, subject.Hours);

        try
        {
            if (!context.Subjects.AsNoTracking().Any(entry => entry.Id == subject.Id))
            {
                throw new InvalidOperationException($"Дисциплина с идентификатором {subject.Id} не найдена.");
            }

            context.Subjects.Update(subject);
            context.SaveChanges();
            logger.LogInformation("Дисциплина: изменено {Id}", subject.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Дисциплина: не удалось изменить {Id}", subject.Id);
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Delete(int id)
    {
        logger.LogInformation("Дисциплина: удаление {Id}", id);

        try
        {
            Subject? item = context.Subjects.FirstOrDefault(entry => entry.Id == id);
            if (item is null)
            {
                logger.LogInformation("Дисциплина: удаление {Id}, запись не найдена", id);
                return;
            }

            context.Subjects.Remove(item);
            context.SaveChanges();
            logger.LogInformation("Дисциплина: удалено {Id}", id);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Дисциплина: не удалось удалить {Id}", id);
            throw new InvalidOperationException("Дисциплину нельзя удалить: на неё ссылаются другие записи.", exception);
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
