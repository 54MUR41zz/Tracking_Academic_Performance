using Microsoft.Extensions.Configuration;

namespace StudentPerformance.Infrastructure;

public static class AppConfiguration
{
    private static readonly Lazy<IConfigurationRoot> RootInstance = new(() => new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
        .Build());

    public static IConfigurationRoot Root => RootInstance.Value;

    public static string ConnectionString =>
        Root.GetConnectionString("Default")
        ?? throw new InvalidOperationException("В appsettings.json не задана строка подключения «Default».");
}
