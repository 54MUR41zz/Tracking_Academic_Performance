using Autofac;
using Serilog;
using StudentPerformance.Data;
using StudentPerformance.Forms;
using StudentPerformance.Infrastructure;

namespace StudentPerformance;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(AppConfiguration.Root)
            .CreateLogger();

        try
        {
            Log.Information("Приложение запущено");

            ApplicationConfiguration.Initialize();
            using IContainer container = ContainerConfig.Build();
            container.Resolve<DatabaseSeeder>().Seed();
            Application.Run(container.Resolve<MainForm>());
        }
        catch (Exception exception)
        {
            Log.Fatal(exception, "Приложение аварийно завершено");
            throw;
        }
        finally
        {
            Log.Information("Приложение остановлено");
            Log.CloseAndFlush();
        }
    }
}
