using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Implementations;

public sealed class StudyStreamRepository : IStudyStreamRepository
{
    private readonly DataContext context;
    private readonly ILogger<StudyStreamRepository> logger;

    public StudyStreamRepository(DataContext context, ILogger<StudyStreamRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public IReadOnlyList<StudyStream> GetAll()
    {
        List<StudyStream> items = context.StudyStreams.AsNoTracking().OrderBy(item => item.Id).ToList();
        logger.LogInformation("Список: потоки, получено записей: {Count}", items.Count);
        return items;
    }

    public StudyStream? GetById(int id)
    {
        logger.LogInformation("Поток: поиск по идентификатору {Id}", id);
        StudyStream? item = context.StudyStreams.AsNoTracking().FirstOrDefault(entry => entry.Id == id);
        logger.LogInformation("Поток: результат поиска {Id}, найдено={Found}", id, item is not null);
        return item;
    }
}
