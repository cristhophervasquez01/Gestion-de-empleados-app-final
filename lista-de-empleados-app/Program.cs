using ProyectoTarea.Services;
using ProyectoTarea.Screens;
using ProyectoTarea.Database;
using ProyectoTarea.Repositories;
using Spectre.Console;

class Program
{
    public static void Main()
    {
        try
        {
            string dbPath = FindDatabasePath();

            using var db = new AppDbContext(dbPath);

            db.Initialize();

            var repository = new ListaRepository(db);
            var gestorService = new GestorService(repository);
            var mainScreen = new MainScreen(gestorService);

            mainScreen.ShowUI();
        }
        catch (Exception exception)
        {
            AnsiConsole.MarkupLine(
                $"[red]Error al iniciar: {Markup.Escape(exception.Message)}[/]");
        }
    }

    private static string FindDatabasePath()
    {
        var directory = new DirectoryInfo(
            Directory.GetCurrentDirectory());

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(
                directory.FullName, "ProyectoTarea.csproj")))
            {
                return Path.Combine(
                    directory.FullName,
                    "Database",
                    "empleados-final.db");
            }

            directory = directory.Parent;
        }

        return Path.Combine(
            Directory.GetCurrentDirectory(),
            "Database",
            "empleados-final.db");
    }
}