using ProyectoTarea.Models;
using ProyectoTarea.Services;
using Spectre.Console;

namespace ProyectoTarea.Screens;

public class MainScreen
{
    private readonly GestorService _service;

    public MainScreen(GestorService service)
    {
        _service = service;
    }

    public void ShowUI()
    {
        while (true)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new FigletText("Lista de empleados")
                    .Color(Color.Green));

            string opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Selecciona una opción:")
                    .AddChoices(
                        "1. Ver empleados",
                        "2. Buscar empleado",
                        "3. Agregar empleado",
                        "4. Actualizar empleado",
                        "5. Eliminar empleado",
                        "6. Gestionar departamentos",
                        "7. Salir"
                    ));

            if (opcion.StartsWith("7"))
                break;

            try
            {
                if (opcion.StartsWith("1"))
                    MostrarEmpleados();
                else if (opcion.StartsWith("2"))
                    BuscarEmpleado();
                else if (opcion.StartsWith("3"))
                    AgregarEmpleado();
                else if (opcion.StartsWith("4"))
                    ActualizarEmpleado();
                else if (opcion.StartsWith("5"))
                    EliminarEmpleado();
                else if (opcion.StartsWith("6"))
                    GestionarDepartamentos();
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine(
                    $"[red]{Markup.Escape(ex.Message)}[/]");
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine(
                "[grey]Presiona Enter para continuar...[/]");
            Console.ReadLine();
        }

        AnsiConsole.MarkupLine(
            "[green]¡Fin del programa![/]");
    }

    private void MostrarEmpleados()
    {
        List<Empleado> empleados = _service.FindAll();

        if (empleados.Count == 0)
        {
            AnsiConsole.MarkupLine(
                "[yellow]No hay empleados registrados.[/]");
            return;
        }

        var tabla = new Table();

        tabla.AddColumn("ID");
        tabla.AddColumn("Nombre");
        tabla.AddColumn("Cédula");
        tabla.AddColumn("Teléfono");
        tabla.AddColumn("Cargo");
        tabla.AddColumn("Departamento");
        tabla.AddColumn("Horario");

        foreach (Empleado e in empleados)
        {
            tabla.AddRow(
                e.Id.ToString(),
                Markup.Escape(e.Nombre),
                Markup.Escape(e.Cedula),
                Markup.Escape(e.Telefono),
                Markup.Escape(e.Cargo),
                Markup.Escape(e.Departamento.Nombre),
                Markup.Escape(e.Horario)
            );
        }

        AnsiConsole.Write(tabla);
    }

    private void BuscarEmpleado()
    {
        string cedula = AnsiConsole.Ask<string>(
            "Cédula del empleado:");

        Empleado? empleado = _service.FindByCedula(cedula);

        if (empleado is null)
        {
            AnsiConsole.MarkupLine(
                "[red]Empleado no encontrado.[/]");
            return;
        }

        var tabla = new Table();

        tabla.AddColumn("Campo");
        tabla.AddColumn("Información");

        tabla.AddRow("ID", empleado.Id.ToString());
        tabla.AddRow("Nombre", Markup.Escape(empleado.Nombre));
        tabla.AddRow("Cédula", Markup.Escape(empleado.Cedula));
        tabla.AddRow("Teléfono", Markup.Escape(empleado.Telefono));
        tabla.AddRow("Cargo", Markup.Escape(empleado.Cargo));
        tabla.AddRow("Departamento",
            Markup.Escape(empleado.Departamento.Nombre));
        tabla.AddRow("Horario", Markup.Escape(empleado.Horario));

        AnsiConsole.Write(tabla);
    }

    private int SeleccionarDepartamento()
    {
        List<Departamento> departamentos =
            _service.FindAllDepartamentos();

        if (departamentos.Count == 0)
            throw new InvalidOperationException(
                "Primero debes registrar un departamento.");

        Departamento seleccionado = AnsiConsole.Prompt(
            new SelectionPrompt<Departamento>()
                .Title("Selecciona el departamento:")
                .AddChoices(departamentos)
                .UseConverter(d => d.Nombre));

        return seleccionado.Id;
    }

    private void AgregarEmpleado()
    {
        string nombre = AnsiConsole.Ask<string>("Nombre:");
        string cedula = AnsiConsole.Ask<string>("Cédula:");
        string telefono = AnsiConsole.Ask<string>("Teléfono:");
        string cargo = AnsiConsole.Ask<string>("Cargo:");
        string horario = AnsiConsole.Ask<string>("Horario:");

        int departamentoId = SeleccionarDepartamento();

        var empleado = new Empleado
        {
            Nombre = nombre,
            Cedula = cedula,
            Telefono = telefono,
            Cargo = cargo,
            Horario = horario,
            DepartamentoId = departamentoId
        };

        if (!AnsiConsole.Confirm("¿Guardar empleado?"))
            return;

        if (_service.Create(empleado))
            AnsiConsole.MarkupLine(
                "[green]Empleado registrado correctamente.[/]");
        else
            AnsiConsole.MarkupLine(
                "[yellow]No se realizaron cambios.[/]");
    }

    private void ActualizarEmpleado()
    {
        string cedula = AnsiConsole.Ask<string>(
            "Cédula del empleado a modificar:");

        Empleado? empleado = _service.FindByCedula(cedula);

        if (empleado is null)
        {
            AnsiConsole.MarkupLine(
                "[red]Empleado no encontrado.[/]");
            return;
        }

        empleado.Nombre = AnsiConsole.Ask(
            "Nombre:", empleado.Nombre);

        empleado.Cedula = AnsiConsole.Ask(
            "Cédula:", empleado.Cedula);

        empleado.Telefono = AnsiConsole.Ask(
            "Teléfono:", empleado.Telefono);

        empleado.Cargo = AnsiConsole.Ask(
            "Cargo:", empleado.Cargo);

        empleado.Horario = AnsiConsole.Ask(
            "Horario:", empleado.Horario);

        if (AnsiConsole.Confirm(
            "¿Deseas cambiar el departamento?", false))
        {
            empleado.DepartamentoId = SeleccionarDepartamento();
        }

        if (!AnsiConsole.Confirm("¿Guardar cambios?"))
            return;

        if (_service.Update(empleado))
            AnsiConsole.MarkupLine(
                "[green]Empleado actualizado correctamente.[/]");
        else
            AnsiConsole.MarkupLine(
                "[yellow]No se realizaron cambios.[/]");
    }

    private void EliminarEmpleado()
    {
        string cedula = AnsiConsole.Ask<string>(
            "Cédula del empleado a eliminar:");

        Empleado? empleado = _service.FindByCedula(cedula);

        if (empleado is null)
        {
            AnsiConsole.MarkupLine(
                "[red]Empleado no encontrado.[/]");
            return;
        }

        AnsiConsole.MarkupLine(
            $"Empleado: {Markup.Escape(empleado.Nombre)}");

        if (!AnsiConsole.Confirm(
            "¿Estás seguro de eliminarlo?"))
            return;

        if (_service.DeleteByCedula(cedula))
            AnsiConsole.MarkupLine(
                "[green]Empleado eliminado correctamente.[/]");
    }

    private void GestionarDepartamentos()
    {
        string opcion = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Gestión de departamentos")
                .AddChoices(
                    "1. Ver departamentos",
                    "2. Agregar departamento",
                    "3. Actualizar departamento",
                    "4. Eliminar departamento",
                    "5. Volver"
                ));

        if (opcion.StartsWith("1"))
        {
            var tabla = new Table();
            tabla.AddColumn("ID");
            tabla.AddColumn("Departamento");

            foreach (Departamento d in _service.FindAllDepartamentos())
                tabla.AddRow(d.Id.ToString(),
                    Markup.Escape(d.Nombre));

            AnsiConsole.Write(tabla);
        }
        else if (opcion.StartsWith("2"))
        {
            string nombre = AnsiConsole.Ask<string>(
                "Nombre del departamento:");

            if (_service.CreateDepartamento(nombre))
                AnsiConsole.MarkupLine(
                    "[green]Departamento registrado.[/]");
        }
        else if (opcion.StartsWith("3"))
        {
            int id = SeleccionarDepartamento();
            string nombre = AnsiConsole.Ask<string>(
                "Nuevo nombre:");

            if (_service.UpdateDepartamento(id, nombre))
                AnsiConsole.MarkupLine(
                    "[green]Departamento actualizado.[/]");
            else
                AnsiConsole.MarkupLine(
                    "[yellow]No se realizaron cambios.[/]");
        }
        else if (opcion.StartsWith("4"))
        {
            int id = SeleccionarDepartamento();

            if (!AnsiConsole.Confirm(
                "¿Eliminar este departamento?"))
                return;

            if (_service.DeleteDepartamento(id))
                AnsiConsole.MarkupLine(
                    "[green]Departamento eliminado.[/]");
            else
                AnsiConsole.MarkupLine(
                    "[yellow]No se puede eliminar. Puede tener empleados asociados.[/]");
        }
    }
}