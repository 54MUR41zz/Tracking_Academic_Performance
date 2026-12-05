using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class StudentRepository : IStudentRepository
{
    private readonly DataContext context;
    private readonly ILogger<StudentRepository> logger;

    public StudentRepository(DataContext context, ILogger<StudentRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Student> GetAll()
    {
        List<Student> items = context.Students.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: студенты, получено записей: {Count}", items.Count);
        return items;
    }

    public Student? GetById(int id)
    {
        logger.LogInformation("Студент: поиск по идентификатору {Id}", id);
        Student? item = context.Students.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Студент: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }
}
