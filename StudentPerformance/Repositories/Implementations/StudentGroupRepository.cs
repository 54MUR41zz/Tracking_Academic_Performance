using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class StudentGroupRepository : IStudentGroupRepository
{
    private readonly DataContext context;
    private readonly ILogger<StudentGroupRepository> logger;

    public StudentGroupRepository(DataContext context, ILogger<StudentGroupRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<StudentGroup> GetAll()
    {
        List<StudentGroup> items = context.StudentGroups.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: группы, получено записей: {Count}", items.Count);
        return items;
    }

    public StudentGroup? GetById(int id)
    {
        logger.LogInformation("Группа: поиск по идентификатору {Id}", id);
        StudentGroup? item = context.StudentGroups.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Группа: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }
}
