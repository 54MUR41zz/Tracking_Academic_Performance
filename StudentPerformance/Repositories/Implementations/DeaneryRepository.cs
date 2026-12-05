using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class DeaneryRepository : IDeaneryRepository
{
    private readonly DataContext context;
    private readonly ILogger<DeaneryRepository> logger;

    public DeaneryRepository(DataContext context, ILogger<DeaneryRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<Deanery> GetAll()
    {
        List<Deanery> items = context.Deaneries.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: деканаты, получено записей: {Count}", items.Count);
        return items;
    }

    public Deanery? GetById(int id)
    {
        logger.LogInformation("Деканат: поиск по идентификатору {Id}", id);
        Deanery? item = context.Deaneries.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Деканат: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }
}
