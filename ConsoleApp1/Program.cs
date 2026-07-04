using ConsoleApp1.Models;
using ConsoleApp1.Services;
using Spectre.Console;

MiembroService servicio = new MiembroService();

bool salir = false;

while (!salir)
{
    var opcion = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[green]MENÚ GIMNASIO[/]")
            .AddChoices(
                "Listar miembros",
                "Registrar miembro",
                "Eliminar miembro",
                "Salir"));

    switch (opcion)
    {
        case "Listar miembros":

            var lista = servicio.ObtenerTodos();

            if (lista.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No hay miembros registrados.[/]");
            }
            else
            {
                var tabla = new Table();

                tabla.AddColumn("ID");
                tabla.AddColumn("Nombre");
                tabla.AddColumn("Edad");

                foreach (var m in lista)
                {
                    tabla.AddRow(
                        m.Id.ToString(),
                        m.Nombre,
                        m.Edad.ToString());
                }

                AnsiConsole.Write(tabla);
            }

            break;

        case "Registrar miembro":

            string nombre = AnsiConsole.Ask<string>("Nombre:");

            int edad = AnsiConsole.Ask<int>("Edad:");

            servicio.Agregar(nombre, edad);

            AnsiConsole.MarkupLine("[green]Miembro registrado.[/]");

            break;

        case "Eliminar miembro":

            int id = AnsiConsole.Ask<int>("ID:");

            if (servicio.Eliminar(id))
                AnsiConsole.MarkupLine("[green]Miembro eliminado.[/]");
            else
                AnsiConsole.MarkupLine("[red]No existe ese ID.[/]");

            break;

        case "Salir":
            salir = true;
            break;
    }

    if (!salir)
    {
        AnsiConsole.MarkupLine("\nPresiona una tecla para continuar...");
        Console.ReadKey();
        Console.Clear();
    }
}