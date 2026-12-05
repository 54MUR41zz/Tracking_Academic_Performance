using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly DataContext context;
    private readonly ILogger<DepartmentRepository> logger;

    public DepartmentRepository(DataContext context, ILogger<DepartmentRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Department> GetAll()
    {
        List<Department> items = context.Departments.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: кафедры, получено записей: {Count}", items.Count);
        return items;
    }

    public Department? GetById(int id)
    {
        logger.LogInformation("Кафедра: поиск по идентификатору {Id}", id);
        Department? item = context.Departments.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Кафедра: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }

    public void Add(Department department)
    {
        ArgumentNullException.ThrowIfNull(department);
        logger.LogInformation("Кафедра: добавление, Name={Name}, DeaneryId={DeaneryId}", department.Name, department.DeaneryId);

        try
        {
            context.Departments.Add(department);
            context.SaveChanges();
            logger.LogInformation("Кафедра: добавлено, идентификатор {Id}", department.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Кафедра: не удалось добавить");
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Update(Department department)
    {
        ArgumentNullException.ThrowIfNull(department);
        logger.LogInformation("Кафедра: изменение {Id}, Name={Name}, DeaneryId={DeaneryId}", department.Id, department.Name, department.DeaneryId);

        try
        {
            if (!context.Departments.AsNoTracking().Any(entry => entry.Id == department.Id))
            {
                throw new InvalidOperationException($"Кафедра с идентификатором {department.Id} не найдена.");
            }

            context.Departments.Update(department);
            context.SaveChanges();
            logger.LogInformation("Кафедра: изменено {Id}", department.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Кафедра: не удалось изменить {Id}", department.Id);
            throw;
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }

    public void Delete(int id)
    {
        logger.LogInformation("Кафедра: удаление {Id}", id);

        try
        {
            Department? item = context.Departments.FirstOrDefault(entry => entry.Id == id);
            if (item is null)
            {
                logger.LogInformation("Кафедра: удаление {Id}, запись не найдена", id);
                return;
            }

            context.Departments.Remove(item);
            context.SaveChanges();
            logger.LogInformation("Кафедра: удалено {Id}", id);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Кафедра: не удалось удалить {Id}", id);
            throw new InvalidOperationException("Кафедру нельзя удалить: на неё ссылаются другие записи.", exception);
        }
        finally
        {
            context.ChangeTracker.Clear();
        }
    }
}
